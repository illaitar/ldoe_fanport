// PORTED_CLASS: LdoeClient.Models.Apartment.Permissions.ApartmentPermissionInputModel
using System;
using Framework.Legacy.Ecs.Timers;
using Models.ApartmentBattlePlayerType;

namespace LdoeClient.Models.Apartment.Permissions
{
    public class ApartmentPermissionInputModel : IApartmentPermissionInputModel
    {
        private readonly long _inputDelay;
        private readonly ITimers _timers;
        private IDisposable _timer;
        private ApartmentBattlePlayerType _input;
        private bool _isInited;

        // PORTED_RVA: 0x8a66398
        // PORTED_RVA: 0x8a66448
        public event Action<ApartmentBattlePlayerType> PermissionInput;

        // PORTED_RVA: 0x8a664f8
        // PORTED_RVA: 0x8a66594
        public event Action Inited;

        // PORTED_RVA: 0x8a66904
        public ApartmentBattlePlayerType Input => _input;

        // PORTED_RVA: 0x8a66630
        public ApartmentPermissionInputModel(ITimers timers, long inputDelay)
        {
            _timers = timers;
            _inputDelay = inputDelay;
        }

        // PORTED_RVA: 0x8a6666c
        public void Set(ApartmentBattlePlayerType input)
        {
            _timer?.Dispose();
            _input = input;
            TryCallInited();
            _timer = _timers.StartTimer(_timers.Now + _inputDelay, CallPermissionInput);
        }

        // PORTED_RVA: 0x8a66888
        private void TryCallInited()
        {
            if (!_isInited)
            {
                _isInited = true;
                Inited?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a668b4
        private void CallPermissionInput()
        {
            _timer = null;
            PermissionInput?.Invoke(_input);
        }
    }
}
