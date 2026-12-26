using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.ElementalDamageRules;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription
{
    public class WeaponRewardPreviewViewDescription : TypedDescription, IRewardPreviewDescription
    {
        public string Stack { get; }

        public WeaponRewardPreviewViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Stack = descrNode.GetString("stack");
        }

        public IPreviewObjectController GetPreviewController(GameManager manager, Transform root, ShopConstructorItemType itemType, bool usePopUpParams = false)
        {
            return new WeaponPreviewObjectController(manager, Stack, root);
        }

        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            return WeaponStackSlotsHelper.GetElementalAttackViewDescription(references, Stack);
        }
    }
}
