// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeHighlightStructureActionDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.StructureStorage;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeHighlightStructureActionDescription : BehaviourNodeActionDescription
    {
        public List<string> StructureIds;

        // PORTED_RVA: 0x4a43358
        public BehaviourNodeHighlightStructureActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            StructureIds = descrNode.GetStringList("structure_ids");
        }

        // PORTED_RVA: 0x4a433cc
        public override bool Do(Player player)
        {
            BuilderModeModelView builderModeModelView = player.Context.ModelView.BuilderModeModelView;
            if (FindClosedStructure(player, out StructureElementObject closedStructure))
            {
                if (builderModeModelView.HighlightedStructureElementObject.Item2 != closedStructure)
                {
                    return player.Context.ModelView.BuilderModeModelView.HighlightTip(
                        closedStructure,
                        new StructureHighlightTipDescription(closedStructure.StructureHighlightType));
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4a434ec
        private bool FindClosedStructure(Player player, out StructureElementObject closedStructure)
        {
            closedStructure = null;
            Vector3 playerPosition = player.Character.Position;
            bool found = false;
            float minDistanceSqr = float.MaxValue;
            foreach (string structureId in StructureIds)
            {
                foreach (StructureElementObject structure in StructureElementsStorage.Get(structureId))
                {
                    if (!structure.IsInited)
                    {
                        continue;
                    }

                    float distanceSqr = (structure.transform.position - playerPosition).sqrMagnitude;
                    if (distanceSqr < minDistanceSqr)
                    {
                        closedStructure = structure;
                        found = true;
                        minDistanceSqr = distanceSqr;
                    }
                }
            }

            return found;
        }
    }
}
