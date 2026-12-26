// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopSpritePrewarm
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Client.UI.Common.Preview.RewardPreviewViewDescription;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopSpritePrewarm
    {
        private readonly GameManager _manager;
        private readonly List<string> _ids = new List<string>();
        private readonly List<EndGameShopItem> _slots = new List<EndGameShopItem>();
        private int _generation;
        private int _nextSlot;

        // PORTED_RVA: 0x4d6c348
        public EndGameShopSpritePrewarm(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4d6c438
        public void Start(EndGameShopDialogModel model)
        {
            _generation++;
            _ids.Clear();
            _slots.Clear();
            _nextSlot = 0;
            foreach (EndGameShopCategoryDescription category in model.ShopDescription.Categories.Values)
            {
                foreach (EndGameShopBlockDescription block in category.Blocks)
                {
                    foreach (string itemId in block.Slots.Keys)
                    {
                        _slots.Add(model.Shop.GetSlot(itemId));
                    }
                }
            }
        }

        // PORTED_RVA: 0x4d6c91c
        public bool CollectNext(EndGameShopDialogModel model)
        {
            if (_nextSlot < _slots.Count)
            {
                AddSlotIds(model, _slots[_nextSlot++]);
                return true;
            }
            Run(_generation);
            return false;
        }

        // PORTED_RVA: 0x4d6cd38
        public void Cancel()
        {
            _generation++;
        }

        // PORTED_RVA: 0x4d6c9cc
        private void AddSlotIds(EndGameShopDialogModel model, EndGameShopItem slot)
        {
            PaymentDescription paymentDescription = slot.GetPaymentDescription();
            IPayment payment = FactoryManager.Factory.Build<IPayment>(paymentDescription.Type, _manager, paymentDescription);
            IRewardInfo info = payment.GetRewardInfo();
            if (info == null)
            {
                return;
            }
            SingleRewardInfo rewardInfo = info.GetInfo().FirstOrDefault();
            if (rewardInfo == null)
            {
                return;
            }
            if (rewardInfo.PreviewDescription3D != null && !(rewardInfo.PreviewDescription3D is EmptyRewardPreviewViewDescription))
            {
                return;
            }
            AddId(rewardInfo.SpriteId);
            if (model.ShopDescription.RewardsImages.TryGetValue(rewardInfo.Id, out string rewardImage))
            {
                AddId(rewardImage);
            }
        }

        // PORTED_RVA: 0x4d6cd48
        private void AddId(string spriteId)
        {
            if (string.IsNullOrEmpty(spriteId) || _ids.Contains(spriteId))
            {
                return;
            }
            _ids.Add(spriteId);
        }

        // PORTED_RVA: 0x4d6cc80
        private async void Run(int generation)
        {
            string[] ids = _ids.ToArray();
            for (int i = 0; i < ids.Length; i++)
            {
                if (generation != _generation)
                {
                    return;
                }
                await _manager.LoadManager.GetSpriteAsync(ids[i]);
            }
        }
    }
}
