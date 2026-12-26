// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.BioreactorCollectionContainer
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class BioreactorCollectionContainer : BaseCollectionContainer, IBlueprintIcon
    {
        [SpaceAttribute]
        public Image BlueprintBack;
        public Image BlueprintIcon;

        // PORTED_RVA: 0x5143b44
        public void SetupBlueprintIcon(CollectionView collectionView, GameManager manager)
        {
            if (BlueprintIcon != null)
            {
                BlueprintBack.enabled = !collectionView.HideBackground;
                BlueprintIcon.sprite = manager.LoadManager.GetSprite(collectionView.Sprite);
                BlueprintIcon.transform.localScale = Vector3.one * collectionView.SpriteSize;
                BlueprintIcon.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x5143ca0
        public BioreactorCollectionContainer()
        {
        }
    }
}
