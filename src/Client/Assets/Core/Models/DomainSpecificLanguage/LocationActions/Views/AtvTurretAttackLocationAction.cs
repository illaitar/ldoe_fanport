// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AtvTurretAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class AtvTurretAttackLocationAction : CharacterFreeWeaponAttackLocationAction<CharacterFreeWeaponAttackLocationActionDescription>
    {
        private VisualizableDurabilityInventoryStack _stack;

        public TransportModel Transport
        {
            // PORTED_RVA: 0x45e79bc
            get;
        }

        // PORTED_RVA: 0x45e79c4
        public AtvTurretAttackLocationAction(CharacterFreeWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target, TransportModel transport)
            : base(description, context, owner, target)
        {
            Transport = transport;
        }

        // PORTED_RVA: 0x45e7a58
        protected override void OnInit()
        {
            if (Transport != null && Transport.ModuleBox.TryGetByStackId(Description.StackId, out IInventoryStack stack) && stack is VisualizableDurabilityInventoryStack durabilityStack)
            {
                _stack = durabilityStack;
                base.OnInit();
                return;
            }
            Complete();
        }

        // PORTED_RVA: 0x45e7b5c
        protected override bool CheckWalls(Vector3 targetPosition, Vector3 sourcePosition)
        {
            return base.CheckWalls(targetPosition, sourcePosition + Vector3.up * 5f);
        }

        // PORTED_RVA: 0x45e7c34
        protected override void DecreaseDurability()
        {
            _stack.ChangeDurability(-Description.ShotCost);
            if (_stack.Durability > 0)
            {
                return;
            }
            if (Transport.ModuleBox.TryGetCell(_stack, out IInventoryCell cell))
            {
                cell.Clear();
                ((AtvDynamicParameters)Transport.DynamicParameters).TurretEnabled = false;
                Transport.Context.ModelView.GameEventsManager.TriggerEvent("ResetAtvTurret");
            }
        }

        // PORTED_RVA: 0x45e7dd4
        protected override void OnTargetHit(CharacterModel target, int delta)
        {
            if (delta <= 0 || Transport == null || !IsAtvOrRentAtv(Transport))
            {
                return;
            }
            bool isDriver = Transport.Driver != null && Transport.Driver.Id == Context.Player.Character.Id;
            bool isPlayerTransport = Context.Player.Transport != null && Context.Player.Transport.Contains(Transport);
            if (isDriver || isPlayerTransport)
            {
                Context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("damage_deal", delta);
            }
        }

        // PORTED_RVA: 0x45e7f00
        private static bool IsAtvOrRentAtv(TransportModel transportModel)
        {
            return transportModel.TransportType == "atv"
                || transportModel.TransportDescription.Id == "atv"
                || transportModel.TransportDescription.Id == "rent_atv"
                || transportModel.Id == "atv"
                || transportModel.Id == "rent_atv";
        }
    }
}
