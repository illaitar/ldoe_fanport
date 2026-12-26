// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PhraseReward
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class PhraseReward : Reward
    {
        // PORTED_RVA: 0x4708968
        public string Phrase { get; }

        // PORTED_RVA: 0x4708970
        public NotifyHudType Hud { get; }

        // PORTED_RVA: 0x4708978
        public float Duration { get; }

        // PORTED_RVA: 0x4708980
        public PhraseReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Phrase = descrNode.GetString("phrase", "");
            Hud = (NotifyHudType)descrNode.GetInt("hud", 0);
            Duration = descrNode.GetFloat("duration", 0f);
        }

        // PORTED_RVA: 0x4708a70
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((CharacterModel)entity).CallPhrase(Phrase, Hud, Duration, true);
            return new EmptyRewardResult(Type);
        }
    }
}
