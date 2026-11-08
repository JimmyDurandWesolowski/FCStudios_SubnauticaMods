using System;
using System.Collections;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace FCS_AlterraHub.Patches
{
    // Subnautica 2.0 rewrote EndCreditsManager (TextMeshPro text, phase state machine), so the
    // original prefix that replaced Start() no longer applies. Same behaviour, new approach:
    // let the credits run normally; once they finish scrolling, play the FCS debt voice line
    // and extend the game's own end-phase timer so it returns to the menu after the line.
    [HarmonyPatch(typeof(EndCreditsManager), nameof(EndCreditsManager.Start))]
    public class EndCreditsManager_Start_Patch
    {
        private const float VoiceLineSeconds = 10.5f;

        [HarmonyPostfix]
        public static void Postfix(EndCreditsManager __instance)
        {
            try
            {
                string key = null;
                if (CardSystem.main.IsDebitPaid())
                {
                    key = "Play_DebtPaid";
                }
                else if (CardSystem.main.HasPaymentBeenMadeToDebit())
                {
                    key = "Play_NotDebtPaid";
                }

                if (key != null)
                {
                    __instance.StartCoroutine(PlayAfterCredits(__instance, key));
                }
            }
            catch (Exception e)
            {
                QuickLogger.Error(e.Message);
                QuickLogger.Error(e.StackTrace);
            }
        }

        private static IEnumerator PlayAfterCredits(EndCreditsManager credits, string key)
        {
            // Wait until the credits text has fully scrolled (or the player skipped).
            yield return new WaitUntil(() => credits == null ||
                                             credits.phase == EndCreditsManager.Phase.Easter ||
                                             credits.phase == EndCreditsManager.Phase.End ||
                                             credits.phase == EndCreditsManager.Phase.None);
            if (credits == null || credits.phase != EndCreditsManager.Phase.Easter) yield break;

            QuickLogger.Debug("Debt voice line after credits", true);
            VoiceNotificationSystem.main.Play($"{key}_key");
            // The Easter phase ends (and the game loads the main menu) once unscaledTime passes phaseStartTime.
            credits.phaseStartTime = Mathf.Max(credits.phaseStartTime, Time.unscaledTime + VoiceLineSeconds);
        }
    }
}