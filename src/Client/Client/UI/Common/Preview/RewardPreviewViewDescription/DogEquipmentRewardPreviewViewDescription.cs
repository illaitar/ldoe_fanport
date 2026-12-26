using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription
{
    public class DogEquipmentRewardPreviewViewDescription : TypedDescription, IRewardPreviewDescription, IPreloadableRewardPreview
    {
        public string Stack { get; }

        public DogEquipmentRewardPreviewViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Stack = descrNode.GetString("stack");
        }

        public IPreviewObjectController GetPreviewController(GameManager manager, Transform root, ShopConstructorItemType itemType, bool usePopUpParams = false)
        {
            return new DogEquipmentPreviewObjectController(manager, Stack, root, usePopUpParams);
        }

        public IEnumerable<(LoaderType, string)> GetPreloadAssets(GameManager manager, bool usePopUpParams)
        {
            InventoryStackView stackView = manager.References.InventoryStackViews[Stack];
            FurniturePreviewViewDescription preview = usePopUpParams ? stackView.PopUpPreview : stackView.Preview;
            yield return (LoaderType.Builder, preview.PreviewPrefabBundle);
        }

        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            return WeaponStackSlotsHelper.GetElementalAttackViewDescription(references, Stack);
        }
    }
}
