// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportCargoCellController
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportCargoCellController : ControllerBase
    {
        public TransportCargoCellContainer Container;
        private IInventoryCell _cell;
        private GameManager _manager;
        private ContentView _contentView;
        private TransportModel _transportModel;
        private CharacterModel _characterModel;
        private BattleContext _battleContext;
        private DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private DragBoxRewardViewBinder _dragBoxRewardViewBinder;

        // PORTED_RVA: 0x505e854
        public void Init(GameManager manager, IInventoryCell cell, BattleContext context, CharacterModel character, TransportModel transport)
        {
            _battleContext = context;
            _characterModel = character;
            _transportModel = transport;
            _manager = manager;
            _cell = cell;
            if (!_cell.IsEmpty() && _cell.Stack.HasBehaviours)
            {
                _cell.Stack.InitBehaviours(_cell.Entity.Context, _cell.Entity);
            }
            _cell.StackAdded += OnStackAdded;
            _cell.StackRemoved += OnStackRemoved;
            _contentView = _manager.References.ContentViews["transport_cargo_cell_panel"];
            string converterId = _contentView.ParamsNode.GetString("reputation_converter_id");
            string iconId = _contentView.ParamsNode.GetString("reputation_icon_id");
            int repState = _contentView.ParamsNode.GetInt("rewards_reputation_state", 1);
            DragBoxRewardViewSettings settings = new DragBoxRewardViewSettings(converterId, iconId, repState);
            _dragBoxRewardViewResolver = new DragBoxRewardViewResolver(_manager, settings);
            _dragBoxRewardViewBinder = new DragBoxRewardViewBinder(_manager, Container.Icon.transform.parent);
            UpdateCell();
        }

        // PORTED_RVA: 0x505f78c
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack.HasBehaviours)
            {
                stack.InitBehaviours(_cell.Entity.Context, _cell.Entity);
            }
            UpdateCell();
        }

        // PORTED_RVA: 0x505fa08
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack.HasBehaviours)
            {
                stack.DisposeBehaviours(_cell.Entity);
            }
            UpdateCell();
        }

        // PORTED_RVA: 0x505efd4
        private void UpdateCell()
        {
            ContentView contentView = _manager.References.ContentViews["transport_cargo_cell_panel"];
            string resolverId = contentView.ParamsNode.GetString("take_cargo_button_resolver");
            ILocationActionResolver resolver = _manager.References.LocationActionResolversDescriptions[resolverId];
            if (!_cell.IsEmpty())
            {
                InventoryStackView stackView = _manager.References.InventoryStackViews[_cell.Stack.GetDescription().Id];
                Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                Container.Icon.SetAlpha(1f);
                Container.Icon.SetNativeSize();
                Container.CargoName.text = LocalizationManager.GetTermTranslation(stackView.Name);
                Container.TakeCargoButtonState.State = 1;
                Container.TakeCargoButton.interactable = resolver.Check(_battleContext, _characterModel, _transportModel.TransportDragBoxModel, new Reasoner()) && _manager.References.LocationsView[_manager.LocationsManager.Current.Description.Id].DraggingAvailable;
                _dragBoxRewardViewBinder.Apply(_dragBoxRewardViewResolver.Resolve(_cell.Stack));
            }
            else
            {
                Container.Icon.sprite = _manager.LoadManager.GetSprite(_contentView.Sprite);
                Container.Icon.SetAlpha(0.33f);
                Container.Icon.SetNativeSize();
                Container.CargoName.text = LocalizationManager.GetTermTranslation(_contentView.Description);
                Container.TakeCargoButtonState.State = 0;
                _dragBoxRewardViewBinder.Hide();
            }
            Container.CargoLabel.text = LocalizationManager.GetTermTranslation(_contentView.Name);
            Container.TakeCargoButtonLabel.text = LocalizationManager.GetTermTranslation(_contentView.ParamsNode.GetString("take_button_label"));
        }

        // PORTED_RVA: 0x505fb9c
        public override void Dispose()
        {
            if (_cell == null)
            {
                return;
            }
            _cell.StackAdded -= OnStackAdded;
            _cell.StackRemoved -= OnStackRemoved;
        }

        // PORTED_RVA: 0x505fd58
        public TransportCargoCellController()
        {
        }
    }
}
