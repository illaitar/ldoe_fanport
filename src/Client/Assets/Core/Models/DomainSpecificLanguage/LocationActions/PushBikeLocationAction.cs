// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PushBikeLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PushBikeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public float NormalizedSpeedMagnitude;
        private IState _statesValue;
        private readonly DpadModelView _dpadModelView;
        private TransportDescription _transportDescription;
        private IResource _forwardSpeedResource;
        private IResource _backwardSpeedResource;
        private IResource _brokenSpeedResource;
        private IResource _motorTorqueResource;
        private IResource _steerAngleResource;
        private IResource _breakTorqueResource;
        private IResource _steerAngleLerpResource;
        private IResource _maxPushSpeedResource;

        public BattleContext BattleContext
        {
            // PORTED_RVA: 0x4591b34
            get;
        }

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x4591b3c
            get;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4591b44
            get;
        }

        public float DriveMagnitude
        {
            // PORTED_RVA: 0x4591b4c
            get;
            // PORTED_RVA: 0x4591b54
            private set;
        }

        public float SpeedNormalized
        {
            // PORTED_RVA: 0x4591b5c
            get;
            // PORTED_RVA: 0x4591b64
            private set;
        }

        public MotorcycleDynamicParameters DynamicParameters
        {
            // PORTED_RVA: 0x4591b6c
            get;
            // PORTED_RVA: 0x4591b74
            private set;
        }

        // PORTED_RVA: 0x4591b7c
        public PushBikeLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            BattleContext = context;
            TransportModel = (TransportModel)owner;
            DynamicParameters = (MotorcycleDynamicParameters)TransportModel.DynamicParameters;
            Character = TransportModel.Driver;
            _dpadModelView = BattleContext.ManagerModelView.DpadModelView;
            _transportDescription = TransportModel.TransportDescription;
        }

        // PORTED_RVA: 0x4591d3c
        protected override void OnInit()
        {
            Character.States.Activate("drive");
            _statesValue = Character.States["drive"];
            _statesValue.Changed += OnDriveChanged;

            _forwardSpeedResource = TransportModel.Resources["forward_speed"];
            _backwardSpeedResource = TransportModel.Resources["backward_speed"];
            _brokenSpeedResource = TransportModel.Resources["broken_max_speed"];
            _steerAngleResource = TransportModel.Resources["steer_angle"];
            _motorTorqueResource = TransportModel.Resources["motor_torque"];
            _breakTorqueResource = TransportModel.Resources["break_torque"];
            _steerAngleLerpResource = TransportModel.Resources["steer_angle_lerp"];
            _maxPushSpeedResource = TransportModel.Resources["push_max_speed"];

            Character.Stats["health"].AmountChanged += OnHealthChanged;
            BattleContext.ManagerModelView.TransportModeModelView.SetMode(true);
        }

        // PORTED_RVA: 0x4592594
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4592598
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue <= 0d)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4592604
        private void OnDriveChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x459264c
        public override void Update(double deltaTime)
        {
            Vector3 direction = Quaternion.Euler(0f, 45f, 0f) * _dpadModelView.Direction;
            float inputTorque = Mathf.Abs(direction.x) < 0.001f ? 0f : direction.x;
            float inputSteer = Mathf.Abs(direction.z) < 0.001f ? 0f : direction.z;
            SetControls(inputTorque, -inputSteer);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x459271c
        private void SetControls(float inputTorque, float inputSteer)
        {
            float driveMagnitude = TransportModel.DriveMagnitude;
            DriveMagnitude = Mathf.Abs(driveMagnitude) < 0.001f ? 0f : driveMagnitude;
            float maxPushSpeed = (float)_maxPushSpeedResource.GetAmount();
            NormalizedSpeedMagnitude = DriveMagnitude / maxPushSpeed;
            SpeedNormalized = TransportModel.TorqueFromSpeed.Evaluate(Mathf.Abs(DriveMagnitude) / maxPushSpeed);

            float motorTorque = (float)_motorTorqueResource.GetAmount();
            float breakTorque = (DriveMagnitude == 0f || Mathf.Sign(DriveMagnitude) == Mathf.Sign(inputTorque)) && !Mathf.Approximately(0f, inputTorque)
                ? 0f
                : (float)_breakTorqueResource.GetAmount();

            float targetSteerAngle = Mathf.Clamp(inputSteer, -1f, 1f) * (float)_steerAngleResource.GetAmount();
            float steerAngle = Mathf.MoveTowardsAngle(
                DynamicParameters.SteerAngle,
                targetSteerAngle,
                (float)_steerAngleLerpResource.GetAmount() * Time.deltaTime);

            TransportModel.SetControls(inputTorque, inputSteer);
            DynamicParameters.SetParameters(steerAngle, SpeedNormalized * inputTorque * motorTorque, breakTorque);
        }

        // PORTED_RVA: 0x4592b6c
        protected override void Completed()
        {
            base.Completed();
            DynamicParameters.SetParameters(0f, 0f, 0f);
        }

        // PORTED_RVA: 0x4592bd4
        protected override void Disposed()
        {
            BattleContext.ManagerModelView.TransportModeModelView.SetMode(false);
            Character.Stats["health"].AmountChanged -= OnHealthChanged;
            _statesValue.Changed -= OnDriveChanged;
        }
    }
}
