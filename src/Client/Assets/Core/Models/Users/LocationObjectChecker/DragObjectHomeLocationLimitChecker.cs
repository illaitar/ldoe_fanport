// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DragObjectHomeLocationLimitChecker
using System.Collections.Generic;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DragObjectHomeLocationLimitChecker : LocationObjectCheckerBase
    {
        private readonly int _amount;
        private readonly HashSet<string> _dragObjectTypes;
        private readonly HashSet<string> _exceptLocations;

        // PORTED_RVA: 0x605788c
        public DragObjectHomeLocationLimitChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amount = descrNode.GetInt("amount", 0);
            _exceptLocations = descrNode.GetHashSetString("except_locations");
            if (descrNode.ContainsKey("drag_object_types"))
            {
                _dragObjectTypes = descrNode.GetHashSetString("drag_object_types");
            }
            else
            {
                _dragObjectTypes = new HashSet<string> { descrNode.GetString("drag_object_type", "") };
            }
        }

        // PORTED_RVA: 0x6057aa4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (_exceptLocations.Contains(context.Player.GlobalMapMovement.GetLocation().Id))
            {
                return true;
            }
            int count = 0;
            foreach (DragBoxObjectModel dragBoxObject in context.LocationsManager.GetLocation("home", 0).DragBoxObjects)
            {
                if (_dragObjectTypes.Contains(dragBoxObject.Id))
                {
                    count++;
                }
            }
            return count < _amount;
        }
    }
}
