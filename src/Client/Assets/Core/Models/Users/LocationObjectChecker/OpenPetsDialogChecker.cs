// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenPetsDialogChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenPetsDialogChecker : OpenEnclosureDialogChecker
    {
        // PORTED_RVA: 0x6061c64
        public OpenPetsDialogChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6061c68
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            PetWorkbench workbench = target.GetProperty<PetWorkbench>("workbench");
            if (!HasAdultPets(context, workbench) && !HasChildPets(context, workbench))
            {
                string message = context.References.ContentViews["dogs_enclosure_workbench"].ParamsNode.GetString("dog_required_message", "");
                SimpleNotify(reasoner, message);
                return false;
            }
            if (target.GetProperty<PrimitiveProperty<bool>>("is_broken").Value)
            {
                return false;
            }
            return context.LocationModel.Id == "home";
        }

        // PORTED_RVA: 0x6061ef8
        private static void SimpleNotify(IReasoner reasoner, string message)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true));
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
        }
    }
}
