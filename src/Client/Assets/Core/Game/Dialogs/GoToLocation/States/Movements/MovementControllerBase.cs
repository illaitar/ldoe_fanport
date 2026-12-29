// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.MovementControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.RegionalEncounters;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public abstract class MovementControllerBase : ControllerBase
    {
        [SerializeField]
        protected CustomText _timeLabel;

        [SerializeField]
        private StateElementBase _rootEnabledState;

        [SerializeField]
        private Button _moveButton;

        // PORTED_RVA: 0x5016b40
        // PORTED_RVA: 0x5016bd0
        public event Action MovementStarted = delegate { };

        // PORTED_RVA: 0x5016ba0
        // PORTED_RVA: 0x5016bb0
        public bool IsMovementActive { get; private set; }

        // PORTED_RVA: 0x5016bd8
        // PORTED_RVA: 0x5016be0
        protected float Distance { get; private set; }

        // PORTED_RVA: 0x5016bf0
        // PORTED_RVA: 0x5016bf8
        protected GameManager Manager { get; private set; }

        // PORTED_RVA: 0x5016c08
        // PORTED_RVA: 0x5016c10
        protected GlobalMapMovement Movement { get; private set; }

        // PORTED_RVA: 0x5016c20
        // PORTED_RVA: 0x5016c28
        protected GlobalMapLocationDescription LocationDescription { get; private set; }

        // PORTED_RVA: 0x5016a40
        public void Init(GameManager manager, GlobalMapLocationDescription locationDescription)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            Manager = manager;
            Movement = Manager.Player.GlobalMapMovement;
            LocationDescription = locationDescription;
            Distance = Movement.GetStartDistance(locationDescription);
            Manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _moveButton.onClick.AddListener(MoveClick);
            OnInit();
            OnSecondsRateTick();
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x5016be4
        private void MoveClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                OnMoveClick();
                return;
            }
            if (!Movement.CheckMoveToPoint(LocationDescription))
            {
                return;
            }
            OnMoveClick();
        }

        protected abstract void OnMoveClick();

        // PORTED_RVA: 0x5011344
        protected void CallMovementStarted()
        {
            MovementStarted.Invoke();
        }

        // PORTED_RVA: 0x5010538
        protected bool IsLocationEventVisible()
        {
            if (!Movement.Events.TryGetValue(LocationDescription.Id, out IGlobalMapEvent @event))
            {
                return true;
            }
            return @event.IsVisible;
        }

        // PORTED_RVA: 0x5016c74
        protected async IAwaiter<bool> IsMovementAllowedAsync()
        {
            if (!IsMovementAvailable())
            {
                return false;
            }
            if (Manager.Player.RegionalEncountersModelProvider.TryGetAvailableModelByLocation(
                LocationDescription.Id,
                global::Assets.Core.Models.RegionalEncounters.RegionalEncountersModelProvider.Filter.ActiveEncounter,
                out global::Assets.Core.Models.RegionalEncounters.RegionalEncountersModel model,
                out string questId))
            {
                return await model.CheckAdditionalResourceLimitAsync(questId);
            }
            return true;
        }

        protected abstract bool IsMovementAvailable();

        // PORTED_RVA: 0x5011934
        protected void UpdateMoveButtonInteractable(bool additionalCondition = true)
        {
            if (!_moveButton.IsDestroyed())
            {
                _moveButton.interactable = additionalCondition && IsMovementAvailable();
            }
        }

        // PORTED_RVA: 0x500fd54
        protected void SetMovementActive(bool isActive)
        {
            _rootEnabledState.State = isActive ? 1 : 0;
            IsMovementActive = isActive;
        }

        protected abstract void OnSecondsRateTick();

        // PORTED_RVA: 0x50107ec
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _moveButton.onClick.RemoveListener(MoveClick);
        }

        // PORTED_RVA: 0x50108fc
        protected MovementControllerBase()
        {
        }
    }
}
