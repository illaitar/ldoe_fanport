// PORTED_CLASS: Assets.Core.Ecs.System.EffectSystem
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;

namespace Assets.Core.Ecs.System
{
    public class EffectSystem : RateSystem<IEffectsOwner>
    {
        private readonly List<IEffect> _stoppedEffects = new List<IEffect>();

        // PORTED_RVA: 0x5b63ca4
        public EffectSystem()
            : base("effect", 4f)
        {
        }

        // PORTED_RVA: 0x5b63d68
        protected override void Update(IEffectsOwner item, double deltaTime)
        {
            for (int i = 0; i < item.Effects.EffectsData.Count; i++)
            {
                IEffect effect = item.Effects.EffectsData[i];
                effect.Update(deltaTime);
                if (effect.IsOver)
                {
                    _stoppedEffects.Add(effect);
                }
            }
            RemoveStoppedEffects(item);
        }

        // PORTED_RVA: 0x5b64198
        protected override void OnItemRemoved(IEffectsOwner item)
        {
            for (int i = 0; i < item.Effects.EffectsData.Count; i++)
            {
                IEffect effect = item.Effects.EffectsData[i];
                if (!effect.IsSerializable)
                {
                    _stoppedEffects.Add(effect);
                }
            }
            RemoveStoppedEffects(item);
        }

        // PORTED_RVA: 0x5b64040
        private void RemoveStoppedEffects(IEffectsOwner item)
        {
            for (int i = 0; i < _stoppedEffects.Count; i++)
            {
                item.Effects.Remove(_stoppedEffects[i]);
            }
            _stoppedEffects.Clear();
        }
    }
}
