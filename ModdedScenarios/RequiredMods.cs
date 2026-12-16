using System;
using System.Collections.Generic;
using System.Linq;

namespace CheeseMods.ModdedScenarios
{
    [Serializable]
    public class RequiredMods
    {
        public List<RequiredMod> mods = new List<RequiredMod>();

        public override string ToString()
        {
            return string.Join(", ", mods.Select(m => m.FullName));
        }
    }
}