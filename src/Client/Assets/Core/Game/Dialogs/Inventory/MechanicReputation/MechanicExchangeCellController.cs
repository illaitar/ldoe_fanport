// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeCellController
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public sealed class MechanicExchangeCellController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler
    {
        public global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeCellContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Resources.LimitedResource _resource;
        private string _stackId;

        // PORTED_RVA: 0x50b2e98
        public void Init(global::Assets.Core.Manager.GameManager manager, string stackId, string resourceId)
        {
            _stackId = stackId;
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _resource = _manager.LocationsManager.Current.Resources.Get<global::Assets.Core.Models.Resources.LimitedResource>(resourceId);
            InitView();
            UpdateView(true);
            _resource.AmountChanged += OnAmountChanged;
            CallInited();
        }

        // PORTED_RVA: 0x50b3064
        private void InitView()
        {
            var stackView = _manager.References.InventoryStackViews[_stackId];
            Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.Icon.SetNativeSize();
            var elementalView = global::Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, _stackId);
            elementalView.Draw(Container, _manager.LoadManager.GetSprite);
            var exchange = _manager.References.StackToResourceExchanges["mechanic_box"][_stackId];
            float amount = (float)exchange.StackCost.GetAmount(_manager.Player, 1);
            int rounded = (int)global::System.Math.Round(amount);
            Container.Count.text = string.Format("+{0}", rounded);
        }

        // PORTED_RVA: 0x50b3690
        private void OnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateView(false);
        }

        // PORTED_RVA: 0x50b34dc
        private void UpdateView(bool immediately = false)
        {
            int current = (int)_resource.GetAmount();
            float maxFloat1 = (float)_resource.Maximum;
            float maxFloat2 = (float)_resource.Maximum;
            int max = (int)maxFloat1;
            Container.Bar.StopAndReset();
            var bar = Container.Bar;
            bar.From = immediately ? (float)current / maxFloat2 : bar.To;
            bar.To = (float)current / maxFloat2;
            if (max == current)
            {
                bar.AddOnFinish(_ => global::Assets.Core.Extensions.UiExtension.SetAlpha(Container.Icon, 0.4f));
            }
            else
            {
                global::Assets.Core.Extensions.UiExtension.SetAlpha(Container.Icon, 1f);
            }
            Container.Bar.Play(immediately, null);
            Container.Count.enabled = max != current;
        }

        // PORTED_RVA: 0x50b3698
        void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            var rect = Container.CellTransform.rect;
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                _stackId,
                Container.CellTransform.position,
                global::UnityEngine.Vector3.up * rect.height * 0.5f,
                false);
        }

        // PORTED_RVA: 0x50b37b4
        void global::UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50b37e0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            if (_resource != null)
            {
                _resource.AmountChanged -= OnAmountChanged;
            }
            Container.Bar.StopAndReset();
        }

        // PORTED_RVA: 0x50b38b4
        public MechanicExchangeCellController()
        {
        }
    }
}
