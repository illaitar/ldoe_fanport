// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionMissionPanelController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelContainer _container;
        private global::Models.Model.Battler.BattlerData.IBattlerModel _battlerModel;
        // PORTED_RVA: 0x51884d4
        // PORTED_RVA: 0x51884dc
        public bool IsClaimed { get; private set; }

        // PORTED_RVA: 0x51884e4
        public void Init(global::Models.Model.Battler.BattlerData.IBattlerModel battlerModel)
        {
            _battlerModel = battlerModel;
        }

        // PORTED_RVA: 0x5187af8
        public void Show(global::Models.Model.Battler.Missions.IBattlerMissionDescription description, bool isCurrent, int level = 0)
        {
            _container.SetActive(true);
            if (IsOnceCompleted(_battlerModel, description.Id))
            {
                _container.SetState(2);
                _container.SetProgressLine(1f);
            }
            else
            {
                _container.SetState(isCurrent ? 1 : 0);
                _container.SetProgressLine(0f);
            }

            _container.SetLevel(level);
        }

        // PORTED_RVA: 0x51884ec
        private bool IsOnceCompleted(global::Models.Model.Battler.BattlerData.IBattlerModel battlerModel, string missionId)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.BattlerData.IBattlerMission> mission =
                battlerModel.Get(missionId);
            return mission.IsRight && mission.AsRight.IsOnceCompleted;
        }

        // PORTED_RVA: 0x5188090
        public void UpdateClaimedState(bool value, bool completed)
        {
            IsClaimed = value;
            _container.SetRewardAvailableStare(value, completed);
        }

        // PORTED_RVA: 0x5187c70
        public void Hide()
        {
            _container.SetActive(false);
        }

        // PORTED_RVA: 0x51886f4
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x51886f8
        public ExpeditionMissionPanelController() { }
    }
}
