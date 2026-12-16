using System;

namespace CheeseMods.ModdedScenarios
{
    [Serializable]
    public class RequiredMod
    {
        public string modName;
        public ulong modId;

        public string FullName => $"{modName}({modId})";

        public RequiredMod(string modName, ulong modId)
        {
            this.modName = modName;
            this.modId = modId;
        }
    }
}
