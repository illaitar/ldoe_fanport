// PORTED_CLASS: Assets.Core.Models.Effect.EffectCreateExtension
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Effect
{
    public static class EffectCreateExtension
    {
        // PORTED_RVA: 0x5de1430
        public static IEffect Create(this FactoryBuilder builder, string type, IEntity entity, IEffectDescription description, IReadOnlyArguments arguments)
        {
            IEffect effect = builder.Build<IEffect>(type, entity, description);
            if (arguments != null)
            {
                effect.SetExternalArguments(arguments);
            }
            return effect;
        }

        // PORTED_RVA: 0x5de08ec
        public static IEffect Deserialize(this FactoryBuilder builder, string type, IEntity entity, IEffectDescription description, IDictionary<string, object> initNode)
        {
            return builder.Build<IEffect>(type, entity, description, initNode);
        }
    }
}
