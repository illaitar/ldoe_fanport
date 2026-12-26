// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PetLootChecker
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class PetLootChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6062fc4
        public PetLootChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6062fc8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("loot", (IEntity)target);
            arguments.AddEntity("player", context.Player);
            arguments.AddEntity("location", context.LocationModel);
            PetLootLocationActionDescription action = context.References.LocationActions.Get<PetLootLocationActionDescription>("pet_loot");
            if (action.UseRequirement.Check(context.Player, arguments) && !action.PetWearinessRequirement.Check(context.Player, arguments))
            {
                return true;
            }
            string term = action.UseRequirement.Check(context.Player, arguments) ? "ui_tired_dog_notify" : "ui_notify_dog_door";
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true), 100, "bad");
            return false;
        }
    }
}
