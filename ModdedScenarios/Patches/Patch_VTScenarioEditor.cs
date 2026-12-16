using CheeseMods.Autoloader;
using HarmonyLib;
using System.Linq;
using UnityEngine;

namespace CheeseMods.ModdedScenarios.Patches
{
    [HarmonyPatch(typeof(VTScenarioEditor), "Save")]
    class Patch_VTScenarioEditor_Save
    {
        [HarmonyPrefix]
        static bool Prefix(VTScenarioEditor __instance)
        {
            BriefingHelpers.StripSlides(__instance.currentScenario);
            BriefingHelpers.AddSlides(__instance.currentScenario, Main.mods);

            return true;
        }
    }

    [HarmonyPatch(typeof(VTScenarioEditor), "LoadScenario")]
    class Patch_VTScenarioEditor_LoadScenario
    {
        [HarmonyPrefix]
        static bool Prefix(VTScenarioEditor __instance, VTScenarioInfo info, bool forceReload)
        {
            ModdedScenarioIMGUI.guiActive = true;

            __instance.ClearToEmptyScenario();
            __instance.currentScenario.LoadFromNode(info.config);

            Main.mods = BriefingHelpers.RetreiveRequiredMods(__instance.currentScenario);
            if (Main.mods.mods.Any())
            {
                Debug.Log(ModdedScenarioConsts.moddedScenariosLogPrefix + $"This mission requires: {Main.mods}");
            }
            else
            {
                Debug.Log(ModdedScenarioConsts.moddedScenariosLogPrefix + $"This mission does not require any additional mods :)");
            }

            Main.instance.UpdateAutoloader();
            AutoloaderModManager.UpdateMods();

            return true;
        }

        [HarmonyPostfix]
        static void Postfix(VTScenarioEditor __instance, VTScenarioInfo info, bool forceReload)
        {
            BriefingHelpers.StripSlides(__instance.currentScenario);
        }
    }

    [HarmonyPatch(typeof(VTScenarioEditor), "FinallyQuit")]
    class Patch_VTScenarioEditor_FinallyQuit
    {
        [HarmonyPostfix]
        static void Prefix(VTScenarioEditor __instance)
        {
            AutoloaderModManager.RemoveAllDependancies(Main.instance);
            ModdedScenarioIMGUI.guiActive = false;
        }
    }

    [HarmonyPatch(typeof(VTScenarioEditor), "LaunchMPTest")]
    class Patch_VTScenarioEditor_LaunchMPTest
    {
        [HarmonyPostfix]
        static void Prefix(VTScenarioEditor __instance)
        {
            ModdedScenarioIMGUI.guiActive = false;
        }
    }

    [HarmonyPatch(typeof(VTScenarioEditor), "FinallyLaunchScenario")]
    class Patch_VTScenarioEditor_FinallyLaunchScenario
    {
        [HarmonyPostfix]
        static void Prefix(VTScenarioEditor __instance)
        {
            ModdedScenarioIMGUI.guiActive = false;
            Main.instance.UpdateAutoloader();
        }
    }
}
