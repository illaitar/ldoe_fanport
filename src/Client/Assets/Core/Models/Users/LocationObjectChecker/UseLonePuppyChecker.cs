// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseLonePuppyChecker
using System.Collections.Generic;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseLonePuppyChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606be50
        public UseLonePuppyChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606be54
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IActionDescription action = context.References.Actions["lone_puppy"];
            CharacterModel puppy = (CharacterModel)target;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", context.LocationModel);
            CharacterModel character = (CharacterModel)owner;
            arguments.AddEntity("character", character);
            arguments.AddString("color", puppy.Stats["dog_color"].GetAmount().ToString());
            arguments.AddDouble("rank", puppy.Stats["dog_rank"].GetAmount());
            arguments.AddDouble("max_rank", puppy.Stats["dog_max_rank"].GetAmount());
            arguments.AddDouble("gender", puppy.Stats["dog_gender"].GetAmount());
            if (!action.Check(context.Player, arguments))
            {
                AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full", true, 0, true, false, null, null, true), 100, "bad");
                return false;
            }
            if (character.States["busy"].Activated || !character.States["default"].Activated)
            {
                return false;
            }
            return puppy.Stats["can_use"].GetAmount() != 0.0;
        }
    }
}
