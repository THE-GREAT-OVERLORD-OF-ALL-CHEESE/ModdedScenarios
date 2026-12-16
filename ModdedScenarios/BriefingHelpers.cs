using System;
using System.Linq;
using System.Text;
using UnityEngine;
using Valve.Newtonsoft.Json;

namespace CheeseMods.ModdedScenarios
{
    public static class BriefingHelpers
    {
        public static void StripSlides(VTScenario scenario)
        {
            Debug.Log(ModdedScenarioConsts.moddedScenariosLogPrefix + "Stripping info slides");
            for (int i = 0; i < scenario.briefingNotes.Count; i++)
            {
                if (scenario.briefingNotes[i].text.Contains(ModdedScenarioConsts.magicString)
                    || scenario.briefingNotes[i].text.StartsWith(ModdedScenarioConsts.magicStringJson))
                {
                    scenario.briefingNotes.RemoveAt(i);
                    i--;
                }
            }
        }

        public static void AddSlides(VTScenario scenario, RequiredMods mods)
        {
            Debug.Log(ModdedScenarioConsts.moddedScenariosLogPrefix + "Adding info slides");
            if (mods != null && mods.mods.Any())
            {
                ProtoBriefingNote warningBriefingNote = new ProtoBriefingNote();
                warningBriefingNote.text = ModdedScenarioConsts.moddedScenarioWarning;
                scenario.briefingNotes.Insert(0, warningBriefingNote);

                ProtoBriefingNote requiredMods = new ProtoBriefingNote();
                requiredMods.text = ModdedScenarioConsts.magicStringJson + Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(mods)));
                scenario.briefingNotes.Insert(1, requiredMods);
            }
        }

        public static RequiredMods RetreiveRequiredMods(VTScenario scenario)
        {
            Debug.Log(ModdedScenarioConsts.moddedScenariosLogPrefix + "Retrieving mod info from slides");
            foreach (ProtoBriefingNote note in scenario.briefingNotes)
            {
                if (note.text.StartsWith(ModdedScenarioConsts.magicStringJson))
                {
                    byte[] bytes = Convert.FromBase64String(note.text.Replace(ModdedScenarioConsts.magicStringJson, ""));
                    string json = Encoding.UTF8.GetString(bytes);
                    RequiredMods mods = JsonConvert.DeserializeObject<RequiredMods>(json);
                    return mods;
                }
            }

            return new RequiredMods();
        }

        public static RequiredMods RetreiveRequiredMods(CampaignScenario.BriefingNote[] notes)
        {
            Debug.Log(ModdedScenarioConsts.moddedScenariosLogPrefix + "Retrieving mod info from slides");
            foreach (CampaignScenario.BriefingNote note in notes)
            {
                if (note.note.StartsWith(ModdedScenarioConsts.magicStringJson))
                {
                    byte[] bytes = Convert.FromBase64String(note.note.Replace(ModdedScenarioConsts.magicStringJson, ""));
                    string json = Encoding.UTF8.GetString(bytes);
                    RequiredMods mods = JsonConvert.DeserializeObject<RequiredMods>(json);
                    return mods;
                }
            }

            return new RequiredMods();
        }
    }
}
