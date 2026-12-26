// PORTED_CLASS: Assets.Core.Models.Effect.PlayerResourceTimeEffect
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Effect
{
    public sealed class PlayerResourceTimeEffect : DynamicResourceEffect
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x5df006c
        public PlayerResourceTimeEffect(IEntity entity, ResourceTimeEffectDescription description)
            : base(entity, description)
        {
            _resource = GetResource(entity, description);
        }

        // PORTED_RVA: 0x5df01dc
        public PlayerResourceTimeEffect(IEntity entity, ResourceTimeEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _resource = GetResource(entity, description);
        }

        // PORTED_RVA: 0x5df00a8
        private static IResource GetResource(IEntity entity, ResourceTimeEffectDescription description)
        {
            return entity.Context.Player.Resources[description.ResourceId];
        }

        // PORTED_RVA: 0x5df0218
        protected override bool GetOverState()
        {
            return _resource.GetAmount() < _entity.Context.TsNow.Now;
        }
    }
}
