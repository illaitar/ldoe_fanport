// PORTED_CLASS: LdoeClient.Models.Contracts.ContractModel
using System;
using System.Linq;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.CharacterDescription;
using Models.Model.Contracts.Contract;
using Models.Model.Contracts.ContractOption;

namespace LdoeClient.Models.Contracts
{
    public class ContractModel : IContractModel
    {
        private readonly IContract _userContract;
        private readonly IField<IContractOptionDescription> _optionField;
        private readonly IField<bool> _startedField;
        private readonly IField<int> _userAmountField;
        private IContract _battleContract;
        private IField<int> _battleAmountField;
        private bool _expired;
        private bool _buttonIsLocked;

        // PORTED_RVA: 0x89c2724
        // PORTED_RVA: 0x89c27c0
        public event Action EnableChanged;

        // PORTED_RVA: 0x89c285c
        // PORTED_RVA: 0x89c28f8
        public event Action ProgressChanged;

        // PORTED_RVA: 0x89c2994
        // PORTED_RVA: 0x89c2a30
        public event Action StateChanged;

        // PORTED_RVA: 0x89c2acc
        // PORTED_RVA: 0x89c2b68
        public event Action ButtonLockChanged;

        // PORTED_RVA: 0x89c4514
        public string Id => _userContract.Description.Id;

        // PORTED_RVA: 0x89c4628
        public long Ts
        {
            get
            {
                if (!_userContract.Description.IsUserService && _battleContract != null)
                {
                    return Math.Max(_userContract.Ts, _battleContract.Ts);
                }
                return _userContract.Ts;
            }
        }

        // PORTED_RVA: 0x89c48d0
        public long OrderIndex => Ts;

        // PORTED_RVA: 0x89c48d4
        public bool IsEnabled => _optionField.Value != null && !_expired;

        // PORTED_RVA: 0x89c498c
        public bool IsActive => IsEnabled && _startedField.Value;

        // PORTED_RVA: 0x89c4a4c
        public ContractState ContractState
        {
            get
            {
                if (!_startedField.Value)
                {
                    return ContractState.Available;
                }
                return CurrentProgress >= MaxProgress ? ContractState.Completed : ContractState.InProgress;
            }
        }

        // PORTED_RVA: 0x89c37ec
        public int CurrentProgress
        {
            get
            {
                if (_userContract.Description.IsUserService)
                {
                    return _userContract.Amount;
                }
                bool started = _userContract.Started;
                if (_battleContract != null && _battleContract.Option != null && _battleContract.Started && _battleContract.StartTs == _userContract.StartTs && started)
                {
                    return _battleContract.Amount;
                }
                return _userContract.Amount;
            }
        }

        // PORTED_RVA: 0x89c3c14
        public int MaxProgress => _userContract.Option == null ? 0 : _userContract.Option.Amount;

        // PORTED_RVA: 0x89c4b20
        public ICharacterDescription TargetCharacter => _userContract.Option == null ? null : _userContract.Option.Characters.FirstOrDefault();

        // PORTED_RVA: 0x89c4ccc
        public int SilverReward => _userContract.Option == null ? 0 : _userContract.Option.SilverReward;

        // PORTED_RVA: 0x89c4e5c
        public int RewardMultiplier => _userContract.Option == null ? 0 : _userContract.Option.Modifier;

        // PORTED_RVA: 0x89c4fec
        public bool IsHighModifier => _userContract.Option != null && _userContract.Option.IsHighModifier;

        // PORTED_RVA: 0x89c517c
        public bool ButtonIsLocked => _buttonIsLocked;

        // PORTED_RVA: 0x89c2c04
        public ContractModel(IUpdater<IUserEntity> updater, IContract contract)
        {
            _userContract = contract;
            _optionField = new GenericField<IContract, IContractOptionDescription>(
                updater,
                handler => contract.OptionUpdated += handler,
                handler => contract.OptionUpdated -= handler,
                () => contract.Option);
            _startedField = new GenericField<IContract, bool>(
                updater,
                handler => contract.StartedUpdated += handler,
                handler => contract.StartedUpdated -= handler,
                () => contract.Started);
            _userAmountField = new GenericField<IContract, int>(
                updater,
                handler => contract.AmountUpdated += handler,
                handler => contract.AmountUpdated -= handler,
                () => contract.Amount);
        }

        // PORTED_RVA: 0x89c2ff8
        public void InitBattle(IUpdater<IBattleCharacterEntity> updater)
        {
            _expired = false;
            _battleContract = updater.Entity.Contracts[_userContract.Id];
            var battleContract = _battleContract;
            _battleAmountField = new GenericField<IContract, int>(
                updater,
                handler => battleContract.AmountUpdated += handler,
                handler => battleContract.AmountUpdated -= handler,
                () => battleContract.Amount);
            _battleAmountField.AddListener();
            _battleAmountField.ValueChanged += OnAmountChange;
            EnableChanged?.Invoke();
        }

        // PORTED_RVA: 0x89c34fc
        public void ClearBattle()
        {
            _battleContract = null;
            _battleAmountField.RemoveListener();
            _battleAmountField.ValueChanged -= OnAmountChange;
            _battleAmountField = null;
        }

        // PORTED_RVA: 0x89c368c
        public void Expire()
        {
            _expired = true;
            EnableChanged?.Invoke();
        }

        // PORTED_RVA: 0x89c36b0
        private void OnOptionChange(string entityId, IContractOptionDescription oldValue, IContractOptionDescription newValue)
        {
            _expired = false;
            EnableChanged?.Invoke();
            UnlockButton();
        }

        // PORTED_RVA: 0x89c371c
        private void OnStartedChange(string entityId, bool oldValue, bool newValue)
        {
            StateChanged?.Invoke();
            UnlockButton();
        }

        // PORTED_RVA: 0x89c3764
        private void OnAmountChange(string entityId, int oldValue, int newValue)
        {
            ProgressChanged?.Invoke();
            if (CurrentProgress == MaxProgress)
            {
                StateChanged?.Invoke();
            }
            UnlockButton();
        }

        // PORTED_RVA: 0x89c3da0
        public void AddListener()
        {
            _optionField.AddListener();
            _startedField.AddListener();
            _userAmountField.AddListener();
            _optionField.ValueChanged += OnOptionChange;
            _startedField.ValueChanged += OnStartedChange;
            _userAmountField.ValueChanged += OnAmountChange;
        }

        // PORTED_RVA: 0x89c413c
        public void RemoveListener()
        {
            _optionField.RemoveListener();
            _startedField.RemoveListener();
            _userAmountField.RemoveListener();
            _optionField.ValueChanged -= OnOptionChange;
            _startedField.ValueChanged -= OnStartedChange;
            _userAmountField.ValueChanged -= OnAmountChange;
        }

        // PORTED_RVA: 0x89c44f0
        public void LockButton()
        {
            _buttonIsLocked = true;
            ButtonLockChanged?.Invoke();
        }

        // PORTED_RVA: 0x89c36fc
        public void UnlockButton()
        {
            _buttonIsLocked = false;
            ButtonLockChanged?.Invoke();
        }
    }
}
