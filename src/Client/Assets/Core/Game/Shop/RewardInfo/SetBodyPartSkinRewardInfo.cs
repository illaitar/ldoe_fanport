// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SetBodyPartSkinRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Client.UI.Common.Preview.RewardPreviewViewDescription;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class SetBodyPartSkinRewardInfo : SetSkinRewardInfo
    {
        private readonly ICharacterSkinViewDescription _skinViewDescription;

        // PORTED_RVA: 0x48d1c08
        public SetBodyPartSkinRewardInfo(GameManager manager, SetSkinReward reward)
            : base(manager, reward)
        {
            _skinViewDescription = _manager.References.CharacterSkinViewDescriptions[_reward.GetSkinId(_manager.Player, null)];
        }

        // PORTED_RVA: 0x48d1d40
        protected override string GetSkinMessage()
        {
            return _skinViewDescription.NotificationMessage;
        }

        // PORTED_RVA: 0x48d1de4
        protected override bool CheckToView()
        {
            return _manager.Player.Character.Skins.GetSkin(_skinViewDescription.Id).IsAvailable && !_skinViewDescription.AutoNotification;
        }

        // PORTED_RVA: 0x48d1f54
        protected override string GetSpriteId()
        {
            return _skinViewDescription.NotificationSprite;
        }

        // PORTED_RVA: 0x48d1ff8
        protected override IRewardPreviewDescription GetRewardPreview()
        {
            return new CharacterSkinRewardPreviewViewDescription(new Dictionary<string, object>
            {
                { "skin", _reward.GetSkinId(_manager.Player, null) }
            });
        }
    }
}
