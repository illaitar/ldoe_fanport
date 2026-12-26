// PORTED_CLASS: Assets.Core.Models.Effects.Effects
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Effects
{
    public sealed class Effects : IEffects, IModel, ISerializableObject, IEnumerable<IEffect>, IEnumerable
    {
        private readonly List<IEffect> _effects = new List<IEffect>();
        private readonly IEntity _entity;
        private readonly Descriptions<IEffectDescription> _effectDescriptions;

        // PORTED_RVA: 0x5ddfe2c
        public event EffectsHandler Changed;

        // PORTED_RVA: 0x5ddff64
        public event Action<IEffect> OnAdded;

        // PORTED_RVA: 0x5de00c4
        public event Action<IEffect> OnRemoved;

        // PORTED_RVA: 0x5de0224
        public event Action<IEffect> OnEffectReset;

        // PORTED_RVA: 0x5de0384
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5de038c
        public List<IEffect> EffectsData => _effects;

        // PORTED_RVA: 0x5de0394
        public Effects(IEntity entity, Descriptions<IEffectDescription> descriptions, IDictionary<string, object> initNode)
        {
            _effectDescriptions = descriptions;
            _entity = entity;
            foreach (IDictionary<string, object> effectNode in initNode.GetNodeList("effects"))
            {
                string id = effectNode.GetString("id", string.Empty);
                if (descriptions.TryGetValue(id, out IEffectDescription description))
                {
                    IDictionary<string, object> dataNode = effectNode.GetNode("effect");
                    IEffect effect = FactoryManager.Factory.Deserialize(description.Type, entity, description, dataNode);
                    _effects.Add(effect);
                }
            }
        }

        // PORTED_RVA: 0x5de0a34
        public void Init()
        {
            foreach (IEffect effect in _effects)
            {
                effect.Init();
                effect.Reseted += OnEffectReseted;
            }
        }

        // PORTED_RVA: 0x5de0c98
        private IEffect Add(IEffect effect)
        {
            if (!effect.CheckApplyToEntity())
            {
                return effect;
            }
            effect.Init();
            effect.Start();
            _effects.Add(effect);
            effect.Reseted += OnEffectReseted;
            EffectAdded(effect);
            CallChanged();
            return effect;
        }

        // PORTED_RVA: 0x5de0f94
        public IEffect Add(string effectId, IReadOnlyArguments arguments = null)
        {
            foreach (IEffect existing in _effects.Where(effect => effect.Description.Id == effectId))
            {
                return existing;
            }
            IEffectDescription description = _effectDescriptions[effectId];
            IEffect effectModel = FactoryManager.Factory.Create(description.Type, _entity, description, arguments);
            Add(effectModel);
            return effectModel;
        }

        // PORTED_RVA: 0x5de15cc
        public void Remove(string effectId)
        {
            foreach (IEffect existing in _effects.Where(effect => effect.Description.Id == effectId))
            {
                Remove(existing);
                break;
            }
        }

        // PORTED_RVA: 0x5de1940
        public void Remove(IEffect effect)
        {
            _effects.Remove(effect);
            effect.Reseted -= OnEffectReseted;
            effect.Stop();
            EffectRemoved(effect);
            CallChanged();
        }

        // PORTED_RVA: 0x5de1b1c
        private void OnEffectReseted(IEffect effect)
        {
            OnEffectReset?.Invoke(effect);
        }

        // PORTED_RVA: 0x5de1b38
        public void ClearAllEffects()
        {
            List<IEffect> toRemove = new List<IEffect>(_effects.Where(effect => !effect.Description.SurviveDeath));
            foreach (IEffect effect in toRemove)
            {
                Remove(effect);
            }
        }

        // PORTED_RVA: 0x5de1d88
        public IEnumerator<IEffect> GetEnumerator()
        {
            return _effects.GetEnumerator();
        }

        // PORTED_RVA: 0x5de1e18
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5de0f58
        private void EffectAdded(IEffect effect)
        {
            OnAdded?.Invoke(effect);
        }

        // PORTED_RVA: 0x5de1b00
        private void EffectRemoved(IEffect effect)
        {
            OnRemoved?.Invoke(effect);
        }

        // PORTED_RVA: 0x5de0f74
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5de1e1c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("effects");
            writer.WriteArrayStart();
            bool needNext = false;
            foreach (IEffect effect in _effects)
            {
                if (effect.IsSerializable)
                {
                    if (needNext)
                    {
                        writer.NextValue();
                    }
                    writer.WriteDictionaryStart();
                    writer.WriteKeyValue("id", effect.Description.Id);
                    writer.NextValue();
                    writer.WriteKeyValue("effect", effect);
                    writer.WriteDictionaryEnd();
                    needNext = true;
                }
            }
            writer.WriteArrayEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
