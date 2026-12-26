// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LootLocationObjectInventoryLocationAction
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class LootLocationObjectInventoryLocationAction : LocationActionBase<LootLocationObjectInventoryLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4570398
        public LootLocationObjectInventoryLocationAction(LootLocationObjectInventoryLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4570480
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4570484
        protected override void OnStart()
        {
            _character.States.Deactivate("player_stealth");
            IInventories inventory = _target.GetInventory(_context.LocationModel, Description.InventoryKind);
            if (inventory == null)
            {
                Complete();
                return;
            }

            Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());

            LyingObjectViewDescription view = _context.References.LocationObjectsViews.Get<LyingObjectViewDescription>(_target.LocationObjectId);
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("inventories", inventory);
            dialogParams.Add("loot_source", "chest");
            dialogParams.Add("title_icon", "UI/Icon_loot");
            dialogParams.Add("title_label", LocalizationManager.GetTermTranslation(view.Name));

            _context.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("loot", dialogParams));
            Complete();
        }

        // PORTED_RVA: 0x4570af4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4570af8
        protected override void Disposed()
        {
        }
    }
}
