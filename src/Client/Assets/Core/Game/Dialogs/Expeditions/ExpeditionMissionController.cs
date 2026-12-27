// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionMissionController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionContainer _container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> _selection;
        private global::Models.Model.Battler.Missions.IBattlerMissionDescription _description;
        private global::Models.Model.Battler.BattlerData.IBattlerModel _battlerModel;
        private global::Assets.Core.Manager.GameManager _manager;
        private bool _isRegular;
        // PORTED_RVA: 0x518767c
        public global::Models.Model.Battler.Missions.IBattlerMissionDescription Description => _description;

        // PORTED_RVA: 0x5187684
        public float PositionX => _container.PositionX;

        // PORTED_RVA: 0x5187698
        public void Init(
            global::Assets.Core.Manager.GameManager manager,
            global::Models.Model.Battler.BattlerData.IBattlerModel battlerModel,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> selection)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerModel = battlerModel;
            _selection = selection;
            _container.PermanentReward.Init(_battlerModel);
            _container.SimpleReward.Init(_battlerModel);
            _selection.Selected += OnSelected;
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            _container.Button.onClick.AddListener(OnMissionClick);
        }

        // PORTED_RVA: 0x51878b4
        public void Show(global::Models.Model.Battler.Missions.IBattlerMissionDescription battlerMissionDescription, bool isCurrent, bool isLast)
        {
            _description = battlerMissionDescription;
            if (!_manager.References.BattlerMissions.TryGetValue(battlerMissionDescription.Id, out global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription clientDesc))
            {
                return;
            }

            _isRegular = clientDesc.IsRegular;
            _container.SetActive(true);
            _container.SetSelected(isCurrent);
            _container.SetActiveProgressBar(!isLast);
            if (_isRegular)
            {
                _container.SetState(0);
                _container.PermanentReward.Show(_description, isCurrent, clientDesc.MissionLevel);
                _container.SimpleReward.Hide();
                UpdateClaimedState(true);
            }
            else
            {
                _container.SetState(1);
                _container.SimpleReward.Show(_description, isCurrent, 0);
                _container.PermanentReward.Hide();
            }
        }

        // PORTED_RVA: 0x5188074
        private void OnSecondRateTick()
        {
            if (_description == null || !_isRegular)
            {
                return;
            }

            UpdateClaimedState(false);
        }

        // PORTED_RVA: 0x5187c90
        private void UpdateClaimedState(bool ignoreCurrentState)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.BattlerData.IBattlerMission> mission =
                _battlerModel.Get(_description.Id);
            if (mission.IsLeft)
            {
                _container.PermanentReward.UpdateClaimedState(false, false);
                return;
            }

            bool isRewardClaimed = mission.AsRight.IsRewardClaimed;
            if (_isRegular)
            {
                _container.SetTimerState(_battlerModel.GetTimerInfo().Item1);
            }

            if (ignoreCurrentState || isRewardClaimed != _container.PermanentReward.IsClaimed)
            {
                _container.PermanentReward.UpdateClaimedState(isRewardClaimed, mission.AsRight.IsOnceCompleted);
            }
        }

        // PORTED_RVA: 0x51880d0
        private void OnMissionClick()
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x5188124
        private void OnSelected(
            global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> self,
            global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController oldItem,
            global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController newItem)
        {
            if (_description == null)
            {
                return;
            }

            _container.SetSelected(newItem == this);
        }

        // PORTED_RVA: 0x51881c0
        public void Hide()
        {
            _container.SetActive(false);
        }

        // PORTED_RVA: 0x51881e0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _selection.Selected -= OnSelected;
            _container.Button.onClick.RemoveListener(OnMissionClick);
            _container.PermanentReward.Dispose();
            _container.SimpleReward.Dispose();
        }

        // PORTED_RVA: 0x51883b8
        public ExpeditionMissionController() { }
    }
}
