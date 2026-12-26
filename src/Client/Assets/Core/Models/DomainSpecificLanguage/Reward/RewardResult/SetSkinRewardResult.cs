// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SetSkinRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SetSkinRewardResult : RewardResult
    {
        private readonly string _skinId;

        // PORTED_RVA: 0x473b834
        public string SkinId => _skinId;

        // PORTED_RVA: 0x4727828
        public SetSkinRewardResult(string type, string skinId)
            : base(type)
        {
            _skinId = skinId;
        }
    }
}
