// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerLiftChecker
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Manager;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerLiftChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605289c
        public BunkerLiftChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60528a0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LiftRequirement requirement = target.GetProperty<PrimitiveProperty<LiftRequirement>>("lift_requirement").Value;
            string codeLocationId = target.GetProperty<PrimitiveProperty<string>>("code_location").Value;
            CodeLocation codeLocation = context.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary[codeLocationId];
            switch (requirement)
            {
                case LiftRequirement.True:
                    return true;
                case LiftRequirement.Code:
                    return codeLocation.CheckUnlocked();
                case LiftRequirement.Device:
                    if (SystemRequirementHelper.BunkerValidate())
                    {
                        return true;
                    }
                    SimpleNotify(reasoner, "bunker_terminal_weak_power_speech");
                    return false;
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x6052afc
        private static void SimpleNotify(IReasoner reasoner, string message)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true));
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
        }
    }
}
