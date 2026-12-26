// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClosestDragBoxPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClosestDragBoxPointOfInterest : PointOfInterest
    {
        private readonly string _dragBox;
        private readonly List<string> _ignoreIds;
        private readonly bool _checkPath;
        private readonly float _pathIndent;

        // PORTED_RVA: 0x46a8518
        public ClosestDragBoxPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _dragBox = descrNode.GetString("drag_box", string.Empty);
            _ignoreIds = descrNode.GetStringList("ignore_ids");
            _checkPath = descrNode.GetBool("check_path", false);
            _pathIndent = descrNode.GetFloat("path_indent", 0.4f);
        }

        // PORTED_RVA: 0x46a8668
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            float minSqrDist = float.MaxValue;
            DragBoxObjectModel closest = null;
            foreach (DragBoxObjectModel dragBox in location.DragBoxObjects)
            {
                if (!dragBox.Taken && (string.IsNullOrEmpty(_dragBox) || dragBox.Id == _dragBox) && !_ignoreIds.Contains(dragBox.Id))
                {
                    if (!_checkPath || location.FindPath(owner.Position, dragBox.Position, _pathIndent, owner.AvatarDescription.AreaMask) != null)
                    {
                        float sqrDist = (owner.Position - dragBox.Position).sqrMagnitude;
                        if (sqrDist < minSqrDist)
                        {
                            minSqrDist = sqrDist;
                            closest = dragBox;
                        }
                    }
                }
            }

            if (closest == null)
            {
                return new RandomEscapePointOfInterest(new Dictionary<string, object>()).Generate(player, location, owner);
            }
            return closest.Position;
        }
    }
}
