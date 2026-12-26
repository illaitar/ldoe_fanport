// PORTED_CLASS: LdoeClient.Models.Battle.LeaveBattleModel
#pragma warning disable 0414
using Framework.Legacy.Core.Collection;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Metro;
using LdoeClient.Utils;
using Models.Model.BattleDescription;
using Models.Model.MapPoint;
using Models.Model.SquadLocationDescription;

namespace LdoeClient.Models.Battle
{
    public class LeaveBattleModel : ILeaveBattleModel, IListener
    {
        private readonly IUserModel _user;
        private readonly IUserBattleModel _userBattleModel;
        private readonly IBattleModel _battleModel;
        private readonly IMetroEntranceModel _metroEntranceModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IHomeModel _homeModel;
        private readonly IReadOnlyCollection<ISquadLocationDescription> _squadLocationDescriptions;
        private bool _isHome;
        private bool _isSquad;
        private bool _isApartment;
        private bool _isPvp;
        private IPlayerEntityModel _playerEntityModel;
        private HomeState _homeState;
        private bool _isCoop;

        // PORTED_RVA: 0x8a11720
        public LeaveBattleModel(
            IUserModel user,
            IUserBattleModel userBattleModel,
            IBattleModel battleModel,
            IMetroEntranceModel metroEntranceModel,
            IEntitiesModel entitiesModel,
            IHomeModel homeModel,
            IReadOnlyCollection<ISquadLocationDescription> squadLocationDescriptions)
        {
            _user = user;
            _userBattleModel = userBattleModel;
            _battleModel = battleModel;
            _metroEntranceModel = metroEntranceModel;
            _entitiesModel = entitiesModel;
            _homeModel = homeModel;
            _squadLocationDescriptions = squadLocationDescriptions;
            AddListener();
        }

        // PORTED_RVA: 0x8a117e8
        public void AddListener()
        {
            _battleModel.BattleStarted += OnBattleStarted;
        }

        // PORTED_RVA: 0x8a118dc
        public void RemoveListener()
        {
            _battleModel.BattleStarted -= OnBattleStarted;
        }

        // PORTED_RVA: 0x8a119d0
        private void OnBattleStarted()
        {
            _homeState = _homeModel.CurrentState;
            IBattleDescription currentBattle = _battleModel.FieldCurrentBattle;
            _isHome = currentBattle.IsHome && !_metroEntranceModel.IsInMetroLocation;
            _isSquad = currentBattle.IsSquad;
            _isApartment = currentBattle.IsApartment;
            _isPvp = currentBattle.IsPvp;
            _isCoop = _battleModel.InCoopPartyBattle;
            _playerEntityModel = _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
        }

        // PORTED_RVA: 0x8a11ec4
        public ExitBattleNextStep GetNextExitStep()
        {
            ClientLogger.LogFormat(
                LogChannel.SYNC_BATTLE_UPDATE,
                "LeaveBattleModel.GetNextExitStep IsBattleFound={0} IsLive={1} IsHome={2} IsSquad={3} IsApartment={4} homeState={5} currentHomeState={6}",
                _userBattleModel.IsBattleFound,
                _playerEntityModel.HealthModel.IsLive,
                _isHome,
                _isSquad,
                _isApartment,
                _homeState,
                _homeModel.CurrentState);

            if (_userBattleModel.IsBattleFound)
            {
                return ExitBattleNextStep.JoinToExistsBattle;
            }

            if (_isCoop)
            {
                return ExitBattleNextStep.SingleGlobalMap;
            }

            IMapPointDescription currentPoint = _user.GlobalMapUserModel.CurrentPoint;
            if (currentPoint == null)
            {
                return ExitBattleNextStep.GlobalMap;
            }

            if (!_playerEntityModel.HealthModel.IsLive)
            {
                if (currentPoint.Id != "home")
                {
                    return ExitBattleNextStep.GlobalMap;
                }

                switch (_homeModel.CurrentState)
                {
                    case HomeState.Slums:
                    case HomeState.Dormitory:
                    case HomeState.Clan:
                        return ExitBattleNextStep.Battle;
                    default:
                        return ExitBattleNextStep.GlobalMap;
                }
            }

            if (!_isHome)
            {
                if (_isSquad || _isApartment || _isPvp)
                {
                    return ExitBattleNextStep.Battle;
                }

                return ExitBattleNextStep.GlobalMap;
            }

            if (_homeState == _homeModel.CurrentState)
            {
                return ExitBattleNextStep.GlobalMap;
            }

            switch (_homeModel.CurrentState)
            {
                case HomeState.Slums:
                case HomeState.Dormitory:
                case HomeState.Clan:
                    return ExitBattleNextStep.Battle;
                default:
                    return ExitBattleNextStep.GlobalMap;
            }
        }

        // PORTED_RVA: 0x8a12788
        public void Clear()
        {
        }
    }
}
