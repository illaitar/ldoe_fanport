// PORTED_CLASS: Assets.Core.Models.Minigames.FishingMinigameBase`1
using System;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Minigames
{
    public abstract class FishingMinigameBase<T> : MinigameBase<T>, IFishingMinigame, IFishingProgress where T : FishingMinigameDescription
    {
        protected Arguments.Arguments Arguments;
        protected Player Player;
        protected int WinScore = 1;
        private BattleContext _battleContext;
        private int _pushingRod;
        private float _fishTargetPosition;
        private float _currentFishVelocity;
        private int _openedChest;
        private float _fishRegenerationPerSecond;
        private float _rodDamagePerSecond;
        private float _fishStackSpeed;
        private float _directionModifier;
        private float _fishSpeedDamping;
        private float _fishMoveBias;
        private float _floaterAccelerate;
        private float _floaterGravityAcceleration;
        private float _floaterMass;
        private float _floaterDamping;
        private float _floaterBouncy;
        private bool _escape;
        private float _escapeProbability;
        private float _escapeProbabilityIncrement;
        private float _maxEscapeProbability;
        private float _escapeDuration;
        private float _escapeFishSpeed;
        private float _lerpFishVelocity;
        private FishingRodDescription _rodDescription;
        private int _currentFloaterPosition;
        private FishInventoryStack _fishStack;
        private FishingDialogModelView _fishingDialogModelView;

        // PORTED_RVA: 0x6b8cdcc
        public event Action<float> OnUpdate;

        public float CurrentFloaterPosition { get; private set; }
        public float CurrentFishPosition { get; private set; }
        public float CurrentFloaterVelocity { get; private set; }
        public float BounceVelocity { get; private set; }
        public float FloaterSize { get; private set; }
        public double TotalTime { get; private set; }
        public float CurrentFishHealth { get; private set; }
        public bool FishDamaged { get; private set; }
        public bool PerfectGame { get; private set; }
        public int FishHealthMax { get; private set; }

        // PORTED_RVA: 0x6b8cfcc
        public int FishGrade => _fishStack.FishDescription.Grade;

        // PORTED_RVA: 0x6b8cff0
        protected FishingMinigameBase(BattleContext context, T description)
            : base(context, description)
        {
        }

        // PORTED_RVA: 0x6b8d008
        public override void Init(BattleContext battleContext, Arguments.Arguments minigameArguments)
        {
            _battleContext = battleContext;
            Arguments = new Arguments.Arguments();
            Arguments.AddDouble("delta", 0.0);
            Arguments.AddDouble("total", TotalTime);
            Arguments.AddDouble("health", FishHealthMax);
            Inited = true;
            Player = _battleContext.Player;
            _fishStack = (FishInventoryStack)minigameArguments.GetObject("fish_stack");
            WeaponInventoryStack rodStack = (WeaponInventoryStack)minigameArguments.GetObject("rod_stack");
            _rodDescription = _battleContext.References.FishingRods[rodStack.Id];
            Arguments.AddDouble("grade", _fishStack.FishDescription.Grade);
            FishHealthMax = (int)_fishStack.FishDescription.MaxHealth;
            CurrentFishHealth = (float)Description.StartFishHealthPart.Generate(Player, Arguments) * FishHealthMax;
            _fishRegenerationPerSecond = (int)_fishStack.FishDescription.Regeneration;
            _rodDamagePerSecond = (float)_rodDescription.FloaterDamage.Generate(Player, Arguments);
            _fishStackSpeed = _fishStack.FishDescription.Speed;
            _fishingDialogModelView = _battleContext.ManagerModelView.FishingDialogModelView;
            _directionModifier = (float)Description.FishDirectionSpeedModifier.Generate(Player, Arguments);
            _fishSpeedDamping = (float)Description.FishSpeedDamping.Generate(Player, Arguments);
            _fishMoveBias = (float)Description.FishMoveBias.Generate(Player, Arguments);
            _floaterAccelerate = (float)_rodDescription.FloaterAcceleration.Generate(Player, Arguments);
            _floaterGravityAcceleration = (float)_rodDescription.FloaterGravityAcceleration.Generate(Player, Arguments);
            _floaterMass = (float)_rodDescription.FloaterMass.Generate(Player, Arguments);
            _floaterDamping = (float)_rodDescription.FloaterDamping.Generate(Player, Arguments);
            _floaterBouncy = (float)_rodDescription.FloaterBouncy.Generate(Player, Arguments);
            _escapeProbabilityIncrement = (float)Description.EscapeProbabilityPerSecond.Generate(Player, Arguments);
            _maxEscapeProbability = (float)Description.EscapeMaxProbability.Generate(Player, Arguments);
            _escapeFishSpeed = (float)Description.EscapeFishSpeed.Generate(Player, Arguments);
            PerfectGame = true;
            _pushingRod = _fishingDialogModelView.Pushed ? 1 : 0;
            AttachRod();
        }

        // PORTED_RVA: 0x6b8da90
        private void AttachRod()
        {
            _fishingDialogModelView.OnPushRod += OnPushRod;
            _fishingDialogModelView.OnReleaseRod += OnReleaseRod;
        }

        // PORTED_RVA: 0x6b8db54
        private void DetachRod()
        {
            _fishingDialogModelView.OnPushRod -= OnPushRod;
            _fishingDialogModelView.OnReleaseRod -= OnReleaseRod;
        }

        // PORTED_RVA: 0x6b8dc18
        private void OnReleaseRod()
        {
            _pushingRod = 0;
        }

        // PORTED_RVA: 0x6b8dc20
        private void OnPushRod()
        {
            _pushingRod = 1;
        }

        // PORTED_RVA: 0x6b8dc2c
        public override void Update(float delta)
        {
            TotalTime += delta;
            UpdateAmounts(delta);
            UpdateFloater(delta);
            UpdateFloaterBounce(delta);
            UpdateFishPosition(delta);
            UpdateFishHealth(delta);
            CheckWinConditions(delta);
            CallUpdate(delta);
        }

        // PORTED_RVA: 0x6b8dd2c
        private void CheckWinConditions(float delta)
        {
            if (CurrentFishHealth <= 0.001f)
            {
                Complete(WinScore);
            }
            else if (CurrentFishHealth >= FishHealthMax)
            {
                Complete(0f);
            }
        }

        // PORTED_RVA: 0x6b8dd70
        private void UpdateFishHealth(float delta)
        {
            if (!IsInFloater(CurrentFishPosition))
            {
                FishDamaged = false;
                PerfectGame = false;
                CurrentFishHealth += _fishRegenerationPerSecond * delta;
            }
            else
            {
                FishDamaged = true;
                CurrentFishHealth = Mathf.Clamp(CurrentFishHealth - _rodDamagePerSecond * delta, 0f, FishHealthMax);
            }
            Arguments.Set("health", CurrentFishHealth);
        }

        // PORTED_RVA: 0x6b8de74
        protected bool IsInFloater(float position)
        {
            return position >= CurrentFloaterPosition && position <= CurrentFloaterPosition + FloaterSize;
        }

        // PORTED_RVA: 0x6b8de90
        private void UpdateFishPosition(float delta)
        {
            _currentFishVelocity = _fishSpeedDamping * (_fishTargetPosition - CurrentFishPosition) * delta;
            if (!_escape)
            {
                GenerateRegularTargetPosition(delta);
                _escapeProbability = Mathf.Min(_maxEscapeProbability, _escapeProbability + _escapeProbabilityIncrement * delta);
                if (UnityEngine.Random.Range(0f, 1f) < _escapeProbability)
                {
                    _escapeProbability = 0f;
                    _escape = true;
                    _escapeDuration = (float)Description.EscapeDuration.Generate(Player, Arguments);
                }
            }
            else
            {
                GenerateEscapeTargetPosition(delta);
                _escapeProbability = 0f;
                _escapeDuration -= delta;
                if (_escapeDuration <= 0f)
                {
                    _escape = false;
                }
            }

            if (_currentFishVelocity > 0f)
            {
                _currentFishVelocity *= _directionModifier;
            }
            else if (_currentFishVelocity < 0f)
            {
                _currentFishVelocity /= _directionModifier;
            }

            _lerpFishVelocity = Mathf.Lerp(_lerpFishVelocity, _currentFishVelocity, delta * 10f);
            CurrentFishPosition = Mathf.Clamp01(CurrentFishPosition + _lerpFishVelocity);
        }

        // PORTED_RVA: 0x6b8e074
        private void GenerateEscapeTargetPosition(float delta)
        {
            float floaterTop = CurrentFloaterPosition + FloaterSize;
            float spaceAbove = 1f - floaterTop;
            float target = (spaceAbove <= CurrentFloaterPosition || Math.Abs(CurrentFloaterPosition - spaceAbove) < 0.1f)
                ? CurrentFloaterPosition * 0.5f
                : floaterTop + spaceAbove * 0.5f;
            _fishTargetPosition = Mathf.Clamp01(target);
            _currentFishVelocity = _escapeFishSpeed * (_fishTargetPosition - CurrentFishPosition) * delta;
        }

        // PORTED_RVA: 0x6b8e0f0
        private void GenerateRegularTargetPosition(float delta)
        {
            if (Math.Abs(CurrentFishPosition - _fishTargetPosition) < _fishMoveBias || CurrentFishPosition <= 0f)
            {
                float median = (float)Description.FishBehaviourMedian.Generate(Player, Arguments);
                float noise = (float)Description.FishBehaviourNoise.Generate(Player, Arguments);
                _fishTargetPosition = Mathf.Clamp01(median + noise);
                _currentFishVelocity = (_fishTargetPosition - CurrentFishPosition >= 0f ? _fishStackSpeed : -_fishStackSpeed) * delta;
            }
        }

        // PORTED_RVA: 0x6b8e2c8
        private void CallUpdate(float delta)
        {
            OnUpdate?.Invoke(delta);
        }

        // PORTED_RVA: 0x6b8e2e4
        private void UpdateAmounts(float delta)
        {
            Arguments.Set("delta", delta);
            Arguments.Set("total", TotalTime);
            FloaterSize = (float)_rodDescription.FloaterSize.Generate(Player, Arguments);
        }

        // PORTED_RVA: 0x6b8e484
        private void UpdateFloater(float delta)
        {
            CurrentFloaterVelocity += ((_floaterAccelerate * _pushingRod - _floaterGravityAcceleration) - Mathf.Pow(CurrentFloaterVelocity, 3f) * _floaterDamping) * delta / _floaterMass;
            BounceVelocity = CurrentFloaterVelocity;
            CurrentFloaterPosition += CurrentFloaterVelocity * delta;
            if (CurrentFloaterPosition < 0f)
            {
                CurrentFloaterPosition = 0f;
            }
            float maxPosition = 1f - FloaterSize;
            if (CurrentFloaterPosition > maxPosition)
            {
                CurrentFloaterPosition = maxPosition;
            }
        }

        // PORTED_RVA: 0x6b8e520
        private void UpdateFloaterBounce(float delta)
        {
            if (CurrentFloaterPosition <= 0f || CurrentFloaterPosition >= 1f - FloaterSize - 0.001f)
            {
                float bounce = Mathf.Pow(Mathf.Abs(BounceVelocity), 1.5f);
                if (BounceVelocity >= 0f)
                {
                    bounce = -bounce;
                }
                CurrentFloaterVelocity = _floaterBouncy * bounce;
            }
        }

        // PORTED_RVA: 0x6b8e58c
        public override void Dispose()
        {
            if (Inited)
            {
                Inited = false;
                DetachRod();
            }
        }
    }
}
