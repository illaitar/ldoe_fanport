// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenBreedingDialogChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenBreedingDialogChecker : OpenEnclosureDialogChecker
    {
        // PORTED_RVA: 0x605fbd4
        public OpenBreedingDialogChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605fbdc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string messageKey = context.References.ContentViews["dogs_enclosure_workbench"].ParamsNode.GetString("adult_dog_required_message", "");
            PetWorkbench workbench = target.GetProperty<PetWorkbench>("workbench");
            Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 ownerPos = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 euler = Quaternion.LookRotation(targetPos - ownerPos).eulerAngles;
            ((CharacterModel)owner).SetRotation(new Vector3(0f, euler.y, 0f), true);
            if (!HasAdultPets(context, workbench))
            {
                SimpleLocalizedNotify(reasoner, LocalizationManager.GetTermTranslation(messageKey, true, 0, true, false, null, null, true));
                return false;
            }
            if (target.GetProperty<PrimitiveProperty<bool>>("is_broken").Value)
            {
                return false;
            }
            return context.LocationModel.Id == "home";
        }

        // PORTED_RVA: 0x6060db0
        private void SimpleLocalizedNotify(IReasoner reasoner, string message)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", message);
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
        }
    }
}
