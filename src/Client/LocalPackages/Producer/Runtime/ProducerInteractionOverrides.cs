// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerInteractionOverrides
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerInteractionOverrides
    {
        public sealed class InteractionOverride
        {
            // PORTED_RVA: 0x5d9df68
            public string ActionId { get; }

            // PORTED_RVA: 0x5d9df70
            public Action Used { get; }

            // PORTED_RVA: 0x5d9df78
            public string UseIcon { get; }

            // PORTED_RVA: 0x5d9dce4
            public InteractionOverride(string actionId, Action used, string useIcon)
            {
                ActionId = actionId;
                Used = used;
                UseIcon = useIcon;
            }
        }

        private readonly Dictionary<ILocationObject, InteractionOverride> _overrides = new Dictionary<ILocationObject, InteractionOverride>();

        // PORTED_RVA: 0x5d9dee0
        public ProducerInteractionOverrides()
        {
        }

        // PORTED_RVA: 0x5d9dc20
        public void Add(ILocationObject target, string actionId, Action used, string useIcon = null)
        {
            if (target == null)
                return;

            _overrides[target] = new InteractionOverride(actionId, used, useIcon);
        }

        // PORTED_RVA: 0x5d9dd44
        public void Remove(ILocationObject target, Action used)
        {
            if (target == null)
                return;

            if (_overrides.TryGetValue(target, out InteractionOverride existing) && existing.Used == used)
                _overrides.Remove(target);
        }

        // PORTED_RVA: 0x5d9de00
        public bool TryGet(ILocationObject target, out InteractionOverride interactionOverride)
        {
            if (target == null)
            {
                interactionOverride = null;
                return false;
            }

            return _overrides.TryGetValue(target, out interactionOverride);
        }

        // PORTED_RVA: 0x5d9de90
        public void Clear()
        {
            _overrides.Clear();
        }
    }
}
