// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StartFishingLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.FishingFacilities.FishRewards;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Minigames;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StartFishingLocationAction : SimpleCharacterLocationActionBase<StartFishingMinigameLocationActionDescription>
    {
        private readonly BattleContext _battleContext;
        private readonly CharacterModel _character;
        private readonly ILocationObject _target;
        private readonly IInventories _inventories;
        private readonly IState _freezeState;
        private bool _stopCountdown;
        private double _timeToComplete;
        private double _timeToStart;
        private float _score;
        private double _nibblingTime;
        private double _nibblingDuration;
        private bool _nibbling;
        private bool _miniGameStarted;
        private IState _cancelled;
        private Arguments.Arguments _arguments;
        private Arguments.Arguments _rewardsArguments;
        private IRandomModel _random;
        public IMinigame Minigame;
        private MinigameDescription _minigameDescription;
        private bool _started;

        // PORTED_RVA: 0x45ab000
        // PORTED_RVA: 0x45ab0b0
        public event Action<bool> Nibbling;

        // PORTED_RVA: 0x45ab160
        // PORTED_RVA: 0x45ab1fc
        public event Action MissNibbling;

        // PORTED_RVA: 0x45ab298
        // PORTED_RVA: 0x45ab334
        public event Action OnStartMiniGame;

        // PORTED_RVA: 0x45ab3d0
        // PORTED_RVA: 0x45ab480
        public event Action<float> OnMinigameComplete;

        public FishInventoryStack FishStack
        {
            // PORTED_RVA: 0x45ab530
            get;
        }

        public IInventoryCell CurrentFishingRodCell
        {
            // PORTED_RVA: 0x45ab538
            get;
        }

        public double FishMass
        {
            // PORTED_RVA: 0x45ab540
            get;
            // PORTED_RVA: 0x45ab548
            private set;
        }

        public double FishPoints
        {
            // PORTED_RVA: 0x45ab550
            get;
            // PORTED_RVA: 0x45ab558
            private set;
        }

        public bool Record
        {
            // PORTED_RVA: 0x45ab560
            get;
            // PORTED_RVA: 0x45ab568
            private set;
        }

        public FishingChestRewardInfo RewardInfo
        {
            // PORTED_RVA: 0x45ab570
            get;
            // PORTED_RVA: 0x45ab578
            private set;
        }

        public bool StopCountdown
        {
            // PORTED_RVA: 0x45ab588
            get => _stopCountdown;
        }

        // PORTED_RVA: 0x45ab590
        public StartFishingLocationAction(StartFishingMinigameLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
            _battleContext = context;
            _target = target;
            _inventories = _target.GetInventory(_battleContext.LocationModel);
            List<FishInventoryStack> fishStacks = _inventories.GetStacksByTag<FishInventoryStack>("fish").ToList();
            FishStack = fishStacks[UnityEngine.Random.Range(0, fishStacks.Count)];

            float random = UnityEngine.Random.Range(0f, 1f);
            double chestChance = _battleContext.References.Amounts[Description.ChestProbabilityAmount].Amount.Generate(_battleContext.Player, null);
            string minigameId = random >= chestChance ? FishStack.FishDescription.FishingMinigame : FishStack.FishDescription.FishingWithChestMinigame;
            _minigameDescription = _battleContext.References.Minigames[minigameId];
            Minigame = FactoryManager.Factory.Build<IMinigame>(_minigameDescription.Type, new object[] { _battleContext, _minigameDescription });

            _character.States.Activate("fishing");
            CurrentFishingRodCell = GetCurrentFishingRod();
            _freezeState = _character.States["freezing"];
            _cancelled = _character.States["cancel_action"];
            _random = Context.Player.RandomModels[Description.RandomId];
        }

        // PORTED_RVA: 0x45abe80
        protected override void OnInit()
        {
            base.OnInit();
            _battleContext.LocationModel.TriggerChanged += LocationTriggerChanged;
            _character.States.Deactivate("busy");
        }

        // PORTED_RVA: 0x45abfcc
        protected override void OnStart()
        {
            FishStack.ChangeAmount(-1);
            if (FishStack.IsEmpty())
            {
                _inventories.RemoveStack(FishStack);
            }

            _cancelled.Changed += OnCancelled;
            _character.OnHit += OnCharacterHit;
            _freezeState.Changed += OnFreezed;

            _arguments = new Arguments.Arguments();
            _arguments.AddObject("fish_stack", FishStack);
            _arguments.AddObject("rod_stack", CurrentFishingRodCell.Stack);

            _rewardsArguments = new Arguments.Arguments();
            _rewardsArguments.AddObject("sublabel", FishStack.Id);

            _started = false;
            _timeToStart = Description.Delay;
            ResetNibblling(true);
            AttachFishingButton();

            CurrentFishingRodCell.StackRemoved += CurrentFishingRodCellOnStackRemoved;
            _character.WeaponCell.StackAdded += WeaponCellOnStackAdded;
        }

        // PORTED_RVA: 0x45ac718
        private void WeaponCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
        }

        // PORTED_RVA: 0x45ac760
        private void CurrentFishingRodCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
        }

        // PORTED_RVA: 0x45ac7a8
        private void LocationTriggerChanged(string triggerid, bool value)
        {
            if (value && triggerid == Description.CancelActionTrigger)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45ac840
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
            if (!_started)
            {
                UpdateStarted(deltaTime);
                return;
            }

            if (_miniGameStarted)
            {
                UpdateMinigame(deltaTime);
                return;
            }

            UpdateNibbling(deltaTime);
        }

        // PORTED_RVA: 0x45ac8f4
        private void UpdateStarted(double deltaTime)
        {
            _timeToStart -= deltaTime;
            _started = _timeToStart <= 0.0;
        }

        // PORTED_RVA: 0x45ac98c
        private void UpdateNibbling(double deltaTime)
        {
            _nibblingTime -= deltaTime;
            if (_nibbling)
            {
                _nibblingDuration -= deltaTime;
                if (_nibblingDuration > 0.0)
                {
                    return;
                }

                ResetNibblling(false);
                if (_nibbling)
                {
                    return;
                }
            }

            if (_nibblingTime <= 0.0)
            {
                SetNibbling();
            }
        }

        // PORTED_RVA: 0x45ac9f0
        private void SetNibbling()
        {
            _nibbling = true;
            _battleContext.LocationModel.SetTrigger(Description.NibblingLocationTrigger, true);
            CallNibbling(true);
        }

        // PORTED_RVA: 0x45ac910
        private void UpdateMinigame(double deltaTime)
        {
            if (_stopCountdown)
            {
                if (_timeToComplete <= 0.0)
                {
                    _stopCountdown = false;
                    Complete();
                }

                _timeToComplete -= deltaTime;
            }
        }

        // PORTED_RVA: 0x45acaa4
        private void InitMinigame()
        {
            if (Minigame.Inited)
            {
                return;
            }

            StartRewardAward();
            Minigame.Init(_battleContext, _arguments);
            _battleContext.LocationModel.Minigames.Add(Minigame);
            OnStartMiniGame?.Invoke();
        }

        // PORTED_RVA: 0x45ac5b0
        private void ResetNibblling(bool silent = false)
        {
            _nibbling = false;
            _nibblingTime = UnityEngine.Random.Range(Description.StartNibbling.x, Description.StartNibbling.y);
            _nibblingDuration = UnityEngine.Random.Range(Description.NibblingDuration.x, Description.NibblingDuration.y);
            _battleContext.LocationModel.SetTrigger(Description.NibblingLocationTrigger, false);
            if (!silent)
            {
                CallNibbling(false);
            }
        }

        // PORTED_RVA: 0x45accf4
        private void OnPushRod()
        {
            if (_miniGameStarted || !_started)
            {
                return;
            }

            bool wasNibbling = _nibbling;
            ResetNibblling(true);
            if (wasNibbling)
            {
                DetachFishingButton();
                AttachMinigame();
                InitMinigame();
                return;
            }

            CallMissNibbling();
        }

        // PORTED_RVA: 0x45ac680
        private void AttachFishingButton()
        {
            _battleContext.ManagerModelView.FishingDialogModelView.OnPushRod += OnPushRod;
        }

        // PORTED_RVA: 0x45acd70
        private void DetachFishingButton()
        {
            _battleContext.ManagerModelView.FishingDialogModelView.OnPushRod -= OnPushRod;
        }

        // PORTED_RVA: 0x45abd18
        private IInventoryCell GetCurrentFishingRod()
        {
            return _character.Equip.GetCellByStackTag(Description.RodStackTag) ?? _character.Inventories.GetCellByStackTag(Description.RodStackTag);
        }

        // PORTED_RVA: 0x45ace08
        private void AttachMinigame()
        {
            _miniGameStarted = true;
            Minigame.ScoreEarned += OnScoreEarned;
        }

        // PORTED_RVA: 0x45acf20
        private void DetachMinigame()
        {
            Minigame.Interrupt();
            Minigame.ScoreEarned -= OnScoreEarned;
        }

        // PORTED_RVA: 0x45ad078
        private void OnFreezed(IState state)
        {
            if (state.Activated && Minigame.Inited)
            {
                Minigame.Interrupt();
            }
        }

        // PORTED_RVA: 0x45ad20c
        private void OnScoreEarned(float score)
        {
            _score = score;
            IInventories characterInventories = _character.Inventories;
            IInventories bucketInventory = _target.GetBucketInventory(_battleContext.LocationModel);

            if (_score <= 0f)
            {
                _timeToComplete = Description.LooseStopDelay;
                StartFinishDelay();
                CallGameComplete();
                return;
            }

            IInventoryStack fishClone = FishStack.Clone();
            fishClone.SetAmount(1);
            if (IsInventoryFree(characterInventories, fishClone))
            {
                characterInventories.Add(fishClone);
            }
            else
            {
                bucketInventory.Add(fishClone);
            }

            Arguments.Arguments massArgs = new Arguments.Arguments();
            massArgs.AddDouble("min", FishStack.FishDescription.MassRange.x);
            massArgs.AddDouble("max", FishStack.FishDescription.MassRange.y);
            double mass = _battleContext.References.Amounts[FishStack.FishDescription.MassAmountCalculator].Amount.Generate(_character, massArgs);
            IResource recordResource = _battleContext.Player.Resources[FishStack.FishDescription.RecordResource];
            if (mass > recordResource.GetAmount())
            {
                recordResource.SetAmount(mass);
                Record = true;
            }

            FishMass = mass;

            if (_score > 1f)
            {
                RewardInfo = ChestReward();
                IInventoryStack chestStack = GetInventoryStack(RewardInfo.Stack, (int)GetChestStackAmount());
                if (IsInventoryFree(characterInventories, chestStack))
                {
                    characterInventories.Add(chestStack);
                }
                else
                {
                    bucketInventory.Add(chestStack);
                }
            }

            _timeToComplete = Description.StopDelay;
            StartFinishDelay();
            CallGameComplete();
        }

        // PORTED_RVA: 0x45ae1d8
        private void AwardForFish()
        {
            IEither<Unit, ValueTuple<string, IReward>> either = FindRewardForFish();
            if (either.IsLeft)
            {
                return;
            }

            ValueTuple<string, IReward> right = either.AsRight;
            IResourceCollection resources = _battleContext.Player.Get<IResourceCollection>("resources");
            IResource resource = resources[right.Item1];
            double before = resource.GetAmount();
            Arguments.Arguments args = new Arguments.Arguments(_battleContext.Player.Context.Arguments);
            args.AddString("fishing_facility_id", FishStack.AdditionalData.GetString("fishing_facility_id", string.Empty));
            right.Item2.Award(_battleContext.Player, args);
            FishPoints = resource.GetAmount() - before;
        }

        // PORTED_RVA: 0x45ae5e8
        private IEither<Unit, ValueTuple<string, IReward>> FindRewardForFish()
        {
            FishRewardsCalculationDescription calcDescr = _battleContext.References.FishRewardsCalculationDescription;
            if (!calcDescr.Fish.ContainsKey(FishStack.Id))
            {
                return new Left<Unit, ValueTuple<string, IReward>>(Unit.unit);
            }

            FishRaritiesDescription rarities = calcDescr.Fish[FishStack.Id];
            foreach (FishRareDescription rare in rarities.Rarities)
            {
                if (rare.WeightRange.x <= FishMass && FishMass <= rare.WeightRange.y)
                {
                    return new Right<Unit, ValueTuple<string, IReward>>(new ValueTuple<string, IReward>(rarities.ResourceForNotifyId, rare.Reward));
                }
            }

            return new Left<Unit, ValueTuple<string, IReward>>(Unit.unit);
        }

        // PORTED_RVA: 0x45aded4
        private float GetChestStackAmount()
        {
            return UnityEngine.Random.Range(RewardInfo.Amount.x, RewardInfo.Amount.y);
        }

        // PORTED_RVA: 0x45ae8a4
        private void ChangeRodDurability()
        {
            if (!_miniGameStarted)
            {
                return;
            }

            if (CurrentFishingRodCell.Stack is WeaponInventoryStack rodStack)
            {
                rodStack.ChangeDurability(-FishStack.FishDescription.RodDurabilityDamage);
                if (CurrentFishingRodCell is TagInventoryCell tagCell && tagCell.Tag == "weapon")
                {
                    return;
                }

                if (rodStack.Durability == 0 && rodStack.DurabilityStackDescription.Brokeable)
                {
                    if (!CurrentFishingRodCell.IsEmpty() && CurrentFishingRodCell.Stack.Id == rodStack.Id)
                    {
                        CurrentFishingRodCell.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x45acc1c
        private void StartRewardAward()
        {
            GetReward(Description.StartFishingReward).Award(_battleContext.Player, null);
        }

        // PORTED_RVA: 0x45aebf4
        private void FinishRewardAward()
        {
            if (_score <= 0f)
            {
                if (Minigame is FishingWithChestMinigame chestMinigame && chestMinigame.ChestShow)
                {
                    GetReward(Description.LoseChestReward).Award(_battleContext.Player, _rewardsArguments);
                }
                else
                {
                    GetReward(Description.LoseReward).Award(_battleContext.Player, _rewardsArguments);
                }
            }
            else if (_score <= 1f)
            {
                GetReward(Description.WinReward).Award(_battleContext.Player, _rewardsArguments);
            }
            else
            {
                GetReward(Description.WinChestReward).Award(_battleContext.Player, _rewardsArguments);
            }
        }

        // PORTED_RVA: 0x45adef0
        private IInventoryStack GetInventoryStack(string stackId, int count)
        {
            InventoryStackDescription descr = References.Instance.InventoryStacks[stackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(descr.Type, new object[] { stackId, descr, EmptyRaw.Default });
            stack.ChangeAmount(count);
            return stack;
        }

        // PORTED_RVA: 0x45ada58
        private FishingChestRewardInfo ChestReward()
        {
            List<FishingChestRewardInfo> valid = new List<FishingChestRewardInfo>();
            float totalWeight = 0f;
            foreach (FishingChestRewardInfo info in Description.FishingChestRewardInfo)
            {
                if (info.Requirement.Check(Context.Player, _arguments))
                {
                    totalWeight += info.Weight;
                    valid.Add(info);
                }
            }

            float roll = _random.FromRange(0f, 1f, true);
            float currentWeight = 0f;
            foreach (FishingChestRewardInfo info in valid)
            {
                currentWeight += info.Weight;
                if (roll <= currentWeight / totalWeight)
                {
                    return info;
                }
            }

            return valid[valid.Count - 1];
        }

        // PORTED_RVA: 0x45ae1b8
        private void CallGameComplete()
        {
            OnMinigameComplete?.Invoke(_score);
        }

        // PORTED_RVA: 0x45ae1ac
        private void StartFinishDelay()
        {
            _stopCountdown = true;
        }

        // PORTED_RVA: 0x45ad93c
        private bool IsInventoryFree(IInventories characterInventories, IInventoryStack stack)
        {
            return characterInventories.CanPlaceAll(stack) || characterInventories.FreeCellsCount() > 0;
        }

        // PORTED_RVA: 0x45aee6c
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            Complete();
        }

        // PORTED_RVA: 0x45aeeb4
        protected virtual void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45aeefc
        protected override void Completed()
        {
            base.Completed();
            _cancelled.Changed -= OnCancelled;
            _character.OnHit -= OnCharacterHit;
            _freezeState.Changed -= OnFreezed;
            CurrentFishingRodCell.StackRemoved -= CurrentFishingRodCellOnStackRemoved;
            _character.WeaponCell.StackAdded -= WeaponCellOnStackAdded;
            _battleContext.LocationModel.TriggerChanged -= LocationTriggerChanged;
            ChangeRodDurability();
            FinishRewardAward();
            DetachFishingButton();
            DetachMinigame();
            _character.States.Deactivate("fishing");
        }

        // PORTED_RVA: 0x45aeb18
        private IReward GetReward(string id)
        {
            return _battleContext.References.Rewards[id].Reward;
        }

        // PORTED_RVA: 0x45acf04
        private void CallMissNibbling()
        {
            MissNibbling?.Invoke();
        }

        // PORTED_RVA: 0x45aca84
        private void CallNibbling(bool nibbling)
        {
            Nibbling?.Invoke(nibbling);
        }
    }
}
