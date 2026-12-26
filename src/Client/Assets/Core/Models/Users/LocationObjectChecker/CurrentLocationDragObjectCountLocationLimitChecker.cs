// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CurrentLocationDragObjectCountLocationLimitChecker
using System.Collections.Generic;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CurrentLocationDragObjectCountLocationLimitChecker : LocationObjectCheckerBase
    {
        private readonly int _amount;
        private readonly string _dragObjectType;

        // PORTED_RVA: 0x6056f08
        public CurrentLocationDragObjectCountLocationLimitChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amount = descrNode.GetInt("amount", 0);
            _dragObjectType = descrNode.GetString("drag_object_type", "");
        }

        // PORTED_RVA: 0x6056fd0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            int count = 0;
            foreach (DragBoxObjectModel dragBoxObject in context.LocationModel.DragBoxObjects)
            {
                if (dragBoxObject.Id == _dragObjectType)
                {
                    count++;
                }
            }
            return count < _amount;
        }
    }
}
