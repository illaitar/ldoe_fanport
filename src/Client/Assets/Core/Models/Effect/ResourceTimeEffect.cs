// PORTED_CLASS: Assets.Core.Models.Effect.ResourceTimeEffect
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Effect
{
    public class ResourceTimeEffect : TickEffect
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x5df0bb4
        public ResourceTimeEffect(IEntity entity, ResourceTimeEffectDescription description)
            : base(entity, description)
        {
            _resource = GetResource(entity, description);
        }

        // PORTED_RVA: 0x5df0cd4
        public ResourceTimeEffect(IEntity entity, ResourceTimeEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _resource = GetResource(entity, description);
        }

        // PORTED_RVA: 0x5df0bf4
        private IResource GetResource(IEntity entity, ResourceTimeEffectDescription description)
        {
            return ((CharacterModel)entity).Stats[description.ResourceId];
        }

        // PORTED_RVA: 0x5df0d14
        protected override bool GetOverState()
        {
            return _resource.GetAmount() < _entity.Context.TsNow.Now;
        }
    }
}
