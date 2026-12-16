using Rewired.UI.ControlMapper;
using SteamQueries.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CheeseMods.ModdedScenarios
{
    public class ModdedScenarioIMGUI : MonoBehaviour
    {
        public static bool guiActive;

        public Rect windowRect = new Rect(0,0, 500, 600);
        public Vector2 scrollPosition = Vector2.zero;

        public void OnGUI()
        {
            if (guiActive)
            {
                windowRect = GUI.Window(ModdedScenarioConsts.imguiWindowID, windowRect, WindowFunction, "Required Mods");
            }
        }

        private void WindowFunction(int windowID)
        {
            float startingHeight = 20f;

            scrollPosition = GUI.BeginScrollView(new Rect(20, 20, 400, 500), scrollPosition, new Rect(0, 0, 400, ModLoader.ModLoader.Instance._loadedItems.Count * 20));

            foreach (SteamQueries.Models.SteamItem steamItem in ModLoader.ModLoader.Instance._loadedItems.Select(kvp => kvp.Value.Item))
            {
                GUI.Label(new Rect(20, startingHeight, 300, 20), $"{steamItem.Title} by {steamItem.Owner?.Name ?? "No Owner"}");

                if (steamItem.Owner != null)
                {
                    RequiredMod mod = Main.mods.mods.FirstOrDefault(m => m.modId == steamItem.PublishFieldId);
                    bool currentlyRequired = mod != null;
                    bool newRequired = GUI.Toggle(new Rect(300, startingHeight, 100, 20), currentlyRequired, $"Required");

                    if (currentlyRequired != newRequired)
                    {
                        if (newRequired)
                        {
                            Main.mods.mods.Add(new RequiredMod(steamItem.Title, steamItem.PublishFieldId));
                        }
                        else
                        {
                            Main.mods.mods.Remove(mod);
                        }
                    }
                }

                startingHeight += 20;
            }

            startingHeight += 20;

            GUI.Label(new Rect(20, startingHeight, 300, 20), $"Missing Mods: ");

            startingHeight += 20;

            foreach (RequiredMod mod in Main.mods.mods)
            {
                if (!ModLoader.ModLoader.Instance._loadedItems.Select(kvp => kvp.Value.Item).Any(i => i.PublishFieldId == mod.modId))
                {
                    GUI.Label(new Rect(20, startingHeight, 300, 20), $"{mod.modName}({mod.modId})");

                    bool required = GUI.Toggle(new Rect(300, startingHeight, 100, 20), true, $"Required");

                    if (!required)
                    {
                        Main.mods.mods.Remove(mod);
                    }

                    startingHeight += 20;
                }
            }

            startingHeight += 20;
            GUI.EndScrollView();

            GUI.DragWindow(new Rect(0, 0, 10000, 10000));
        }
    }
}
