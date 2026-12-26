// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SetTransportSkinRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.PaintPatterns;
using Client.UI.Common.Preview.RewardPreviewViewDescription;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class SetTransportSkinRewardInfo : SetSkinRewardInfo
    {
        private readonly TransportPattern _skin;

        // PORTED_RVA: 0x48d25e8
        public SetTransportSkinRewardInfo(GameManager manager, SetSkinReward reward)
            : base(manager, reward)
        {
            _skin = _manager.Player.Transport.TransportPatterns.GetPattern(_reward.SkinStackId);
        }

        // PORTED_RVA: 0x48d2644
        protected override string GetSkinMessage()
        {
            return _skin.ViewDescription.NotificationMessage;
        }

        // PORTED_RVA: 0x48d2668
        protected override bool CheckToView()
        {
            return _skin.IsAvailable && !_skin.ViewDescription.AutoNotification;
        }

        // PORTED_RVA: 0x48d26b4
        protected override string GetSpriteId()
        {
            return _skin.ViewDescription.NotificationSprite;
        }

        // PORTED_RVA: 0x48d26d8
        protected override IRewardPreviewDescription GetRewardPreview()
        {
            Dictionary<string, object> descrNode = new Dictionary<string, object>
            {
                { "skin", _reward.SkinStackId }
            };
            if (_skin.TransportId == "atv")
            {
                return new AtvSkinRewardPreviewViewDescription(descrNode);
            }
            return new BikeSkinRewardPreviewViewDescription(descrNode);
        }
    }
}
