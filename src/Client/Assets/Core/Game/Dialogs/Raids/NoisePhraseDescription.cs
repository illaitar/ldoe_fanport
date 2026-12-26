// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.NoisePhraseDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Raids
{
    public class NoisePhraseDescription
    {
        // PORTED_RVA: 0x4ec8fc8
        // PORTED_RVA: 0x4ec8fd0
        public IRequirement Requirement { get; private set; }

        // PORTED_RVA: 0x4ec8fd8
        // PORTED_RVA: 0x4ec8fe0
        public string Phrase { get; private set; }

        // PORTED_RVA: 0x4ec8e00
        public NoisePhraseDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> requirementNode = descrNode.GetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(
                requirementNode.GetString("type", string.Empty),
                new object[] { requirementNode });
            Phrase = descrNode.GetString("phrase", string.Empty);
        }
    }
}
