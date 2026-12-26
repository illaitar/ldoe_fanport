// PORTED_CLASS: Kefir.Cheats.State.CheatStateContainer
using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Kefir.Cheats.State
{
    [Serializable]
    [Preserve]
    public sealed class CheatStateContainer
    {
        public List<string> PinnedKeys = new List<string>();
        public Dictionary<string, bool> FoldoutStates = new Dictionary<string, bool>();
        public Dictionary<string, string> SavedValues = new Dictionary<string, string>();
        public Dictionary<string, List<string>> InputHistories = new Dictionary<string, List<string>>();

        // PORTED_RVA: 0x88a94f0
        public CheatStateContainer()
        {
        }
    }
}
