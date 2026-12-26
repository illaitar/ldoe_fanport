// PORTED_CLASS: Assets.Core.Models.Effect.DynamicResourceEffect
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;

namespace Assets.Core.Models.Effect
{
    public class DynamicResourceEffect : TickEffect
    {
        private readonly (DynamicResource, DynamicResourceModifier)? _dynamicResourceInfo;

        // PORTED_RVA: 0x5def7cc
        public DynamicResourceEffect(IEntity entity, DynamicResourceEffectDescription description)
            : base(entity, description)
        {
            _dynamicResourceInfo = GetDynamicResourceInfo(entity, description);
        }

        // PORTED_RVA: 0x5defa7c
        public DynamicResourceEffect(IEntity entity, DynamicResourceEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _dynamicResourceInfo = GetDynamicResourceInfo(entity, description);
        }

        // PORTED_RVA: 0x5def830
        private static (DynamicResource, DynamicResourceModifier)? GetDynamicResourceInfo(IEntity entity, DynamicResourceEffectDescription description)
        {
            if (entity.Get<IResourceCollection>("stats").TryGetValue(description.DynamicResource, out IResource resource))
            {
                return ((DynamicResource)resource, description.DynamicResourceModifier);
            }
            return null;
        }

        // PORTED_RVA: 0x5defb28
        protected override void OnStart()
        {
            if (_dynamicResourceInfo.HasValue)
            {
                _dynamicResourceInfo.Value.Item1.AddModifier(_dynamicResourceInfo.Value.Item2);
            }
        }

        // PORTED_RVA: 0x5defbcc
        protected override void OnStop()
        {
            if (_dynamicResourceInfo.HasValue)
            {
                _dynamicResourceInfo.Value.Item1.RemoveModifier(_dynamicResourceInfo.Value.Item2);
            }
        }
    }
}
