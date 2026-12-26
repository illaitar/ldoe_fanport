// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SetBodypartSkinRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SetBodypartSkinRewardResultInfo : RewardResultInfo<SetSkinRewardResult>
    {
        // PORTED_RVA: 0x48c079c
        public SetBodypartSkinRewardResultInfo(GameManager manager, SetSkinRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c07fc
        protected override void BuildRewardResultInfo()
        {
            CharacterSkin skin = _manager.Player.Character.Skins.GetSkin(_rewardResult.SkinId);
            _rewardResultInfo.Add(new SingleRewardResultInfo(
                _rewardResult.SkinId,
                skin.ViewDescription.NotificationSprite,
                1.0,
                skin.ViewDescription.NameTerm,
                skin.ViewDescription.DescriptionTerm));
        }
    }
}
