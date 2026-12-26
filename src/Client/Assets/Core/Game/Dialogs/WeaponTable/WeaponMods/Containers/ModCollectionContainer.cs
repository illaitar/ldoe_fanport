// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.ModCollectionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class ModCollectionContainer : MonoBehaviour
    {
        public ModCollectionInfoController ModCollectionInfo;
        public ModCollectionItemsController ModCollectionItems;
        public SingleModeController SingleMode;
        public CanvasGroup CollectionModeGroup;

        // PORTED_RVA: 0x4dc0d58
        public void CollectionModeActive(bool state)
        {
            CollectionModeGroup.alpha = state ? 1f : 0f;
            CollectionModeGroup.blocksRaycasts = state;
        }

        // PORTED_RVA: 0x4dc6ecc
        public ModCollectionContainer()
        {
        }
    }
}
