// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AtvHarpoonShotLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    internal class AtvHarpoonShotLocationAction : LocationActionBase<AtvHarpoonShotLocationActionDescription>, ITransportLocationAction
    {
        private const float VerticalPivotOffset = 3f;
        private const string SwampAtvCategory = "swamp_atv";
        private const string SwampRegionCategory = "swamp_region";
        private const string SwampAtvLocationId = "swamp_atv_location";
        private const string MapObjectsAction = "map_objects";
        private const string GateWinchAtvLabel = "gate_winch_atv";
        private const string HarpoonPulloutComponentId = "harpoon_pullout";

        private readonly AtvDynamicParameters _parameters;
        private readonly float _sqrDistance;
        private readonly Quaternion _dpadRotation;
        private readonly float _breakAngleValue;
        private readonly CharacterModel _owner;
        private readonly IState _state;
        private IDurabilityInventoryStack _stack;
        private IHarpoonTargetController _target;
        private double _pullProgress;
        private DpadModelView _dpad;
        private bool _isEquipUseTracked;

        // PORTED_RVA: 0x4521bac
        // PORTED_RVA: 0x4521c5c
        public event Action<RaycastHit> TargetHit;

        // PORTED_RVA: 0x4521d0c
        // PORTED_RVA: 0x4521da8
        public event Action Progress;

        // PORTED_RVA: 0x4521e44
        // PORTED_RVA: 0x4521ee0
        public event Action Miss;

        // PORTED_RVA: 0x4521f7c
        public TransportModel TransportModel { get; }

        public RaycastHit Hit
        {
            // PORTED_RVA: 0x4521f84
            get;
            // PORTED_RVA: 0x4521f9c
            internal set;
        }

        public Vector3 Forward
        {
            // PORTED_RVA: 0x4521fbc
            get;
            // PORTED_RVA: 0x4521fc8
            internal set;
        }

        public Vector3 ToTarget
        {
            // PORTED_RVA: 0x4521fd4
            get;
            // PORTED_RVA: 0x4521fe4
            internal set;
        }

        // PORTED_RVA: 0x4521ff4
        public IHarpoonTargetController HarpoonTarget => _target;

        // PORTED_RVA: 0x4521ffc
        public AtvHarpoonShotLocationAction(
            AtvHarpoonShotLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            TransportModel = _owner.Transport;
            _parameters = (AtvDynamicParameters)TransportModel.DynamicParameters;
            _sqrDistance = Description.PullDistance * Description.PullDistance;
            _dpad = context.ManagerModelView.DpadModelView;
            _dpadRotation = Quaternion.Euler(0f, 45f, 0f);
            _breakAngleValue = Mathf.Abs(Mathf.Cos(description.BreakAngle * 0.5f));
            TransportModel.Context.ModelView.GameEventsManager.Subscribe("ResetAtvHarpoon", OnResetAtvHarpoon);
            _state = _owner.States["harpoon_pulling"];
        }

        // PORTED_RVA: 0x4522314
        protected override void OnInit()
        {
            if (!TransportModel.ModuleBox.TryGetByStackId(Description.StackId, out IInventoryStack stack))
            {
                Complete();
                return;
            }

            _stack = (IDurabilityInventoryStack)stack;
            _target = _parameters.HarpoonCurrentTarget;
        }

        // PORTED_RVA: 0x4522408
        protected override void OnStart()
        {
            if (!TryHit(_target, out RaycastHit hit))
            {
                Miss?.Invoke();
                Complete();
                return;
            }

            Hit = hit;
            _state.Activate(_owner);
            TargetHit?.Invoke(hit);
            SendAtvEquipTrack("equip_use");
            _isEquipUseTracked = true;
        }

        // PORTED_RVA: 0x4522584
        private bool TryHit(IHarpoonTargetController target, out RaycastHit result)
        {
            result = default;
            if (_target == null)
            {
                return false;
            }

            if (!CheckDistance(target) || !TryGetIntersection(target, out result))
            {
                return false;
            }

            return (Vector3.Dot(Forward, ToTarget) + 1f) * 0.5f >= _breakAngleValue;
        }

        // PORTED_RVA: 0x452270c
        private bool CheckDistance(IHarpoonTargetController target)
        {
            return (TransportModel.Position - target.Collider.bounds.center).sqrMagnitude <= _sqrDistance;
        }

        // PORTED_RVA: 0x4522834
        private bool TryGetIntersection(IHarpoonTargetController target, out RaycastHit result)
        {
            Vector3 origin = TransportModel.Position + Vector3.up * VerticalPivotOffset;
            Vector3 delta = target.Collider.bounds.center - origin;
            float distance = delta.magnitude;
            Ray ray = new Ray(origin, delta.normalized);
            int mask = LayerMask.GetMask("Obstacle");
            if (Physics.Raycast(ray, out result, distance, mask))
            {
                return result.transform.IsChildOf(target.Transform);
            }

            return false;
        }

        // PORTED_RVA: 0x4522c84
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);

            if ((Vector3.Dot(Forward, ToTarget) + 1f) * 0.5f < _breakAngleValue)
            {
                Complete();
            }

            Vector3 dpadDir = _dpadRotation * _dpad.Direction;
            if (CheckDistance(_target) || dpadDir.x >= 0f)
            {
                _pullProgress = Math.Clamp(_pullProgress + deltaTime * -0.5, 0.0, float.MaxValue);
            }
            else
            {
                _pullProgress += deltaTime;
                Progress?.Invoke();
            }

            if (_pullProgress >= Description.PullTime)
            {
                TrySendSwampAtvWinchGateTrack();
                _target.PullOut(ToTarget, Hit.point);
                PullOut();
            }
        }

        // PORTED_RVA: 0x4522c3c
        private bool CheckBreakAngle()
        {
            return (Vector3.Dot(Forward, ToTarget) + 1f) * 0.5f < _breakAngleValue;
        }

        // PORTED_RVA: 0x452321c
        private void PullOut()
        {
            Complete();
            _stack.ChangeDurability(-Description.ShotCost);
            if (_stack.Durability < 1 && TransportModel.ModuleBox.TryGetCell(_stack, out IInventoryCell cell))
            {
                cell.Clear();
            }
        }

        // PORTED_RVA: 0x4523298
        private void OnResetAtvHarpoon(EventInvokeInfo info)
        {
            Complete();
        }

        // PORTED_RVA: 0x45232e0
        protected override void Disposed()
        {
            Miss = null;
            TargetHit = null;
            Progress = null;
            _state.Deactivate(_owner);
            TransportModel.Context.ModelView.GameEventsManager.Unsubscribe("ResetAtvHarpoon", OnResetAtvHarpoon);
            if (_isEquipUseTracked)
            {
                SendAtvEquipTrack("equip_stop_use");
            }
        }

        // PORTED_RVA: 0x4522628
        private void SendAtvEquipTrack(string action)
        {
            if (!TransportModel.TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }

            AnalyticsManager analyticsManager = TransportModel.Context.AnalyticsManager;
            string stackId = Description.StackId ?? string.Empty;
            string locationId = Context.LocationsManager.GetCurrentLocationId() ?? string.Empty;
            int level = TransportModel.TransportLevelIndex + 1;
            Dictionary<string, object> customParams = new Dictionary<string, object>
            {
                { "value_2", level }
            };
            analyticsManager.CustomTrack(true, true, "atv", action ?? string.Empty, stackId, 1, locationId, customParams);
        }

        // PORTED_RVA: 0x4522f50
        private void TrySendSwampAtvWinchGateTrack()
        {
            if (_target is HarpoonLocationObjectTargetController targetController)
            {
                LocationObjectModel model = targetController.LocationObjectModel;
                if (model != null && model.Description.Components.TryGetValue(HarpoonPulloutComponentId, out IObjectComponentDescription _))
                {
                    string category = Context.LocationModel.Description.Id == SwampAtvLocationId ? SwampAtvCategory : SwampRegionCategory;
                    Dictionary<string, object> customParams = new Dictionary<string, object>
                    {
                        { "sublabel_2", model.Id ?? string.Empty },
                        { "sublabel_3", TransportModel.Context.AnalyticsManager.GetPointOfInterestId(model) }
                    };
                    string locationId = Context.LocationsManager.GetCurrentLocationId();
                    TransportModel.Context.AnalyticsManager.CustomTrack(true, true, category, MapObjectsAction, GateWinchAtvLabel, 1, locationId, customParams);
                }
            }
        }
    }
}
