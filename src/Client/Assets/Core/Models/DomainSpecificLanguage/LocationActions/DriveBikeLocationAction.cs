// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DriveBikeLocationAction
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DriveBikeLocationAction : LocationActionBase<DriveBikeLocationActionDescription>
    {
        private IState _cancelState;
        private IState _statesValue;
        private DpadModelView _dpadModelView;
        public float DriveMagnitude;
        private IState _leaveLocationState;
        private IState _speedLimitState;
        private IState _stanState;
        private IState _nitroState;
        private IResource _forwardSpeedResource;
        private IResource _backwardSpeedResource;
        private IResource _brokenSpeedResource;
        private IResource _motorTorqueResource;
        private IResource _steerAngleResource;
        private IResource _breakTorqueResource;
        private IResource _steerAngleLerpResource;
        private IResource _handBrakeResource;

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45526e8
            get;
            // PORTED_RVA: 0x45526f0
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45526f8
            get;
            // PORTED_RVA: 0x4552700
            private set;
        }

        public BattleContext BattleContext
        {
            // PORTED_RVA: 0x4552708
            get;
            // PORTED_RVA: 0x4552710
            private set;
        }

        public MotorcycleDynamicParameters DynamicParameters
        {
            // PORTED_RVA: 0x4552718
            get;
            // PORTED_RVA: 0x4552720
            private set;
        }

        // PORTED_RVA: 0x4552728
        public DriveBikeLocationAction(DriveBikeLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            BattleContext = context;
            TransportModel = (TransportModel)owner;
            DynamicParameters = (MotorcycleDynamicParameters)TransportModel.DynamicParameters;
            Character = TransportModel.Driver;
            _forwardSpeedResource = TransportModel.Resources["forward_speed"];
            _backwardSpeedResource = TransportModel.Resources["backward_speed"];
            _brokenSpeedResource = TransportModel.Resources["broken_max_speed"];
            _steerAngleResource = TransportModel.Resources["steer_angle"];
            _motorTorqueResource = TransportModel.Resources["motor_torque"];
            _breakTorqueResource = TransportModel.Resources["break_torque"];
            _steerAngleLerpResource = TransportModel.Resources["steer_angle_lerp"];
            _handBrakeResource = TransportModel.Resources["hand_brake"];
            _dpadModelView = BattleContext.ManagerModelView.DpadModelView;
        }

        // PORTED_RVA: 0x4552d74
        protected override void OnInit()
        {
            Character.States.Activate("drive");
            Character.States.Activate("drive_motorcycle");
            _statesValue = Character.States["drive"];
            _statesValue.Changed += OnDriveChanged;
            _leaveLocationState = Character.States["leave_location"];
            _leaveLocationState.Changed += OnLeaveLocation;
            Character.Stats["health"].AmountChanged += OnHealthChanged;
            _speedLimitState = Character.States["speed_limit"];
            _stanState = Character.States["stun"];
            _nitroState = Character.States["nitro"];
            BattleContext.ManagerModelView.TransportModeModelView.SetMode(true);
            DynamicParameters.SetParameters(0f, 0f, 3000f);
        }

        // PORTED_RVA: 0x45534b8
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45534bc
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue <= 0.0)
            {
                DynamicParameters.SetParameters(0f, 0f, 0f);
                Complete();
            }
        }

        // PORTED_RVA: 0x4553548
        private void OnLeaveLocation(IState state)
        {
            if (state.Activated)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x455361c
        private void OnDriveChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4553664
        public override void Update(double deltaTime)
        {
            Vector3 direction = _stanState.Activated
                ? Vector3.zero
                : Quaternion.Euler(0f, 45f, 0f) * _dpadModelView.Direction;
            float inputTorque = _nitroState.Activated
                ? 1f
                : (Mathf.Abs(direction.x) < 0.001f ? 0f : direction.x);
            float inputSteer = Mathf.Abs(direction.z) < 0.001f ? 0f : direction.z;
            SetControls(inputTorque, -inputSteer);
            DecreaseDurability(deltaTime);
            if (!Character.States["indirect_transport_control"].Activated)
            {
                TransportModel.TransportDescription.ConsumeFuel(TransportModel, (float)deltaTime, inputTorque);
            }
            AddDirt(inputTorque, (float)deltaTime);
            CallOnUpdate(deltaTime);
            Character.ChangeSpeed(0f);
        }

        // PORTED_RVA: 0x455434c
        private void AddDirt(float value, float delta)
        {
            SurfaceDescription surfaceDescription = TransportModel.SurfaceDescription;
            float dirtPerSecond = surfaceDescription == null
                ? TransportModel.TransportDescription.DefaultDirtPerSecond
                : surfaceDescription.TransportDirtPerSecond;
            float maxValue = Mathf.Max(0f, value);
            TransportModel.SetDirt(TransportModel.GetDirt() + maxValue * dirtPerSecond * delta);
        }

        // PORTED_RVA: 0x45539e0
        private void SetControls(float inputTorque, float inputSteer)
        {
            DriveMagnitude = TransportModel.DriveMagnitude;
            float motorTorque = (float)_motorTorqueResource.GetAmount();
            float maxSpeed = (float)_forwardSpeedResource.GetAmount();
            float backwardSpeed = (float)_backwardSpeedResource.GetAmount();
            if (_nitroState.Activated)
            {
                motorTorque += Description.MotorTorqueNitroBuff;
                maxSpeed += Description.MaxSpeedNitroBuff;
            }
            float targetSpeed = Mathf.Clamp01(inputTorque) * (maxSpeed - backwardSpeed) + backwardSpeed;
            if (inputTorque > 0f && _speedLimitState.Activated)
            {
                targetSpeed = Mathf.Min(targetSpeed, Description.SpeedLimit);
            }
            if (TransportModel.IsBroken())
            {
                targetSpeed = Mathf.Min(targetSpeed, (float)_brokenSpeedResource.GetAmount());
            }
            float absSpeed = Mathf.Abs(DriveMagnitude);
            float eval = TransportModel.TorqueFromSpeed.Evaluate(Mathf.Clamp01(absSpeed / targetSpeed));
            bool hasFuel = TransportModel.HasFuel();
            float breakTorque = 0f;
            if ((DriveMagnitude != 0f && Mathf.Sign(DriveMagnitude) != Mathf.Sign(inputTorque)) || Mathf.Approximately(0f, inputTorque) || absSpeed > targetSpeed)
            {
                breakTorque = (float)_breakTorqueResource.GetAmount();
            }
            float handBrake = (float)_handBrakeResource.GetAmount();
            float clampedSteer = Mathf.Clamp(inputSteer, -1f, 1f);
            float maxSteerAngle = (float)_steerAngleResource.GetAmount();
            float steerAngleLerp = (float)_steerAngleLerpResource.GetAmount();
            float maxDelta = Time.deltaTime * steerAngleLerp;
            if (_speedLimitState.Activated)
            {
                maxDelta *= Description.SpeedLimitSteeringModifier;
            }
            float steerAngle = Mathf.MoveTowardsAngle(DynamicParameters.SteerAngle, clampedSteer * maxSteerAngle, maxDelta);
            TransportModel.SetControls(inputTorque, inputSteer);
            float torque = ((absSpeed > 1f && !hasFuel) || absSpeed > targetSpeed) ? 0f : motorTorque * eval * inputTorque;
            DynamicParameters.SetParameters(steerAngle, torque, breakTorque + handBrake);
        }

        // PORTED_RVA: 0x45541c0
        protected void DecreaseDurability(double deltaTime)
        {
            foreach (IInventoryCell cell in TransportModel.ModuleBox.Cells)
            {
                if (cell.Stack is IDriveDurabilityInventoryStack durabilityStack)
                {
                    durabilityStack.Drive(TransportModel, deltaTime);
                }
            }
        }

        // PORTED_RVA: 0x45543d0
        protected override void Disposed()
        {
            _leaveLocationState.Changed -= OnLeaveLocation;
            _statesValue.Changed -= OnDriveChanged;
            Character.Stats["health"].AmountChanged -= OnHealthChanged;
            BattleContext.ManagerModelView.TransportModeModelView.SetMode(false);
        }
    }
}
