// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetTransportSkinReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PaintPatterns;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetTransportSkinReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.SetSkinReward
    {
        private bool ButtonFreeStatus
        {
            // PORTED_RVA: 0x4727f28
            get;
        }

        // PORTED_RVA: 0x4727f30
        public SetTransportSkinReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ButtonFreeStatus = descrNode.GetBool("button_free_status", false);
        }

        // PORTED_RVA: 0x4727fa4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            SetPlayerPrefs(entity, GetSkinId(entity, arguments));
            return base.OnAward(entity, arguments);
        }

        // PORTED_RVA: 0x4727ff0
        private void SetPlayerPrefs(IEntity entity, string skinInventoryStackId)
        {
            if (!ButtonFreeStatus)
            {
                return;
            }

            TransportPattern pattern = entity.Context.Player.Transport.TransportPatterns.GetPattern(skinInventoryStackId);
            if (pattern != null)
            {
                string key = pattern.Description.PlayerPrefsFreeKey;
                if (!string.IsNullOrEmpty(key))
                {
                    LdoePlayerPrefs.SetInt(key, 2);
                }
            }
        }

        // PORTED_RVA: 0x47280ec
        protected override void SetSkinBoolFlag(IEntity entity, string skinInventoryStackId)
        {
            TransportPattern pattern = entity.Context.Player.Transport.TransportPatterns.GetPattern(skinInventoryStackId);
            BoolFlags.BoolFlags boolFlags = entity.Get<BoolFlags.BoolFlags>("bool_flags");
            boolFlags[pattern.Description.RequirementFlag].SetActive(true);
        }
    }
}
