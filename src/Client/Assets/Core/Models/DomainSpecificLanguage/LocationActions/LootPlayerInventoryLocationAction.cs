// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LootPlayerInventoryLocationAction
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class LootPlayerInventoryLocationAction : LocationActionBase<LootPlayerInventoryLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4570cb0
        public LootPlayerInventoryLocationAction(LootPlayerInventoryLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4570d98
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4570d9c
        protected override void OnStart()
        {
            _character.States.Deactivate("player_stealth");
            Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());

            LocationObjectViewDescription view = _context.References.LocationObjectsViews.Get<LocationObjectViewDescription>(_target.LocationObjectId);
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("inventories", _context.Player.PlayerInventories.Get(Description.Inventory));
            dialogParams.Add("loot_source", "chest");
            dialogParams.Add("title_icon", "UI/Icon_loot");
            dialogParams.Add("title_label", LocalizationManager.GetTermTranslation(view.Name));

            if (Target is IBuilding building)
            {
                dialogParams.Add("info_dialog_description", _context.References.GetInfoDialogDescription(building.Description.InfoDialogId));
                string inventoriesId;
                if (building.Description is PlayerInventoryStorageBuildingDescription storageDescription)
                {
                    inventoriesId = storageDescription.InventoryId;
                }
                else if (building.Description is ContainerFurnitureBuildingDescription containerDescription)
                {
                    inventoriesId = containerDescription.Inventory;
                }
                else
                {
                    inventoriesId = building.Description.Id;
                }

                dialogParams.Add("inventories_id", inventoriesId);
            }

            _context.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("loot", dialogParams));
            Complete();
        }

        // PORTED_RVA: 0x4571760
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4571764
        protected override void Disposed()
        {
        }
    }
}
