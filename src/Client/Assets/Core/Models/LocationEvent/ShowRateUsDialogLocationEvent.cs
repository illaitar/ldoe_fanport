// PORTED_CLASS: Assets.Core.Models.LocationEvent.ShowRateUsDialogLocationEvent
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class ShowRateUsDialogLocationEvent : BaseOnceSingleLocationEvent<SingleLocationEventDescription>
    {
        // PORTED_RVA: 0x5cea978
        public ShowRateUsDialogLocationEvent(Player player, LocationModel location, SingleLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5cea9e8
        protected override bool Check()
        {
            if (_player.Resources["rate_us_shown"].GetAmount() != 0.0)
            {
                return false;
            }
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddEntity("character", _player);
            arguments.AddEntity("location", _location);
            References references = _player.Context.References;
            string requirementId = references.ContentViews["rate_us_dialog"].ParamsNode.GetString("requirement_id", "");
            IRequirement requirement = references.Requirements[requirementId].Requirement;
            GlobalMapMovement globalMapMovement = _player.GlobalMapMovement;
            if (!globalMapMovement.InsideHomeLocation)
            {
                return false;
            }
            if (globalMapMovement.LastGlobalMapLocationDescription == globalMapMovement.GlobalMapLocationDescription)
            {
                return false;
            }
            return requirement.Check(_player, arguments);
        }
    }
}
