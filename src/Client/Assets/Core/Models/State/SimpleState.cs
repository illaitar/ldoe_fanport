// PORTED_CLASS: Assets.Core.Models.State.SimpleState
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;

namespace Assets.Core.Models.State
{
    public class SimpleState : State<StateDescription>
    {
        private readonly ValueTuple<DynamicResource, DynamicResourceModifier>? _dynamicResourceInfo;

        // PORTED_RVA: 0x5bc5530
        public SimpleState(IEntity entity, StateDescription description, IDictionary<string, object> initNode) : base(entity, description, initNode)
        {
            _dynamicResourceInfo = GetDynamicResourceInfo(entity, description);
        }

        // PORTED_RVA: 0x5bc55dc
        private static ValueTuple<DynamicResource, DynamicResourceModifier>? GetDynamicResourceInfo(IEntity entity, StateDescription description)
        {
            IResourceCollection stats = entity.Get<IResourceCollection>("stats");
            if (stats.TryGetValue(description.DynamicResource, out IResource resource))
            {
                return ((DynamicResource)resource, description.DynamicResourceModifier);
            }
            return null;
        }

        // PORTED_RVA: 0x5bc5870
        protected override void OnActivate()
        {
            if (_dynamicResourceInfo.HasValue)
            {
                _dynamicResourceInfo.Value.Item1.AddModifier(_dynamicResourceInfo.Value.Item2);
            }
        }

        // PORTED_RVA: 0x5bc5914
        protected override void OnDeactivate()
        {
            if (_dynamicResourceInfo.HasValue)
            {
                _dynamicResourceInfo.Value.Item1.RemoveModifier(_dynamicResourceInfo.Value.Item2);
            }
        }
    }
}
