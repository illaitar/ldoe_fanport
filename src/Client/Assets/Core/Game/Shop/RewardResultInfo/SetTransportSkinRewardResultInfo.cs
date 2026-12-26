// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SetTransportSkinRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.PaintPatterns;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SetTransportSkinRewardResultInfo : RewardResultInfo<SetSkinRewardResult>
    {
        // PORTED_RVA: 0x48c0a94
        public SetTransportSkinRewardResultInfo(GameManager manager, SetSkinRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c0af4
        protected override void BuildRewardResultInfo()
        {
            TransportPattern pattern = _manager.Player.Transport.TransportPatterns.GetPattern(_rewardResult.SkinId);
            _rewardResultInfo.Add(new SingleRewardResultInfo(
                _rewardResult.SkinId,
                pattern.ViewDescription.NotificationSprite,
                1.0,
                pattern.ViewDescription.Name,
                pattern.ViewDescription.PaintDescription));
        }
    }
}
