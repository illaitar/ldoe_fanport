// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.NoiseLevelBarDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Raids
{
    public class NoiseLevelBarDescription
    {
        // PORTED_RVA: 0x4ec8a20
        // PORTED_RVA: 0x4ec8a28
        public List<NoisePhraseDescription> NoisePhrases { get; private set; }

        // PORTED_RVA: 0x4ec8a30
        public NoiseLevelBarDescription(IDictionary<string, object> descrNode)
        {
            NoisePhrases = new List<NoisePhraseDescription>();
            foreach (IDictionary<string, object> phraseNode in descrNode.GetNodeList("phrases"))
            {
                NoisePhrases.Add(new NoisePhraseDescription(phraseNode));
            }
        }
    }
}
