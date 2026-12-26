// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SpecializationChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SpecializationChecker : LocationObjectCheckerBase
    {
        private readonly string _specialization;
        private readonly string _notifyColor;
        private readonly string _message;

        // PORTED_RVA: 0x6067308
        public SpecializationChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _specialization = descrNode.GetString("specialization", "");
            _message = descrNode.GetString("message", "");
            _notifyColor = descrNode.GetString("notify_color", "neutral");
        }

        // PORTED_RVA: 0x6067430
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            IBuilding building = (IBuilding)target;
            IRoom room = context.LocationsManager.Current.RoomsModel.GetRoom(building.X, building.Y);
            if (room != null && room.GetRoomInfo().Item1 == _specialization)
            {
                return true;
            }
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(_message, true, 0, true, false, null, null, true), 100, _notifyColor);
            return false;
        }
    }
}
