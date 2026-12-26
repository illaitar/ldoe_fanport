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
    public class FurnitureRewardPreviewViewDescription : TypedDescription, IRewardPreviewDescription, IPreloadableRewardPreview
    {
        public string Stack { get; }
        public string Workbench { get; }

        public FurnitureRewardPreviewViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Stack = descrNode.GetString("stack");
            Workbench = descrNode.GetString("workbench");
        }

        public IPreviewObjectController GetPreviewController(GameManager manager, Transform root, ShopConstructorItemType itemType, bool usePopUpParams = false)
        {
            return new FurniturePreviewObjectController(manager, Stack, Workbench, root, usePopUpParams);
        }

        public IEnumerable<(LoaderType, string)> GetPreloadAssets(GameManager manager, bool usePopUpParams)
        {
            InventoryStackView stackView = manager.References.InventoryStackViews[Stack];
            FurniturePreviewViewDescription preview = usePopUpParams ? stackView.PopUpPreview : stackView.Preview;
            yield return (LoaderType.Shop, preview.PreviewPrefabBundle);
            yield return (LoaderType.Shop, FurniturePreviewObjectController.PreviewShaderId);
        }

        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            return WeaponStackSlotsHelper.GetElementalAttackViewDescription(references, Stack);
        }
    }
}
