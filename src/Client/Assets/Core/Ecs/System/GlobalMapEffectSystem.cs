// PORTED_CLASS: Assets.Core.Ecs.System.GlobalMapEffectSystem
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;

namespace Assets.Core.Ecs.System
{
    public class GlobalMapEffectSystem : System<IEffectsOwner>
    {
        private readonly List<IEffect> _stoppedEffects = new List<IEffect>();

        // PORTED_RVA: 0x5b64520
        public GlobalMapEffectSystem()
            : base("effect")
        {
        }

        // PORTED_RVA: 0x5b645e0
        protected override void Update(IEffectsOwner item, double deltaTime)
        {
            for (int i = 0; i < item.Effects.EffectsData.Count; i++)
            {
                IEffect effect = item.Effects.EffectsData[i];
                if (effect.Description.GlobalMapExecute)
                {
                    ProcessEffect(effect, deltaTime);
                }
            }
            RemoveStoppedEffects(item);
        }

        // PORTED_RVA: 0x5b64868
        private void ProcessEffect(IEffect effect, double deltaTime)
        {
            if (effect.Description.GlobalMapImmediateComplete)
            {
                effect.ImmediateComplete();
            }
            else
            {
                effect.Update(deltaTime);
            }
            if (effect.IsOver)
            {
                _stoppedEffects.Add(effect);
            }
        }

        // PORTED_RVA: 0x5b64b48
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
