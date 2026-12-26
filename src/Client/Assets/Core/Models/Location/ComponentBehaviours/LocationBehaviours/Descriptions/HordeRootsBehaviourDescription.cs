// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.HordeRootsBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class HordeRootsBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _hordeRootsComponentId;

        // PORTED_RVA: 0x5d3f9c8
        public HordeRootsBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _hordeRootsComponentId = descrNode.GetString("cid_horde_roots", string.Empty);
        }

        // PORTED_RVA: 0x5d3fa68
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _hordeRootsComponentId;
        }

        // PORTED_RVA: 0x5d3fb1c
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            yield break;
        }

        // PORTED_RVA: 0x5d3fbbc
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d3fc5c
        public HordeRootsLocationComponent GetHordeRootsComponent(LocationModel location)
        {
            return location.GetLocationComponent<HordeRootsLocationComponent>(_hordeRootsComponentId);
        }

        // PORTED_RVA: 0x5d3fcb4
        public void UpdateRoots(HordeRootsLocationComponent hordeRootsComponent, Player player, global::Assets.Core.Models.Arguments.Arguments args)
        {
            hordeRootsComponent.ClearRoots();
            foreach (HordeRoot root in hordeRootsComponent.AllRoots)
            {
                if (root.Check(player, args))
                {
                    hordeRootsComponent.AddRoot(root);
                }
            }
        }
    }
}
