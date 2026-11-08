using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FCSCommon.Utilities;
#if SUBNAUTICA_STABLE
using Newtonsoft.Json;
#else
using Newtonsoft.Json;
#endif

using UnityEngine;
using UWE;

namespace FCS_AlterraHub.DataCollectors
{
    internal static class PatreonCollector
    {
        public const string accessToken = "a-MV8cgqaGxL7StA8jmRRCHtc1TrjqnKmw9BkPIZ_yY";
        private static HashSet<string> users = new();
        [SerializeField] private static bool _isRunning;
        private static bool _dataHasBeenCollected;

        public static void GetData()
        {
            if (_isRunning || _dataHasBeenCollected) return;
            users.Clear();
            CoroutineHost.StartCoroutine( GetDataAsync("https://www.patreon.com/api/oauth2/api/campaigns/5265416/pledges?include=patron.null"));
        }

        // The Patreon API token shipped in 2022 no longer works (FCStudios stopped updating the mod),
        // so any failure must end the "loading" state instead of leaving the statue waiting forever.
        private const float RequestTimeout = 15f;

        private static IEnumerator GetDataAsync(string request)
        {
            _isRunning = true;

            var headers = new Dictionary<string, string>
            {
                {"authorization", "Bearer " + accessToken}
            };

            string next = null;
            using (WWW patreonRequest = new WWW(request, null, headers))
            {
                float elapsed = 0f;
                while (!patreonRequest.isDone && elapsed < RequestTimeout)
                {
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }

                if (!patreonRequest.isDone)
                {
                    Finish($"Patreon request timed out after {RequestTimeout}s.");
                    yield break;
                }

                if (!string.IsNullOrEmpty(patreonRequest.error) || string.IsNullOrWhiteSpace(patreonRequest.text))
                {
                    Finish($"Patreon request failed: {patreonRequest.error ?? "empty response"}");
                    yield break;
                }

                PatreonObj account;
                try
                {
                    account = JsonConvert.DeserializeObject<PatreonObj>(patreonRequest.text);
                }
                catch (System.Exception e)
                {
                    Finish($"Patreon response could not be read: {e.Message}");
                    yield break;
                }

                if (account?.included != null)
                {
                    foreach (Patron patron in account.included)
                    {
                        var name = patron?.attributes?.full_name;
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            users.Add(name);
                        }
                    }
                }

                if (account?.links != null && account.links.TryGetValue("next", out var link) && !string.IsNullOrWhiteSpace(link))
                {
                    next = link;
                }
            }

            if (next != null)
            {
                yield return new WaitForSeconds(1.0f);
                QuickLogger.Debug("Attempting to add more names");
                yield return GetDataAsync(next);
                yield break;
            }

            Finish(null);
        }

        private static void Finish(string error)
        {
            if (error != null)
            {
                QuickLogger.Warning($"{error} The Patreon statue will show its fallback message.");
            }

            _isRunning = false;
            _dataHasBeenCollected = true;
            QuickLogger.Debug("---- End Data Collection --- ");
            PrintResults();
        }

        private static void PrintResults()
        {
            QuickLogger.Debug("------------------------------------");
            foreach (var user in users)
            {
                QuickLogger.Debug(user);
            }
            QuickLogger.Debug("------------------------------------");
        }

        public static string GetPatreon(int index)
        {
            return index >= 0 && index < users.Count ? users.ElementAt(index) : string.Empty;
        }

        public static bool GetIsRunning()
        {
            return _isRunning;
        }

        public static int GetTotalPatrons()
        {
            return users.Count;
        }
        private class PatreonObj
        {
            public Dictionary<string, string> links { get; set; }
            public List<Patron> included = new List<Patron>();
        }

        private class Patron
        {
            public PatronInfo attributes { get; set; }
        }

        private class PatronInfo
        {
            public string full_name { get; set; }
        }
    }
}
