// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.EffectRewardResult
using Assets.Core.Models.Effect;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class EffectRewardResult : RewardResult
    {
        private readonly IEffect _effect;

        // PORTED_RVA: 0x473b448
        public IEffect Effect => _effect;

        // PORTED_RVA: 0x473b450
        public EffectRewardResult(string type, IEffect effect)
            : base(type)
        {
            _effect = effect;
        }
    }
}
