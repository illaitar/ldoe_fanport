// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.ReputationReward
{
    public class ReputationRewardController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        public global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription> _selection;
        private global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription _rewardDescription;
        private global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipController _tooltip;
        private global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipParams _tooltipParams;
        private bool _press;
        private long _pressTs;
        private long _waitTics;

        // PORTED_RVA: 0x509eb28
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription> selection, global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription rewardDescription, global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipController tooltip)
        {
            _manager = manager;
            _tooltip = tooltip;
            _selection = selection;
            _rewardDescription = rewardDescription;
            var stackView = _manager.References.InventoryStackViews[_rewardDescription.RewardStackId];
            _tooltipParams = new global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipParams
            {
                Caption = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Name),
                Text = global::I2.Loc.LocalizationManager.GetTermTranslation(stackView.Description)
            };
            Container.RewardIcon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.RewardIcon.SetNativeSize();
            Container.AmountLabel.text = _rewardDescription.PriceAmount.ToString();
            _selection.Selected += OnSelected;
            _waitTics = 3000000;
        }

        // PORTED_RVA: 0x509ee08
        public void SetupAmountColor(int amount)
        {
            Container.AmountLabel.color = _rewardDescription.PriceAmount <= amount ? Container.ActiveColor : Container.InactiveColor;
        }

        // PORTED_RVA: 0x509ee84
        private void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription> self, global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription oldItem, global::Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription newItem)
        {
            Container.BackgroundImage.sprite = _rewardDescription == newItem ? Container.ActiveSprite : Container.InactiveSprite;
        }

        // PORTED_RVA: 0x509eec4
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _press = true;
            _pressTs = global::System.DateTime.Now.Ticks;
        }

        // PORTED_RVA: 0x509ef44
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_tooltip != null)
            {
                _tooltip.Hide();
            }
            if (!_press)
            {
                return;
            }
            _press = false;
            _selection.Item = _rewardDescription;
        }

        // PORTED_RVA: 0x509effc
        public void Update()
        {
            if (!_press || global::System.DateTime.Now.Ticks - _pressTs <= _waitTics)
            {
                return;
            }
            _press = false;
            if (_tooltip != null)
            {
                _tooltipParams.Offset = global::UnityEngine.Vector3.up * (Container.RootTransform.rect.height * 0.5f);
                _tooltipParams.Position = Container.RootTransform.position;
                _tooltip.Show(_tooltipParams);
            }
        }

        // PORTED_RVA: 0x509f1a0
        public override void Dispose()
        {
            _press = false;
            if (_tooltip != null)
            {
                _tooltip.Hide();
            }
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
        }

        // PORTED_RVA: 0x509f2a4
        public ReputationRewardController()
        {
        }
    }
}
