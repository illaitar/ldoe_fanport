// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotMachineViewModel
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class SlotMachineViewModel
    {
        private const string BetSaveDataId = "slot_machine_bet";
        private int _rewardAmount;
        private int _comboWeightMax;
        private int _multiplierIndex;
        private int _savedMultiplierIndex;
        private readonly int[] _tripleMask = new int[3];
        private readonly int[][] _doubleMask = new int[][]
        {
            new int[] { 0, 0, 1 },
            new int[] { 0, 1, 0 },
            new int[] { 1, 0, 0 }
        };
        private bool _autoSpin;
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _costAmount;
        private global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _costReward;
        private global::Assets.Core.Models.Randoms.IRandomModel _randomModel;
        private global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineComboViewDescription _combo;
        private global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.ISlotMachineObjectContainer _slotMachineContainer;
        private readonly global::Assets.Core.Models.Entity.EntityContext _context;
        private readonly global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineViewDescription _slotsViewDescription;
        private global::Assets.Core.Any.ITimer _timer = global::Assets.Core.Any.EmptyTimer.Instance;
        private global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _raiseBetReward;
        private int _previousBet;
        private bool _inited;

        // PORTED_RVA: 0x4c9c8a8
        // PORTED_RVA: 0x4c9e794
        public event global::System.Action SpinComplete;

        // PORTED_RVA: 0x4c9c748
        // PORTED_RVA: 0x4c9e634
        public event global::System.Action<bool> ActiveUi;

        // PORTED_RVA: 0x4c9c7f8
        // PORTED_RVA: 0x4c9e6e4
        public event global::System.Action<bool> Auto;

        // PORTED_RVA: 0x4c9c944
        // PORTED_RVA: 0x4c9e830
        public event global::System.Action<string, string> ShowNotification;

        // PORTED_RVA: 0x4c9e9c8
        // PORTED_RVA: 0x4c9e9d0
        public bool SpinLock { get; private set; }

        public bool IsAutoSpin
        {
            // PORTED_RVA: 0x4c9e9d8
            get => _autoSpin;
            // PORTED_RVA: 0x4c9e9e0
            private set
            {
                _autoSpin = value;
                Auto?.Invoke(value);
            }
        }

        // PORTED_RVA: 0x4c9ea04
        // PORTED_RVA: 0x4c9ea0c
        public global::Assets.Core.Models.Resources.IResource CoinsResource { get; private set; }

        // PORTED_RVA: 0x4c9ea14
        // PORTED_RVA: 0x4c9ea1c
        public global::Assets.Core.Models.Resources.IResource SuperGameAttemptsResource { get; private set; }

        // PORTED_RVA: 0x4c9b508
        public SlotMachineViewModel(global::Assets.Core.Models.Entity.EntityContext context, string contentId)
        {
            _context = context;
            _slotsViewDescription = new global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineViewDescription(_context.References.ContentViews[contentId].ParamsNode);
        }

        // PORTED_RVA: 0x4c9b778
        public void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.ISlotMachineObjectContainer slotMachineContainer)
        {
            if (_inited)
            {
                return;
            }
            _slotMachineContainer = slotMachineContainer;
            _inited = true;
            _randomModel = _context.Player.RandomModels[_slotsViewDescription.RandomId];
            _costAmount = _context.References.Amounts[_slotsViewDescription.CostAmountId].Amount;
            _costReward = _context.References.Rewards[_slotsViewDescription.CostRewardId].Reward;
            _raiseBetReward = _context.References.Rewards[_slotsViewDescription.RaiseBetRewardId].Reward;
            SuperGameAttemptsResource = _context.Player.Resources.Get<global::Assets.Core.Models.Resources.IResource>(_slotsViewDescription.SuperGameAttemptsResourceId);
            CoinsResource = _context.Player.Resources.Get<global::Assets.Core.Models.Resources.IResource>(_slotsViewDescription.CoinsResourceId);
            _comboWeightMax = 0;
            foreach (global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineComboViewDescription combo in _slotsViewDescription.Combos)
            {
                _comboWeightMax += combo.Weight;
            }
            int bet = LoadBet();
            _previousBet = bet;
            TryToSetBet(bet);
            SpinLock = true;
            Attach();
        }

        // PORTED_RVA: 0x4c9f108
        public void TryToSetBet(int bet)
        {
            while (GetBet() < bet && IncBet())
            {
            }
            while (GetBet() > bet && DecBet())
            {
            }
        }

        // PORTED_RVA: 0x4c9d92c
        public int GetBet()
        {
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddDouble("multiplier", _slotsViewDescription.CostMultipliers[_multiplierIndex]);
            return (int)_costAmount.Generate(_context.Player, args);
        }

        // PORTED_RVA: 0x4c9daf8
        public int GetShowDropChanceState()
        {
            return (int)_context.References.Amounts[_slotsViewDescription.ShowDropChanceStateId].Amount.Generate(_context.Player, _context.Arguments);
        }

        // PORTED_RVA: 0x4c9ca44
        public void CheckSuperGame()
        {
            if (SuperGameAttemptsResource.GetAmount() > 0.0)
            {
                OnSuperGameStart();
            }
            else
            {
                SpinLock = false;
            }
        }

        // PORTED_RVA: 0x4c9ccb0
        public void Spin()
        {
            SpinLock = true;
            _savedMultiplierIndex = _multiplierIndex;
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddDouble("multiplier", _slotsViewDescription.CostMultipliers[_savedMultiplierIndex]);
            _costReward.Award(_context.Player, args);
            int bet = GetBet();
            if (bet > _previousBet)
            {
                _raiseBetReward.Award(_context.Player, _context.Arguments);
            }
            _previousBet = bet;
            global::System.ValueTuple<global::System.Collections.Generic.Dictionary<int, int>, int> weights =
                _slotsViewDescription.VariantsDescription.GetVariantsWeights(_context.Player, args);
            int rand = _randomModel.FromRange(0, weights.Item2, true);
            int currentWeight = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<int, int> pair in weights.Item1)
            {
                currentWeight += pair.Value;
                if (currentWeight >= rand)
                {
                    Process(pair);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4c9f898
        private void Process(global::System.Collections.Generic.KeyValuePair<int, int> variant)
        {
            global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward =
                _context.References.Rewards[_slotsViewDescription.VariantsDescription.Variants[variant.Key].RewardId].Reward;
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddDouble("multiplier", _slotsViewDescription.CostMultipliers[_savedMultiplierIndex]);
            reward.Award(_context.Player, args);
            global::System.Collections.Generic.KeyValuePair<int, bool>[] results = new global::System.Collections.Generic.KeyValuePair<int, bool>[3];
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotGameResult gameResult =
                global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotGameResult.None;
            if (variant.Key == 0)
            {
                global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int> { 0, 1, 2, 3, 4, 5, 6 };
                for (int i = 0; i < 3; i++)
                {
                    int val = list[global::UnityEngine.Random.Range(0, list.Count)];
                    list.Remove(val);
                    results[i] = new global::System.Collections.Generic.KeyValuePair<int, bool>(val, false);
                }
            }
            else if (variant.Key == 1 || variant.Key == 2)
            {
                gameResult = Combo(results);
            }
            else if (variant.Key == 3)
            {
                results = new global::System.Collections.Generic.KeyValuePair<int, bool>[]
                {
                    new global::System.Collections.Generic.KeyValuePair<int, bool>(6, true),
                    new global::System.Collections.Generic.KeyValuePair<int, bool>(6, true),
                    new global::System.Collections.Generic.KeyValuePair<int, bool>(6, true)
                };
                gameResult = global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotGameResult.Super;
            }
            _slotMachineContainer.Spin(results, _autoSpin, gameResult);
        }

        // PORTED_RVA: 0x4ca0034
        private global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotGameResult Combo(global::System.Collections.Generic.KeyValuePair<int, bool>[] results)
        {
            int rand = _randomModel.FromRange(0, _comboWeightMax, true);
            int currentWeight = 0;
            int index = 0;
            for (int i = 0; i < _slotsViewDescription.Combos.Count; i++)
            {
                currentWeight += _slotsViewDescription.Combos[i].Weight;
                if (rand <= currentWeight)
                {
                    index = i;
                    break;
                }
            }
            _combo = _slotsViewDescription.Combos[index];
            int[] mask = index < 7 ? _doubleMask[global::UnityEngine.Random.Range(0, 3)] : _tripleMask;
            global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int> { 0, 1, 2, 3, 4, 5, 6 };
            list.Remove(_combo.Value);
            for (int i = 0; i < 3; i++)
            {
                if (mask[i] == 0)
                {
                    results[i] = new global::System.Collections.Generic.KeyValuePair<int, bool>(_combo.Value, true);
                }
                else
                {
                    int val = list[global::UnityEngine.Random.Range(0, list.Count)];
                    results[i] = new global::System.Collections.Generic.KeyValuePair<int, bool>(val, false);
                }
            }
            return index > 6
                ? global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotGameResult.Good
                : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotGameResult.Simple;
        }

        // PORTED_RVA: 0x4c9d29c
        public void AutoSpin()
        {
            IsAutoSpin = !IsAutoSpin;
        }

        // PORTED_RVA: 0x4c9da88
        public global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition GetBetPosition()
        {
            if (_multiplierIndex == 0)
            {
                return global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition.Left;
            }
            if (_multiplierIndex == _slotsViewDescription.CostMultipliers.Count - 1)
            {
                return global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition.Right;
            }
            return global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition.Middle;
        }

        // PORTED_RVA: 0x4c9d330
        public bool IncBet()
        {
            int prev = _multiplierIndex;
            _multiplierIndex = global::UnityEngine.Mathf.Min(_multiplierIndex + 1, _slotsViewDescription.CostMultipliers.Count - 1);
            if (_multiplierIndex != prev)
            {
                SaveBet();
            }
            return _multiplierIndex != prev;
        }

        // PORTED_RVA: 0x4c9d3ec
        public bool DecBet()
        {
            int prev = _multiplierIndex;
            _multiplierIndex = global::UnityEngine.Mathf.Max(_multiplierIndex - 1, 0);
            if (_multiplierIndex != prev)
            {
                SaveBet();
            }
            return _multiplierIndex != prev;
        }

        // PORTED_RVA: 0x4ca0610
        private void SaveBet()
        {
            global::Utils.LdoePlayerPrefs.SetInt(BetSaveDataId, GetBet());
        }

        // PORTED_RVA: 0x4c9f088
        private int LoadBet()
        {
            return global::Utils.LdoePlayerPrefs.GetInt(BetSaveDataId, GetBet());
        }

        // PORTED_RVA: 0x4c9cbe8
        public bool CheckPrice()
        {
            return CoinsResource.GetAmount() >= GetBet();
        }

        // PORTED_RVA: 0x4ca0690
        private void OnShowNotify()
        {
            if (_combo == null)
            {
                return;
            }
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddDouble("multiplier", _slotsViewDescription.CostMultipliers[_savedMultiplierIndex]);
            _context.References.Rewards[_combo.RewardId].Reward.Award(_context.Player, args);
            _rewardAmount = (int)_context.References.Amounts[_combo.AmountId].Amount.Generate(_context.Player, args);
            string text = global::I2.Loc.LocalizationManager.GetTermTranslation("slot_machine_caps") + string.Format(" +{0}", _rewardAmount);
            ShowNotification?.Invoke(text, "UI/token");
        }

        // PORTED_RVA: 0x4ca0b00
        private void OnSpinComplete()
        {
            if (_combo != null)
            {
                _slotMachineContainer.SimpleReward(_rewardAmount);
                _combo = null;
                global::Assets.Core.Manager.CryptoManager.SetForcedSave();
            }
            if (SuperGameAttemptsResource.GetAmount() > 0.0)
            {
                _slotMachineContainer.SuperGame();
            }
            else if (_autoSpin && CheckPrice())
            {
                Spin();
            }
            else
            {
                UnlockView();
            }
        }

        // PORTED_RVA: 0x4c9f39c
        private void OnSuperGameStart()
        {
            ActiveUi?.Invoke(false);
            _slotMachineContainer.ShowSuperGame(_context, _slotsViewDescription, OnSuperGameComplete);
        }

        // PORTED_RVA: 0x4ca0d7c
        private void OnSuperGameComplete()
        {
            if (!_inited)
            {
                return;
            }
            ActiveUi?.Invoke(true);
            if (SuperGameAttemptsResource.GetAmount() > 0.0)
            {
                SuperGameAttemptsResource.SetAmount(0.0);
                if (_autoSpin && CheckPrice())
                {
                    // PORTED_RVA: 0x4ca11f4
                    _timer = _context.ModelView.Timers.BuildTimer(1.0, _ => Spin());
                    return;
                }
            }
            UnlockView();
        }

        // PORTED_RVA: 0x4ca0d2c
        private void UnlockView()
        {
            SpinLock = false;
            IsAutoSpin = false;
            SpinComplete?.Invoke();
        }

        // PORTED_RVA: 0x4c9f174
        private void Attach()
        {
            _slotMachineContainer.SpinComplete += OnSpinComplete;
            _slotMachineContainer.ShowNotify += OnShowNotify;
            _slotMachineContainer.SuperGameStart += OnSuperGameStart;
        }

        // PORTED_RVA: 0x4ca0fc8
        private void Detach()
        {
            _slotMachineContainer.SpinComplete -= OnSpinComplete;
            _slotMachineContainer.ShowNotify -= OnShowNotify;
            _slotMachineContainer.SuperGameStart -= OnSuperGameStart;
        }

        // PORTED_RVA: 0x4c9df88
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            Detach();
            _slotMachineContainer.Exit();
            _timer.Stop();
        }
    }
}
