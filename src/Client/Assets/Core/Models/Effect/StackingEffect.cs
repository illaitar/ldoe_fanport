// PORTED_CLASS: Assets.Core.Models.Effect.StackingEffect
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Client.Models.Effect.Stat;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class StackingEffect : Effect<StackingEffectDescription>
    {
        private int _currentStackIndex;
        private double _tickElapsedTime;
        private ProlongedStunModel _stunModel;

        // PORTED_RVA: 0x5df1af4
        public StackingEffect(IEntity entity, StackingEffectDescription description)
            : base(entity, description)
        {
            _currentStackIndex = -1;
        }

        // PORTED_RVA: 0x5df1b5c
        public StackingEffect(IEntity entity, StackingEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description)
        {
            _currentStackIndex = -1;
            _currentStackIndex = initNode.GetInt("stack_index", -1);
            _tickElapsedTime = initNode.GetDouble("tick_elapsed_time", 0.0);
            if (_currentStackIndex >= 0 && _currentStackIndex < _description.Stacks.Count)
            {
                StackLevelDescription level = _description.Stacks[_currentStackIndex];
                if (level.Stun != null && initNode.ContainsKey("stun"))
                {
                    _stunModel = new ProlongedStunModel((CharacterModel)_entity, level.Stun, initNode.GetNode("stun"));
                }
                ApplyModifiers(_currentStackIndex);
            }
        }

        // PORTED_RVA: 0x5df222c
        public override void Init()
        {
        }

        // PORTED_RVA: 0x5df2230
        public IEnumerable<StackModifierEntry> GetCurrentStatModifiers()
        {
            if (_currentStackIndex >= 0 && _currentStackIndex < _description.Stacks.Count)
            {
                return _description.Stacks[_currentStackIndex].StatModifiers;
            }
            return Array.Empty<StackModifierEntry>();
        }

        // PORTED_RVA: 0x5df23e8
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x5df23ec
        protected override void OnStop()
        {
            if (_currentStackIndex >= 0 && _currentStackIndex < _description.Stacks.Count)
            {
                RemoveModifiers(_currentStackIndex);
                _description.Stacks[_currentStackIndex].StopReward?.Award(_entity, _arguments);
            }
            _stunModel?.Stop();
            _stunModel = null;
            _currentStackIndex = -1;
        }

        // PORTED_RVA: 0x5df297c
        protected override void OnReset()
        {
        }

        // PORTED_RVA: 0x5df2980
        protected override bool GetOverState()
        {
            return false;
        }

        // PORTED_RVA: 0x5df2988
        public override void Update(double dt)
        {
            if (_currentStackIndex < 0 || _currentStackIndex >= _description.Stacks.Count)
            {
                return;
            }

            StackLevelDescription level = _description.Stacks[_currentStackIndex];
            if (level.TickReward != null)
            {
                _tickElapsedTime += dt;
                while (_tickElapsedTime >= level.TickPeriod)
                {
                    _tickElapsedTime -= level.TickPeriod;
                    level.TickReward.Award(_entity, _arguments);
                }
            }

            _stunModel?.Update(dt);
        }

        // PORTED_RVA: 0x5df2bd0
        public void SetStackIndex(int newStackIndex)
        {
            if (_currentStackIndex == newStackIndex)
            {
                return;
            }

            int clamped = Math.Clamp(newStackIndex, 0, _description.Stacks.Count - 1);
            if (_currentStackIndex >= 0 && _currentStackIndex < _description.Stacks.Count)
            {
                RemoveModifiers(_currentStackIndex);
                _description.Stacks[_currentStackIndex].StopReward?.Award(_entity, _arguments);
                _stunModel?.Stop();
                _stunModel = null;
            }

            _currentStackIndex = clamped;
            _tickElapsedTime = 0.0;

            StackLevelDescription level = _description.Stacks[_currentStackIndex];
            level.StartReward?.Award(_entity, _arguments);
            ApplyModifiers(_currentStackIndex);
            if (level.Stun != null)
            {
                _stunModel = new ProlongedStunModel((CharacterModel)_entity, level.Stun);
            }
        }

        // PORTED_RVA: 0x5df1ea4
        private void ApplyModifiers(int stackIndex)
        {
            IResourceCollection stats = _entity.Get<IResourceCollection>("stats");
            foreach (StackModifierEntry entry in _description.Stacks[stackIndex].StatModifiers)
            {
                if (stats.TryGetValue(entry.ResourceId, out IResource resource) && resource is DynamicResource dynamicResource)
                {
                    dynamicResource.AddModifier(entry.Modifier);
                }
            }
        }

        // PORTED_RVA: 0x5df25f4
        private void RemoveModifiers(int stackIndex)
        {
            IResourceCollection stats = _entity.Get<IResourceCollection>("stats");
            foreach (StackModifierEntry entry in _description.Stacks[stackIndex].StatModifiers)
            {
                if (stats.TryGetValue(entry.ResourceId, out IResource resource) && resource is DynamicResource dynamicResource)
                {
                    dynamicResource.RemoveModifier(entry.Modifier);
                }
            }
        }

        // PORTED_RVA: 0x5df3088
        public override string ToString()
        {
            return string.Format("{0}: stack({1}) tickElapsed({2})", _description.Id, _currentStackIndex, _tickElapsedTime);
        }

        // PORTED_RVA: 0x5df3138
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("stack_index", _currentStackIndex);
            writer.NextValue();
            writer.WriteKeyValue("tick_elapsed_time", _tickElapsedTime);
            if (_stunModel != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("stun", _stunModel);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
