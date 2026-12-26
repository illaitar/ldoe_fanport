// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Views.SyncGachaItemView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Sync.Views;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Views
{
    public class SyncGachaItemView : SimpleView
    {
        [SerializeField]
        private ItemCountView _itemCountView;

        [SerializeField]
        private StateGroup _rarityGroup;

        // PORTED_RVA: 0x4f2b844
        public ItemCountView ItemCountView => _itemCountView;

        // PORTED_RVA: 0x4f2b828
        public void SetRarity(int rarity)
        {
            _rarityGroup.State = rarity;
        }

        // PORTED_RVA: 0x4f2b84c
        public SyncGachaItemView()
        {
        }
    }
}
