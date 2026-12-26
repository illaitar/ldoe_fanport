// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemsScrollAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace Assets.Core.Game.Battle.Gui.MainUI.DeathScreen
{
    public class DeathScreenItemsScrollAdapter : global::Com.ForbiddenByte.OSA.Core.OSA<global::Com.ForbiddenByte.OSA.CustomParams.BaseParamsWithPrefab, global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemViewHolder>
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Com.ForbiddenByte.OSA.DataHelpers.SimpleDataHelper<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> _data;

        // PORTED_RVA: 0x4cf04ac
        public void SetItems(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IList<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> items)
        {
            _manager = manager;
            if (_data == null)
            {
                _data = new SimpleDataHelper<SingleRewardInfo>(this);
            }
            if (!IsInitialized)
            {
                Init();
            }
            _data.ResetItems(items);
        }

        // PORTED_RVA: 0x4cf05b4
        public void Clear()
        {
            _data?.ResetItems(new List<SingleRewardInfo>());
        }

        // PORTED_RVA: 0x4cf0654
        protected override global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemViewHolder CreateViewsHolder(int itemIndex)
        {
            DeathScreenItemViewHolder vh = new DeathScreenItemViewHolder();
            vh.Init(_Params.ItemPrefab.gameObject, _Params.Content, itemIndex);
            vh.RewardCell = vh.root.GetComponent<RewardCell>();
            return vh;
        }

        // PORTED_RVA: 0x4cf0738
        protected override void UpdateViewsHolder(global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemViewHolder vh)
        {
            SingleRewardInfo info = _data[vh.ItemIndex];
            if (!vh.RewardCell.InitedController)
            {
                vh.RewardCell.Init(_manager, info);
            }
            else
            {
                vh.RewardCell.SetRewardInfo(info);
            }
            vh.RewardCell.Draw();
        }

        // PORTED_RVA: 0x4cf07f0
        protected override void OnBeforeRecycleOrDisableViewsHolder(global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemViewHolder vh, int newItemIndex)
        {
            vh.RewardCell.Dispose();
            base.OnBeforeRecycleOrDisableViewsHolder(vh, newItemIndex);
        }

        // PORTED_RVA: 0x4cf086c
        public DeathScreenItemsScrollAdapter()
        {
        }
    }
}
