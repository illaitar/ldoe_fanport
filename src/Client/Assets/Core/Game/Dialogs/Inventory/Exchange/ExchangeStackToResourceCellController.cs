// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangeStackToResourceCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Client.UI.Common.ToolTip;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public class ExchangeStackToResourceCellController : ControllerBase
    {
        [SerializeField]
        private ExchangeStackToResourceCellContainer _container;
        private GameManager _manager;
        private ToolTipController _toolTipController;

        // PORTED_RVA: 0x50d4998
        // PORTED_RVA: 0x50d49a0
        public StackForExchange StackForExchange { get; private set; }

        // PORTED_RVA: 0x50d3f90
        public void Init(GameManager manager, StackForExchange stackForExchange, bool isBig)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            StackForExchange = stackForExchange;
            _toolTipController = new ToolTipController(
                _manager.ModelView.TooltipModelView,
                _container.GuiClickController,
                _container.RectWithItemForToolTip);
            _toolTipController.Activate();
            _toolTipController.SetSimpleStackInfo(StackForExchange.StackId);
            _container.SetSizeState(isBig);
            InitView();
            if (StackForExchange.IsUnlimited)
            {
                ShowEmptyFillAnimation(true);
            }
            else
            {
                UpdateView(true);
            }
            Attach();
        }

        // PORTED_RVA: 0x50d4e14
        private void Attach()
        {
            if (!StackForExchange.IsUnlimited)
            {
                StackForExchange.MaxAmountResource.AmountChanged += OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x50d4ecc
        private void Detach()
        {
            if (!StackForExchange.IsUnlimited)
            {
                StackForExchange.MaxAmountResource.AmountChanged -= OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x50d4f84
        private void OnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50d49a8
        private void InitView()
        {
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[StackForExchange.StackId].Sprite);
            _container.UnlimitedState.State = StackForExchange.IsUnlimited ? 1 : 0;
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, StackForExchange.StackId).Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x50d377c
        public void ShowEmptyFillAnimation(bool immediately = false)
        {
            _container.Bar.StopAndReset();
            _container.Bar.From = 0f;
            _container.Bar.To = 1f;
            _container.Bar.AddOnFinish(_ =>
            {
                _container.Bar.Progress.fillAmount = 0f;
            });
            _container.Bar.Play(immediately);
        }

        // PORTED_RVA: 0x50d4b84
        private void UpdateView(bool immediately = false)
        {
            if (StackForExchange.IsUnlimited)
            {
                return;
            }
            LimitedResource maxResource = StackForExchange.MaxAmountResource;
            int current = (int)maxResource.GetAmount();
            int maxInt = (int)maxResource.Maximum;
            float maxFloat = maxResource.Maximum;
            _container.Bar.StopAndReset();
            _container.Bar.From = immediately ? current / maxFloat : _container.Bar.To;
            _container.Bar.To = current / maxFloat;
            if (current == maxInt)
            {
                _container.Bar.AddOnFinish(_ =>
                {
                    _container.ProgressState.State = 1;
                });
            }
            else
            {
                _container.ProgressState.State = 0;
            }
            _container.Bar.Play(immediately);
            _container.ProgressText.text = current == maxInt
                ? string.Format("{0}/{1}", current, current)
                : string.Format("<color={0}>{1}</color>/{2}", _container.InProgressColor, current, maxInt);
        }

        // PORTED_RVA: 0x50d4f8c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            _toolTipController.Deactivate();
            _container.Bar.Stop();
        }

        // PORTED_RVA: 0x50d4fe4
        public ExchangeStackToResourceCellController()
        {
        }
    }
}
