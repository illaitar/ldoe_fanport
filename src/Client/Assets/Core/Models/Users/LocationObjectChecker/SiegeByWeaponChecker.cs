// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SiegeByWeaponChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SiegeByWeaponChecker : LocationObjectCheckerBase
    {
        private const string _breakWallsNotifyDialog = "break_walls_notify_dialog";
        private readonly string _notifyRequiredWeapon;

        // PORTED_RVA: 0x6065bd8
        public SiegeByWeaponChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _notifyRequiredWeapon = descrNode.GetString("notify_required_weapon", "");
        }

        // PORTED_RVA: 0x6065c74
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            ObjectDestructWeaponsComponentDescription destructWeapons = ((LocationObjectModel)target).Description.Components.Get<ObjectDestructWeaponsComponentDescription>("destruct_weapons");
            CharacterModel characterModel = (CharacterModel)owner;
            if (characterModel.WeaponCell.Stack != null && destructWeapons.DestructWeapons.ContainsKey(characterModel.WeaponCell.Stack.Id))
            {
                return !characterModel.States["busy"].Activated;
            }
            if (destructWeapons.DestructWeapons.Count > 0)
            {
                InventoryStackView stackView = context.References.InventoryStackViews[destructWeapons.DestructWeapons.Keys.First()];
                string message = string.Format(
                    LocalizationManager.GetTermTranslation(_notifyRequiredWeapon, true, 0, true, false, null, null, true),
                    LocalizationManager.GetTermTranslation(stackView.Name, true, 0, true, false, null, null, true));
                AddSimpleNotificationToReasoner(reasoner, message, 1000, "bad");
            }
            else
            {
                SimpleNotify(reasoner, _breakWallsNotifyDialog);
            }
            return false;
        }

        // PORTED_RVA: 0x60661c8
        private void SimpleNotify(IReasoner reasoner, string message)
        {
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true), 100, "bad");
        }
    }
}
