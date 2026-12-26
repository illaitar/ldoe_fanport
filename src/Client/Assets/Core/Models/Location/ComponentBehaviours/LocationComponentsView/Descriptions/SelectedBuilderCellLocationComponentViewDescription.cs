// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.SelectedBuilderCellLocationComponentViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions
{
    public sealed class SelectedBuilderCellLocationComponentViewDescription : LocationComponentViewDescriptionBase
    {
        private readonly List<BuilderBlockedCellDescription> _blockedCells = new List<BuilderBlockedCellDescription>();

        // PORTED_RVA: 0x5d2f930
        public SelectedBuilderCellLocationComponentViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("cell_indexes"))
            {
                _blockedCells.Add(new BuilderBlockedCellDescription(node));
            }
        }

        // PORTED_RVA: 0x5d2fd14
        public bool IsBlocked(Player player, int cellIndex)
        {
            for (int i = 0; i < _blockedCells.Count; i++)
            {
                if (_blockedCells[i].Requirement.Check(player))
                {
                    return _blockedCells[i].IsBlocked(cellIndex);
                }
            }
            return false;
        }
    }
}
