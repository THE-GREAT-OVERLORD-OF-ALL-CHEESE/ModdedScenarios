using ModLoader.Framework;
using ModLoader.Framework.Attributes;
using UnityEngine;
using CheeseMods.Autoloader;

namespace CheeseMods.ModdedScenarios
{
    [ItemId("cheese.moddedScenarios")]
    public class Main : VtolMod
    {
        public static Main instance;
        public static RequiredMods mods = new RequiredMods();

        private void Awake()
        {
            instance = this;
            gameObject.AddComponent<ModdedScenarioIMGUI>();
            Debug.Log("Modded Scenarios is ready!");
        }

        public override void UnLoad()
        {
            Debug.Log("Modded Scenarios is unloading its dependancies...");
        }

        public void UpdateAutoloader()
        {
            AutoloaderModManager.RemoveAllDependancies(this);

            foreach (RequiredMod mod in mods.mods)
            {
                AutoloaderModManager.AddDependancy(this, mod.modId, mod.modName);
            }
        }
    }
}