// PORTED_CLASS: Assets.Core.Models.Effect.SimpleTimeEffect
using System.Collections.Generic;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Effect
{
    public class SimpleTimeEffect : TimeEffect<TimeEffectDescription>
    {
        // PORTED_RVA: 0x5df1578
        public SimpleTimeEffect(IEntity entity, TimeEffectDescription description)
            : base(entity, description)
        {
        }

        // PORTED_RVA: 0x5df15d8
        public SimpleTimeEffect(IEntity entity, TimeEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
        }

        // PORTED_RVA: 0x5df1648
        public override void Init()
        {
        }

        // PORTED_RVA: 0x5df164c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x5df1650
        protected override void OnStop()
        {
        }
    }
}
