// PORTED_CLASS: LdoeClient.Models.Clan.ExpBonusModel
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using Models.Model.ClanMember;

namespace LdoeClient.Models.Clan
{
    public class ExpBonusModel : IExpBonusModel
    {
        private readonly IClanMember _clanMember;
        private readonly ITimers _timers;
        private readonly INow _now;
        private long _timerEndTs;
        private IDisposable _timer;

        // PORTED_RVA: 0x89d2f90
        // PORTED_RVA: 0x89d3040
        public event Action<IClanMember> ExpBonusStarted;

        // PORTED_RVA: 0x89d30f0
        // PORTED_RVA: 0x89d31a0
        public event Action<IClanMember> ExpBonusExpired;

        // PORTED_RVA: 0x89d360c
        public bool IsExpBonusExist => _now.Get < _clanMember.ExpBonus;

        // PORTED_RVA: 0x89d3250
        public ExpBonusModel(IClanMember clanMember, ITimers timers, INow now)
        {
            _clanMember = clanMember;
            _timers = timers;
            _now = now;
        }

        // PORTED_RVA: 0x89d32b0
        private void CreateTimer()
        {
            _timerEndTs = _clanMember.ExpBonus;
            _timer = _timers.StartTimer(_clanMember.ExpBonus, OnElapsed);
            ExpBonusStarted?.Invoke(_clanMember);
        }

        // PORTED_RVA: 0x89d34dc
        private void RemoveTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
                _timerEndTs = 0L;
            }
        }

        // PORTED_RVA: 0x89d3594
        private void OnElapsed()
        {
            _timer = null;
            ExpBonusExpired?.Invoke(_clanMember);
        }

        // PORTED_RVA: 0x89d35e4
        private void OnExpBonusChanged(IClanMember clanmember, long oldvalue, long newvalue)
        {
            if (_timerEndTs != newvalue)
            {
                RemoveTimer();
                CreateTimer();
            }
        }

        // PORTED_RVA: 0x89d3738
        public void AddListeners()
        {
            if (IsExpBonusExist)
            {
                CreateTimer();
            }
            _clanMember.ExpBonusChanged += OnExpBonusChanged;
        }

        // PORTED_RVA: 0x89d3840
        public void RemoveListeners()
        {
            RemoveTimer();
            _clanMember.ExpBonusChanged -= OnExpBonusChanged;
        }
    }
}
