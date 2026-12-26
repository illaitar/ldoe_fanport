// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RunAtvTurretSelectorLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    internal class RunAtvTurretSelectorLocationAction : LocationActionBase<RunAtvTurretSelectorLocationActionDescription>
    {
        private readonly float _sqrRadius;
        private readonly AtvDynamicParameters _dynamicParameters;
        private readonly WeaponDescription _weapon;
        private IInventoryCell _cell;
        private bool _waitShot;
        private bool _isEquipUseTracked;
        private AtvTurretTargetSelector _selector;

        public TransportModel Transport
        {
            // PORTED_RVA: 0x4599984
            get;
        }

        // PORTED_RVA: 0x459998c
        public RunAtvTurretSelectorLocationAction(
            RunAtvTurretSelectorLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Transport = (TransportModel)owner;
            _dynamicParameters = Transport.DynamicParameters as AtvDynamicParameters;
            _weapon = context.References.Weapons[description.WeaponId];
            _sqrRadius = description.Radius * description.Radius;
            Transport.Context.ModelView.GameEventsManager.Subscribe("ResetAtvTurret", OnAtvTurretReset);
        }

        // PORTED_RVA: 0x4599bd4
        internal void SetSelector(AtvTurretTargetSelector selector)
        {
            _selector = selector;
            _selector.Init(Description.AvatarFilter);
        }

        // PORTED_RVA: 0x4599c3c
        protected override void OnInit()
        {
            if (!_dynamicParameters.TurretEnabled || !Transport.ModuleBox.TryGetCellByStackId(Description.StackId, out _cell))
            {
                Complete();
                return;
            }

            _cell.StackRemoved += OnStackRemoved;
        }

        // PORTED_RVA: 0x4599d98
        protected override void OnStart()
        {
            if (_selector == null)
            {
                Complete();
                return;
            }

            Transport.Health.AmountChanged += OnHealthChanged;
            SendAtvEquipTrack("equip_use");
            _isEquipUseTracked = true;
        }

        // PORTED_RVA: 0x4599ffc
        public override void Update(double deltaTime)
        {
            if (_selector.Target == null)
            {
                return;
            }

            CallOnUpdate(deltaTime);
            if (_waitShot || !CheckDirection())
            {
                return;
            }

            if (CheckDistance(_selector.transform.position, _selector.Target.Transform.position))
            {
                Shot();
            }
        }

        // PORTED_RVA: 0x459a2c8
        private bool CheckDistance(Vector3 selfPosition, Vector3 targetPosition)
        {
            return (selfPosition.z - targetPosition.z) * (selfPosition.z - targetPosition.z)
                 + (selfPosition.x - targetPosition.x) * (selfPosition.x - targetPosition.x) <= _sqrRadius;
        }

        // PORTED_RVA: 0x459a11c
        private bool CheckDirection()
        {
            Vector3 selfPos = _selector.transform.position;
            Vector3 targetPos = _selector.Target.Transform.position;
            Vector3 direction = new Vector3(targetPos.x - selfPos.x, 0f, targetPos.z - selfPos.z).normalized;
            float dot = Vector3.Dot(direction, _selector.transform.forward);
            return (dot + 1f) * 0.5f > 0.98f;
        }

        // PORTED_RVA: 0x459a2ec
        private void Shot()
        {
            ILocationObject target = (_selector.Target.Context as ILocationObjectTargetController)?.LocationObject;
            if (!(target is CharacterModel character))
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.Set("source", Context.Player.Character);
            args.Set("target", character);
            if (!Description.AttackRequirement.Check(character, args))
            {
                return;
            }

            LocationActionDescriptionBase shotDescr = Context.Player.References.LocationActions[_weapon.AttackAction];
            ILocationAction shotAction = FactoryManager.Factory.Build<ILocationAction>(
                shotDescr.Type,
                new object[] { shotDescr, Context, Context.Player.Character, character, Transport });
            Context.LocationsManager.Current.Actions.AddAction(shotAction);
            shotAction.OnComplete += OnShotComplete;
            _waitShot = true;
        }

        // PORTED_RVA: 0x459a86c
        private void OnShotComplete(ILocationAction action)
        {
            action.OnComplete -= OnShotComplete;
            _waitShot = false;
        }

        // PORTED_RVA: 0x459a968
        private void OnAtvTurretReset(EventInvokeInfo info)
        {
            Complete();
        }

        // PORTED_RVA: 0x459a9b0
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            if (!Transport.IsBroken())
            {
                return;
            }

            Complete();
            ((AtvDynamicParameters)Transport.DynamicParameters).TurretEnabled = false;
            Transport.Context.ModelView.GameEventsManager.TriggerEvent("ResetAtvTurret");
        }

        // PORTED_RVA: 0x459aa90
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
            ((AtvDynamicParameters)Transport.DynamicParameters).TurretEnabled = false;
            Transport.Context.ModelView.GameEventsManager.TriggerEvent("ResetAtvTurret");
        }

        // PORTED_RVA: 0x459ab50
        protected override void Disposed()
        {
            if (_cell != null)
            {
                _cell.StackRemoved -= OnStackRemoved;
            }

            Transport.Health.AmountChanged -= OnHealthChanged;
            Transport.Context.ModelView.GameEventsManager.Unsubscribe("ResetAtvTurret", OnAtvTurretReset);
            if (_isEquipUseTracked)
            {
                SendAtvEquipTrack("equip_stop_use");
            }

            if (_dynamicParameters.TurretEnabled)
            {
                _dynamicParameters.TurretEnabled = false;
            }
        }

        // PORTED_RVA: 0x4599f18
        private void SendAtvEquipTrack(string action)
        {
            if (!Transport.TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }

            Transport.Context.AnalyticsManager.CustomTrack(
                true,
                true,
                "atv",
                action,
                Description.StackId,
                1,
                Context.LocationsManager.GetCurrentLocationId(),
                new Dictionary<string, object> { { "value_2", Transport.TransportLevelIndex + 1 } });
        }
    }
}
