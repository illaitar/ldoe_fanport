// PORTED_CLASS: LdoeClient.Models.HomeModel
using System;
using System.Threading.Tasks;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Custom.Async;
using LdoeClient.Models.Clan;
using LdoeClient.Models.Dormitory;
using LdoeClient.Utils;
using Models.Model.BoolModel;

namespace LdoeClient.Models
{
    public class HomeModel : IHomeModel
    {
        private readonly ISlumsModel _slumsModel;
        private readonly IDormitoryModel _dormitoryModel;
        private readonly IUserModel _userModel;
        private readonly IClanConnectedModel _clanConnectedModel;
        private HomeState _currentState;

        // PORTED_RVA: 0x8945920
        // PORTED_RVA: 0x89459d0
        public event Action<HomeState, HomeState> Changed;

        // PORTED_RVA: 0x894679c
        public HomeState CurrentState => _currentState;

        // PORTED_RVA: 0x89467a4
        public bool IsStableState =>
            _currentState == HomeState.Slums ||
            _currentState == HomeState.Dormitory ||
            _currentState == HomeState.Clan ||
            _currentState == HomeState.CoopWaitingRoom;

        // PORTED_RVA: 0x8945a80
        public HomeModel(
            ISlumsModel slumsModel,
            IDormitoryModel dormitoryModel,
            IUserModel userModel,
            IClanConnectedModel clanConnectedModel)
        {
            _slumsModel = slumsModel;
            _dormitoryModel = dormitoryModel;
            _userModel = userModel;
            _clanConnectedModel = clanConnectedModel;
            _currentState = HomeState.None;
        }

        // PORTED_RVA: 0x8945afc
        public void Whole(bool isFirstWhole)
        {
            if (isFirstWhole)
            {
                _currentState = GetState();
            }
        }

        // PORTED_RVA: 0x8945d4c
        private void OnClanJoined()
        {
            _ = WaitForClanConnectedModelAndUpdate();
        }

        // PORTED_RVA: 0x8945d50
        private async IAwaiter<Unit> WaitForClanConnectedModelAndUpdate()
        {
            while (!_clanConnectedModel.IsConnected)
            {
                await Task.Yield();
            }

            Update();
            return Unit.unit;
        }

        // PORTED_RVA: 0x8945e18
        private void OnClanLeft()
        {
            Update();
        }

        // PORTED_RVA: 0x8945f40
        private void OnDormitoryJoined()
        {
            Update();
        }

        // PORTED_RVA: 0x8945f44
        private void OnDormitoryLeft()
        {
            Update();
        }

        // PORTED_RVA: 0x8945f48
        private void OnSlumsUpdated(IBoolModel model, bool oldvalue, bool newvalue)
        {
            Update();
        }

        // PORTED_RVA: 0x8945e1c
        private void Update()
        {
            SetState(GetState());
            ClientLogger.LogFormat(LogChannel.BATTLE_SESSION, "HomeModel.Update CurrentState={0}", _currentState);
        }

        // PORTED_RVA: 0x8945f80
        public void AddListeners()
        {
            _slumsModel.IsSlums.ValueChanged += OnSlumsUpdated;
            _dormitoryModel.Joined += OnDormitoryJoined;
            _dormitoryModel.Left += OnDormitoryLeft;
            _userModel.ClanJoined += OnClanJoined;
            _userModel.ClanLeft += OnClanLeft;
        }

        // PORTED_RVA: 0x8946388
        public void RemoveListeners()
        {
            _slumsModel.IsSlums.ValueChanged -= OnSlumsUpdated;
            _dormitoryModel.Joined -= OnDormitoryJoined;
            _dormitoryModel.Left -= OnDormitoryLeft;
            _userModel.ClanJoined -= OnClanJoined;
            _userModel.ClanLeft -= OnClanLeft;
        }

        // PORTED_RVA: 0x8945b18
        private HomeState GetState()
        {
            if (_userModel.HasClan)
            {
                return HomeState.Clan;
            }

            if (_slumsModel.IsSlums.Value)
            {
                return HomeState.Slums;
            }

            return _dormitoryModel.HasDormitory ? HomeState.Dormitory : HomeState.NeedJoinDormitory;
        }

        // PORTED_RVA: 0x8945f4c
        private void SetState(HomeState state)
        {
            if (_currentState != state)
            {
                HomeState oldState = _currentState;
                _currentState = state;
                Changed?.Invoke(oldState, state);
            }
        }
    }
}
