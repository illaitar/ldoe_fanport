// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionRefreshController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Common.ReactCore;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionRefreshController : IController
    {
        private const long RefreshIntervalMs = 1000L;
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly VisualElement _view;
        private IVisualElementScheduledItem _timer;

        // PORTED_RVA: 0x5304b28
        public CompanionRefreshController(GameManager manager, CompanionDialogModel model, VisualElement view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x530dd0c
        public void Activate()
        {
            _model.Companions.Changed += OnCompanionChanged;
            _manager.Player.Character.Inventories.InventoryChanged += OnInventoryChanged;
            _manager.Player.Character.Equip.InventoryChanged += OnInventoryChanged;
            _timer = _view.schedule.Execute(_model.Changed.Call).Every(RefreshIntervalMs);
        }

        // PORTED_RVA: 0x530e084
        public void Deactivate()
        {
            _timer?.Pause();
            _model.Companions.Changed -= OnCompanionChanged;
            _manager.Player.Character.Inventories.InventoryChanged -= OnInventoryChanged;
            _manager.Player.Character.Equip.InventoryChanged -= OnInventoryChanged;
        }

        // PORTED_RVA: 0x530e318
        private void OnCompanionChanged(string companionId)
        {
            _model.Changed.Call();
        }

        // PORTED_RVA: 0x530e33c
        private void OnInventoryChanged(IInventories inventories)
        {
            _model.Changed.Call();
        }
    }
}
