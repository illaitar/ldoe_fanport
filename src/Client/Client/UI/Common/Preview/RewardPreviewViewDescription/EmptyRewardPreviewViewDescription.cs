using System.Collections.Generic;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.ElementalDamageRules;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription
{
    public class EmptyRewardPreviewViewDescription : TypedDescription, IRewardPreviewDescription
    {
        public EmptyRewardPreviewViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        public IPreviewObjectController GetPreviewController(GameManager manager, Transform root, ShopConstructorItemType itemType, bool usePopUpParams = false)
        {
            return new EmptyRewardPreviewObjectController(manager, root);
        }

        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            return BaseElementalAttackViewDescription.Instance;
        }
    }
}
