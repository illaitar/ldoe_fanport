// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.TransportToCharacterImpactReactionLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class TransportToCharacterImpactReactionLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466eb88
        public List<string> KillPhrases { get; }

        // PORTED_RVA: 0x466eb90
        public float SayPhraseAfterKillProbability { get; }

        // PORTED_RVA: 0x466eb98
        public TransportToCharacterImpactReactionLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SayPhraseAfterKillProbability = descrNode.GetFloat("say_phrase_after_kill_probability");
            KillPhrases = descrNode.GetStringList("kill_phrases");
        }
    }
}
