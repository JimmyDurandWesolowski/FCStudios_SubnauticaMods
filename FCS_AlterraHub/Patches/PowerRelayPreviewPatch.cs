using System.Collections;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UWE;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// Subnautica 2.0+: PowerRelay.Start instantiates <see cref="PowerRelay.powerSystemPreviewPrefab"/>
    /// unconditionally. FCS devices (AlterraGen, Solar Cluster, Jet Stream, Telepower Pylon, Power Storage,
    /// Wind Surfer, deep drillers) add their own PowerRelay without it, which throws in Start and leaves the
    /// relay half-initialised. Give such relays the vanilla Solar Panel's preview prefab (what the game's
    /// Builder does for ghosts), or an empty placeholder until that has loaded.
    /// </summary>
    [HarmonyPatch(typeof(PowerRelay), nameof(PowerRelay.Start))]
    internal static class PowerRelayPreviewPatch
    {
        private static GameObject _vanillaPreview;
        private static GameObject _placeholder;
        private static bool _loading;

        [HarmonyPrefix]
        private static void Prefix(PowerRelay __instance)
        {
            if (__instance.powerSystemPreviewPrefab != null) return;

            if (_vanillaPreview != null)
            {
                __instance.powerSystemPreviewPrefab = _vanillaPreview;
                return;
            }

            if (!_loading)
            {
                _loading = true;
                CoroutineHost.StartCoroutine(LoadVanillaPreview());
            }

            if (_placeholder == null)
            {
                _placeholder = new GameObject("FCS_PowerPreviewPlaceholder");
                _placeholder.SetActive(false);
                Object.DontDestroyOnLoad(_placeholder);
            }

            __instance.powerSystemPreviewPrefab = _placeholder;
        }

        private static IEnumerator LoadVanillaPreview()
        {
            var task = CraftData.GetPrefabForTechTypeAsync(TechType.SolarPanel, false);
            yield return task;
            _vanillaPreview = task.GetResult()?.GetComponent<PowerRelay>()?.powerSystemPreviewPrefab;
            if (_vanillaPreview == null)
            {
                QuickLogger.Warning("Could not load the vanilla power preview; FCS power relays use a placeholder.");
                _loading = false;
            }
        }
    }
}
