// PORTED_CLASS: LdoeClient.Models.Contracts.ContractsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using Framework.Legacy.Resource.Expiring;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.Contracts.ContractSettings;

namespace LdoeClient.Models.Contracts
{
    public class ContractsModel : IContractsModel
    {
        private readonly List<ContractModel> _contractModels;
        private readonly ExpiringResource _contractsUpdateResource;
        private readonly ITimers _timers;
        private readonly IBattleSessionModel _battleSessionModel;
        private readonly INow _userNow;
        private readonly INow _battleNow;
        private readonly IContractSettingsDescription _contractSettingsDescription;
        private int _activeCountractsCount;
        private IDisposable _contractsUpdateTimer;
        private bool _inBattle;

        // PORTED_RVA: 0x89c5970
        // PORTED_RVA: 0x89c5a0c
        public event Action AnyContractActiveChanged;

        // PORTED_RVA: 0x89c7398
        public bool IsAnyContractActive => _activeCountractsCount > 0;

        // PORTED_RVA: 0x89c73a8
        public long ContractsTimeLeft
        {
            get
            {
                double now = (_inBattle ? _battleNow : _userNow).Get;
                long begin = _contractsUpdateResource.Description.Begin;
                long period = _contractsUpdateResource.Description.Period;
                return (long)(period - (now - begin) % period);
            }
        }

        // PORTED_RVA: 0x89c6958
        private bool IsExpiredContractsExists
        {
            get
            {
                long begin = _contractsUpdateResource.Description.Begin;
                long period = _contractsUpdateResource.Description.Period;
                long currentPeriod = (_timers.Now - begin) / period;
                foreach (var contract in _contractModels)
                {
                    if (contract.IsActive && (contract.Ts - begin) / period < currentPeriod)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        // PORTED_RVA: 0x89c75e0
        public bool IsTakeAvailable
        {
            get
            {
                int activeCount = 0;
                foreach (var contract in _contractModels)
                {
                    if (contract.IsActive)
                    {
                        activeCount++;
                    }
                }
                return activeCount < _contractSettingsDescription.MaxContractsInProgress;
            }
        }

        // PORTED_RVA: 0x89c77a8
        public IEnumerable<IContractModel> Contracts => _contractModels;

        // PORTED_RVA: 0x89c5aa8
        public ContractsModel(IUpdater<IUserEntity> updater, ExpiringResource contractsUpdateResource, ITimers timers, IBattleSessionModel battleSessionModel, INow userNow, INow battleNow, IContractSettingsDescription contractSettingsDescription)
        {
            _contractsUpdateResource = contractsUpdateResource;
            _timers = timers;
            _battleSessionModel = battleSessionModel;
            _userNow = userNow;
            _battleNow = battleNow;
            _contractSettingsDescription = contractSettingsDescription;
            var contracts = updater.Entity.Contracts;
            _contractModels = new List<ContractModel>(contracts.Count);
            foreach (var contract in contracts)
            {
                _contractModels.Add(new ContractModel(updater, contract));
            }
        }

        // PORTED_RVA: 0x89c6038
        private void RemoveContractsTimer()
        {
            if (_contractsUpdateTimer != null)
            {
                _contractsUpdateTimer.Dispose();
            }
            _contractsUpdateTimer = null;
        }

        // PORTED_RVA: 0x89c60e4
        private void ExpireContracts()
        {
            foreach (var contract in _contractModels)
            {
                contract.Expire();
            }
            UpdateActiveContracts();
        }

        // PORTED_RVA: 0x89c639c
        private void StartTimer()
        {
            RemoveContractsTimer();
            long begin = _contractsUpdateResource.Description.Begin;
            long period = _contractsUpdateResource.Description.Period;
            long timeLeft = period - (_timers.Now - begin) % period;
            _contractsUpdateTimer = _timers.StartTimer(_timers.Now + timeLeft, OnContractUpdateTimeElapsed);
        }

        // PORTED_RVA: 0x89c6690
        private void OnContractUpdateTimeElapsed()
        {
            RemoveContractsTimer();
            ExpireContracts();
        }

        // PORTED_RVA: 0x89c623c
        private void UpdateActiveContracts()
        {
            _activeCountractsCount = 0;
            foreach (var contract in _contractModels)
            {
                if (contract.IsActive)
                {
                    _activeCountractsCount++;
                }
            }
            AnyContractActiveChanged?.Invoke();
        }

        // PORTED_RVA: 0x89c66a8
        public void InitBattle(IUpdater<IBattleCharacterEntity> updater)
        {
            foreach (var contract in _contractModels)
            {
                contract.InitBattle(updater);
            }
            UpdateActiveContracts();
            _inBattle = true;
        }

        // PORTED_RVA: 0x89c67f4
        public void ClearBattle()
        {
            foreach (var contract in _contractModels)
            {
                contract.ClearBattle();
            }
            _inBattle = false;
        }

        // PORTED_RVA: 0x89c692c
        private void OnStateChange()
        {
            UpdateActiveContracts();
            if (IsExpiredContractsExists)
            {
                ExpireContracts();
            }
        }

        // PORTED_RVA: 0x89c6c38
        public void AddListener()
        {
            foreach (var contract in _contractModels)
            {
                contract.StateChanged += OnStateChange;
                contract.AddListener();
            }
            _battleSessionModel.NewBattleSessionStarted += OnBattleStart;
            _battleSessionModel.CurrentBattleSessionClosed += OnBattleClose;
            CheckContractsForExpire();
        }

        // PORTED_RVA: 0x89c7094
        private void OnBattleStart()
        {
            RemoveContractsTimer();
        }

        // PORTED_RVA: 0x89c7098
        private void OnBattleClose()
        {
            CheckContractsForExpire();
        }

        // PORTED_RVA: 0x89c6f34
        private void CheckContractsForExpire()
        {
            if (IsExpiredContractsExists)
            {
                ExpireContracts();
                return;
            }
            foreach (var contract in _contractModels)
            {
                if (contract.IsActive)
                {
                    StartTimer();
                    break;
                }
            }
        }

        // PORTED_RVA: 0x89c709c
        public void RemoveListener()
        {
            foreach (var contract in _contractModels)
            {
                contract.StateChanged -= OnStateChange;
                contract.RemoveListener();
            }
            _battleSessionModel.NewBattleSessionStarted -= OnBattleStart;
            _battleSessionModel.CurrentBattleSessionClosed -= OnBattleClose;
            RemoveContractsTimer();
        }

        // PORTED_RVA: 0x89c75c4
        public bool IsTimeVisible(long maxVisibleDuration)
        {
            return ContractsTimeLeft <= maxVisibleDuration;
        }
    }
}
