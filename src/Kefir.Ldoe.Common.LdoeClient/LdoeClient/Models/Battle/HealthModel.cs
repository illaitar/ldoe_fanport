// PORTED_CLASS: LdoeClient.Models.Battle.HealthModel
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle
{
    public class HealthModel : FieldsModel, IHealthModel
    {
        private readonly IResourceField _health;
        private readonly IEntity _entity;
        protected int _currentMax;
        private float _currentPercent;
        private float _targetPercent;
        protected ICharacterDescription _characterDescription;
        protected float _hotPercent;

        // PORTED_RVA: 0x8a107ec
        // PORTED_RVA: 0x8a1089c
        public event FieldChangedHandler<long> HealthChanged;

        // PORTED_RVA: 0x8a1094c
        // PORTED_RVA: 0x8a109fc
        public event Action<string> Died;

        // PORTED_RVA: 0x8a10aac
        // PORTED_RVA: 0x8a10b48
        public event Action CriticalHealthChanged;

        // PORTED_RVA: 0x8a10be4
        // PORTED_RVA: 0x8a10c80
        public event Action DamageReceived;

        // PORTED_RVA: 0x8a10e60
        protected virtual ICharacterDescription CharacterDescription => _characterDescription;

        // PORTED_RVA: 0x8a10e68
        public virtual int MaxHealth => CharacterDescription.GetMaxHealth(_entity);

        // PORTED_RVA: 0x8a10e0c
        public bool IsLive => Health > 0L;

        // PORTED_RVA: 0x8a10e24
        public bool IsMaxHealth => (int)Health == MaxHealth;

        // PORTED_RVA: 0x8a10d1c
        public long Health => _health.Value;

        // PORTED_RVA: 0x8a10f28
        protected virtual int BaseMax => CharacterDescription.Health;

        // PORTED_RVA: 0x8a10fe0
        public int CurrentMax => _currentMax;

        // PORTED_RVA: 0x8a10fe8
        public float CurrentPercent => _currentPercent;

        // PORTED_RVA: 0x8a10ff0
        public float TargetPercent => _targetPercent;

        // PORTED_RVA: 0x8a1034c
        public HealthModel(IEntity entity, ICharacterDescription characterDescription, IResourceField health)
        {
            _entity = entity;
            _health = health;
            _characterDescription = characterDescription;
        }

        // PORTED_RVA: 0x8a053b0
        protected void SetCurrentProgress()
        {
            _currentPercent = (float)Health / (float)BaseMax;
            _targetPercent = ClampTargetPercent(_currentPercent + _hotPercent);
        }

        // PORTED_RVA: 0x8a10dc0
        private float ClampTargetPercent(float targetPercent)
        {
            float maxPercent = Math.Min((float)_currentMax / (float)BaseMax, 1f);
            return Math.Min(targetPercent, maxPercent);
        }

        // PORTED_RVA: 0x8a0548c
        protected virtual void OnHealthChanged(string entityId, long oldAmount, long newAmount)
        {
            if (oldAmount != newAmount)
            {
                SetCurrentProgress();
                HealthChanged?.Invoke(entityId, oldAmount, newAmount);
            }

            if (IsLive)
            {
                if (newAmount < oldAmount)
                {
                    if (!IsMaxHealth)
                    {
                        DamageReceived?.Invoke();
                    }

                    if ((float)newAmount / (float)MaxHealth <= 0.2f)
                    {
                        CriticalHealthChanged?.Invoke();
                    }
                }
            }
            else if (oldAmount > 0L && newAmount <= 0L)
            {
                Died?.Invoke(entityId);
            }
        }

        // PORTED_RVA: 0x8a105a4
        public virtual void AddListeners()
        {
            _currentMax = MaxHealth;
            SetCurrentProgress();
            _health.AddListener();
            _health.ValueChanged += OnHealthChanged;
        }

        // PORTED_RVA: 0x8a10710
        public virtual void RemoveListeners()
        {
            _health.ValueChanged -= OnHealthChanged;
        }
    }
}
