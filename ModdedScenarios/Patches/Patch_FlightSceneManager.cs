using CheeseMods.Autoloader;
using HarmonyLib;

namespace CheeseMods.ModdedScenarios.Patches
{
    [HarmonyPatch(typeof(FlightSceneManager), "ExitScene")]
    class Patch_FlightSceneManager_ExitScene
    {
        [HarmonyPrefix]
        static bool Prefix(VTScenarioEditor __instance)
        {
            AutoloaderModManager.RemoveAllDependancies(Main.instance);
            return true;
        }
    }
}
