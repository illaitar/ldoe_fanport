// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseWatchtowerChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseWatchtowerChecker : UseCollectionChecker
    {
        // PORTED_RVA: 0x606d5a0
        public UseWatchtowerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606d5a4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            IBuildingCollection collection = ((IBuilding)target).Get<IBuildingCollection>("collection");
            if (!collection.IsCompleted && !collection.IsBuilt && character.DragBox.IsEmpty())
            {
                Arguments.Arguments arguments = new Arguments.Arguments();
                string message = string.Format(
                    LocalizationManager.GetTermTranslation("ui_notify_required_tool", true, 0, true, false, null, null, true),
                    LocalizationManager.GetTermTranslation("inventory_stack_view_generator_name", true, 0, true, false, null, null, true));
                arguments.AddString("message", message);
                arguments.AddString("type", "bad");
                reasoner.AddReason(1000, "simple_notify", arguments);
                return false;
            }
            if (!collection.IsCompleted)
            {
                return !character.States["busy"].Activated;
            }
            return false;
        }
    }
}
