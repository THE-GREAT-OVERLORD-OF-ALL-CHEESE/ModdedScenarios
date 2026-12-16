using CheeseMods.Autoloader;
using HarmonyLib;
using UnityEngine;
using VTOLVR.Multiplayer;

namespace CheeseMods.ModdedScenarios.Patches
{
    [HarmonyPatch(typeof(MissionBriefingUI), "InitializeMission")]
    class Patch_MissionBriefingUI_InitializeMission
    {
        [HarmonyPrefix]
        static bool Prefix(MissionBriefingUI __instance, CampaignScenario cs, bool teamB, int initialPage)
        {
            if (cs.customScenarioInfo != null)
            {
                VTScenarioInfo customScenarioInfo = cs.customScenarioInfo;
                if (VTOLMPUtils.IsMultiplayer() || cs.briefingNotes == null || cs.briefingNotes.Length == 0)
                {
                    Debug.Log("MissionBriefingUI: Loading briefing notes from custom scenario config. (Team " + (teamB ? "B" : "A") + ")");
                    cs.briefingNotes = ProtoBriefingNote.GetBriefingFromConfig(customScenarioInfo);
                }
                else
                {
                    Debug.Log("MissionBriefingUI: Custom scenario config already had loaded briefing notes.");
                }
            }

            Main.mods = BriefingHelpers.RetreiveRequiredMods(cs.briefingNotes);

            return true;
        }
    }

    [HarmonyPatch(typeof(MissionBriefingUI), "FlyButton")]
    class Patch_MissionBriefingUI_FlyButton
    {
        [HarmonyPrefix]
        static bool Prefix()
        {
            Main.instance.UpdateAutoloader();
            AutoloaderModManager.UpdateMods();

            return true;
        }
    }
}
