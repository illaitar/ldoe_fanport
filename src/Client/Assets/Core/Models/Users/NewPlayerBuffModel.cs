// PORTED_CLASS: Assets.Core.Models.Users.NewPlayerBuffModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public sealed class NewPlayerBuffModel : IModel, ISerializableObject, IDisposable
    {
        private readonly Player _player;
        private readonly NewPlayerBuffDescription _description;
        private readonly StackingEffectDescription _effectDescription;
        private readonly IExperienceResource _experience;
        private CharacterModel _character;
        private bool _characterWasDead;

        // PORTED_RVA: 0x5f905d0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f905d8
        // PORTED_RVA: 0x5f905e0
        public int Level { get; private set; }

        // PORTED_RVA: 0x5f905e8
        // PORTED_RVA: 0x5f905f0
        public int LevelAtLastDeath { get; private set; }

        // PORTED_RVA: 0x5f905f8
        // PORTED_RVA: 0x5f90600
        public double ExperienceSinceLevelChange { get; private set; }

        // PORTED_RVA: 0x5f90608
        public double ExperienceToDecreaseLevel => _description.ExperienceToDecreaseLevel;

        // PORTED_RVA: 0x5f90620
        public int MaxLevel => _effectDescription.Stacks.Count;

        // PORTED_RVA: 0x5f906c8
        public bool HasValue => Level > 0 || LevelAtLastDeath > 0;

        // PORTED_RVA: 0x5f906ec
        public NewPlayerBuffModel(Player player, NewPlayerBuffDescription description, IDictionary<string, object> initNode)
        {
            _player = player;
            _description = description;
            _experience = _player.Resources.Get<IExperienceResource>("experience");
            _effectDescription = (StackingEffectDescription)_player.References.Effects[_description.EffectId];
            Level = initNode.GetInt("level", 0);
            LevelAtLastDeath = initNode.GetInt("level_at_last_death", Level);
            ExperienceSinceLevelChange = initNode.GetDouble("experience_since_level_change", 0d);
        }

        // PORTED_RVA: 0x5f909c8
        public void Init()
        {
            _experience.OnExperienceAmountChanged += OnExperienceAmountChanged;
            AttachCharacter(_player.Character);
        }

        // PORTED_RVA: 0x5f90ad0
        public void AttachCharacter(CharacterModel character)
        {
            if (_character == character)
            {
                return;
            }
            DetachCharacter();
            _character = character;
            _characterWasDead = _character.IsDead;
            _character.Died += OnCharacterDied;
            _character.Stats.Get<IResource>("health").AmountChanged += OnHealthAmountChanged;
            ApplyEffect();
        }

        // PORTED_RVA: 0x5f90d1c
        private void DetachCharacter()
        {
            if (_character == null)
            {
                return;
            }
            _character.Died -= OnCharacterDied;
            _character.Stats.Get<IResource>("health").AmountChanged -= OnHealthAmountChanged;
            RemoveEffect();
            _character = null;
        }

        // PORTED_RVA: 0x5f911b0
        private void OnCharacterDied(CharacterModel character)
        {
            if (_character != character || _characterWasDead)
            {
                return;
            }
            _characterWasDead = true;
            LevelAtLastDeath = Level;
            int currentLevel = Math.Max(_experience.CurrentLevelIndex, _experience.RecountedLevelIndex);
            if (currentLevel + 1 < _description.MaxPlayerLevel && _description.IncreaseLevelRequirement.Check(_player, _player.Context.Arguments))
            {
                SetLevel(Level + 1);
            }
            RemoveEffect();
        }

        // PORTED_RVA: 0x5f91404
        private void SetLevel(int level)
        {
            int clamped = Math.Clamp(level, 0, MaxLevel);
            if (clamped == Level)
            {
                return;
            }
            Level = clamped;
            ExperienceSinceLevelChange = 0d;
            ApplyEffect();
            _player.Context.AnalyticsManager.NewbieArmorBuffLevelChanged(Level, true);
        }

        // PORTED_RVA: 0x5f91534
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (_character == null)
            {
                return;
            }
            IResource health = _character.Stats.Get<IResource>("health");
            if (newValue <= 0d || resource != health || !_characterWasDead)
            {
                return;
            }
            _characterWasDead = false;
            ApplyEffect();
        }

        // PORTED_RVA: 0x5f91648
        private void OnExperienceAmountChanged(double oldValue, double newValue, double overdraft)
        {
            if (Level == 0)
            {
                return;
            }
            double gained = newValue - oldValue + Math.Max(0d, overdraft);
            if (gained <= 0d)
            {
                return;
            }
            int prevLevel = Level;
            ExperienceSinceLevelChange += gained;
            ConsumeExperience();
            if (Level != prevLevel)
            {
                ApplyEffect();
            }
        }

        // PORTED_RVA: 0x5f91718
        private void ConsumeExperience()
        {
            while (Level >= 1 && ExperienceSinceLevelChange >= _description.ExperienceToDecreaseLevel)
            {
                Level--;
                ExperienceSinceLevelChange = _description.CarryOverExperience
                    ? ExperienceSinceLevelChange - _description.ExperienceToDecreaseLevel
                    : 0d;
                _player.Context.AnalyticsManager.NewbieArmorBuffLevelChanged(Level, false);
            }
            if (Level == 0)
            {
                ExperienceSinceLevelChange = 0d;
            }
        }

        // PORTED_RVA: 0x5f90f40
        private void ApplyEffect()
        {
            if (_character == null)
            {
                return;
            }
            if (Level == 0 || _character.IsDead)
            {
                RemoveEffect();
                return;
            }
            IEffect effect = _character.Effects.FirstOrDefault(item => item.Description.Id == _description.EffectId);
            if (effect != null && effect.IsOver)
            {
                _character.Effects.Remove(effect);
                effect = null;
            }
            if (effect == null)
            {
                effect = _character.Effects.Add(_description.EffectId);
            }
            if (effect is StackingEffect stackingEffect && _character.Effects.EffectsData.Contains(stackingEffect))
            {
                stackingEffect.SetStackIndex(Level - 1);
            }
        }

        // PORTED_RVA: 0x5f91178
        private void RemoveEffect()
        {
            if (_character == null)
            {
                return;
            }
            foreach (IEffect effect in _character.Effects.EffectsData.Where(e => e.Description.Id == _description.EffectId).ToList())
            {
                _character.Effects.Remove(effect);
            }
        }

        // PORTED_RVA: 0x5f917b0
        public void Dispose()
        {
            _experience.OnExperienceAmountChanged -= OnExperienceAmountChanged;
            DetachCharacter();
        }

        // PORTED_RVA: 0x5f918ac
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("level", Level);
            writer.NextValue();
            writer.WriteKeyValue("level_at_last_death", LevelAtLastDeath);
            writer.NextValue();
            writer.WriteKeyValue("experience_since_level_change", ExperienceSinceLevelChange);
            writer.WriteDictionaryEnd();
        }
    }
}
