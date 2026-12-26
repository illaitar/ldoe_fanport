// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DriveAtvLocationAction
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
    public sealed class DriveAtvLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const float StopToGasSpeedThreshold = 0.05f;
        private IState _cancelState;
        private IState _driveStateValue;
        private IState _driveAtvStateValue;
        private readonly DpadModelView _dpadModelView;
        public float DriveMagnitude;
        private IState _leaveLocationState;
        private IState _stanState;
        private readonly IResource _forwardSpeedResource;
        private readonly IResource _backwardSpeedResource;
        private readonly IResource _brokenSpeedResource;
        private readonly IResource _brokenHelpRotation;
        private readonly IResource _withoutFuelSpeed;
        private readonly IResource _withoutFuelHelpRotation;
        private readonly IResource _motorTorqueResource;
        private readonly IResource _breakTorqueResource;
        private readonly IResource _handBrakeResource;
        private readonly IResource _pivotTurningModificator;
        private readonly IResource _helpRotation;
        private readonly IResource _slowSideMoveTurningModificator;
        private readonly IResource _fastSideMoveTurningModificator;

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45500d4
            get;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45500dc
            get;
        }

        public BattleContext BattleContext
        {
            // PORTED_RVA: 0x45500e4
            get;
        }

        public AtvDynamicParameters DynamicParameters
        {
            // PORTED_RVA: 0x45500ec
            get;
        }

        // PORTED_RVA: 0x45500f4
        public DriveAtvLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            BattleContext = context;
            TransportModel = (TransportModel)owner;
            DynamicParameters = (AtvDynamicParameters)TransportModel.DynamicParameters;
            Character = TransportModel.Driver;
            _forwardSpeedResource = TransportModel.Resources["forward_speed"];
            _backwardSpeedResource = TransportModel.Resources["backward_speed"];
            _brokenSpeedResource = TransportModel.Resources["broken_max_speed"];
            _brokenHelpRotation = TransportModel.Resources["broken_help_rotation"];
            _withoutFuelSpeed = TransportModel.Resources["without_fuel_max_speed"];
            _withoutFuelHelpRotation = TransportModel.Resources["without_fuel_help_rotation"];
            _motorTorqueResource = TransportModel.Resources["motor_torque"];
            _breakTorqueResource = TransportModel.Resources["break_torque"];
            _handBrakeResource = TransportModel.Resources["hand_brake"];
            _pivotTurningModificator = TransportModel.Resources["pivot_turning_modificator"];
            _helpRotation = TransportModel.Resources["help_rotation"];
            _slowSideMoveTurningModificator = TransportModel.Resources["slow_side_move_turning_modificator"];
            _fastSideMoveTurningModificator = TransportModel.Resources["fast_side_move_turning_modificator"];
            _dpadModelView = BattleContext.ManagerModelView.DpadModelView;
        }

        // PORTED_RVA: 0x4550a6c
        protected override void OnInit()
        {
            Character.States.Activate("drive");
            Character.States.Activate("drive_atv");
            _driveStateValue = Character.States["drive"];
            _driveStateValue.Changed += OnDriveChanged;
            _driveAtvStateValue = Character.States["drive_atv"];
            _driveAtvStateValue.Changed += OnDriveChanged;
            _leaveLocationState = Character.States["leave_location"];
            _leaveLocationState.Changed += OnLeaveLocation;
            Character.Stats["health"].AmountChanged += OnHealthChanged;
            _stanState = Character.States["stun"];
            BattleContext.ManagerModelView.TransportModeModelView.SetMode(true);
            DynamicParameters.SetParameters(0f, 0f, 3000f, 3000f, 0f, false);
        }

        // PORTED_RVA: 0x4551194
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4551198
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            if (newValue <= 0.0)
            {
                DynamicParameters.SetParameters(0f, 0f, 0f, 0f, 0f, false);
                Complete();
            }
        }

        // PORTED_RVA: 0x4551230
        private void OnLeaveLocation(IState state)
        {
            if (state.Activated)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4551304
        private void OnDriveChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x455134c
        public override void Update(double deltaTime)
        {
            Vector3 direction = _stanState.Activated
                ? Vector3.zero
                : Quaternion.Euler(0f, 45f, 0f) * _dpadModelView.Direction;
            SetControls(direction.x, -direction.z);
            DecreaseDurability(deltaTime);
            if (!Character.States["indirect_transport_control"].Activated)
            {
                TransportModel.TransportDescription.ConsumeFuel(TransportModel, (float)deltaTime, direction.x);
            }
            AddDirt(direction.x, (float)deltaTime);
            CallOnUpdate(deltaTime);
            Character.ChangeSpeed(0f);
        }

        // PORTED_RVA: 0x4551e10
        private void AddDirt(float value, float delta)
        {
            SurfaceDescription surfaceDescription = TransportModel.SurfaceDescription;
            float dirtPerSecond = surfaceDescription == null
                ? TransportModel.TransportDescription.DefaultDirtPerSecond
                : surfaceDescription.TransportDirtPerSecond;
            float maxValue = Mathf.Max(0f, value);
            TransportModel.SetDirt(TransportModel.GetDirt() + maxValue * dirtPerSecond * delta);
        }

        // PORTED_RVA: 0x4551628
        private void SetControls(float inputTorque, float inputSteer)
        {
            DriveMagnitude = TransportModel.DriveMagnitude;
            float motorTorque = (float)_motorTorqueResource.GetAmount();
            float breakTorque = (float)_breakTorqueResource.GetAmount();
            float forwardSpeed = (float)_forwardSpeedResource.GetAmount();
            float backwardSpeed = (float)_backwardSpeedResource.GetAmount();
            float withoutFuelSpeed = (float)_withoutFuelSpeed.GetAmount();
            float targetSpeed = Mathf.Clamp01(inputTorque) * (forwardSpeed - backwardSpeed) + backwardSpeed;
            float absSpeed = Mathf.Abs(DriveMagnitude);
            float eval = TransportModel.TorqueFromSpeed.Evaluate(Mathf.Clamp01(absSpeed / targetSpeed));
            var (leftTorque, rightTorque, leftBreakTorque, rightBreakTorque, helpRotation, isPivot) =
                CalcBaseParameters(inputTorque, inputSteer, eval * motorTorque, breakTorque);
            if (TransportModel.IsBroken())
            {
                targetSpeed = Mathf.Min(targetSpeed, (float)_brokenSpeedResource.GetAmount());
                float maxHelp = (float)_brokenHelpRotation.GetAmount();
                helpRotation = Mathf.Clamp(helpRotation, -maxHelp, maxHelp);
            }
            if (!TransportModel.HasFuel())
            {
                float maxHelp = (float)_withoutFuelHelpRotation.GetAmount();
                helpRotation = Mathf.Clamp(helpRotation, -maxHelp, maxHelp);
            }
            if ((!TransportModel.HasFuel() && absSpeed > withoutFuelSpeed) || absSpeed > targetSpeed)
            {
                leftTorque = 0f;
                rightTorque = 0f;
                leftBreakTorque = breakTorque;
                rightBreakTorque = breakTorque;
            }
            float handBrake = (float)_handBrakeResource.GetAmount();
            TransportModel.SetControls(inputTorque, inputSteer);
            DynamicParameters.SetControls(inputTorque, inputSteer);
            DynamicParameters.SetParameters(leftTorque, rightTorque, leftBreakTorque + handBrake, rightBreakTorque + handBrake, helpRotation, isPivot);
        }

        // PORTED_RVA: 0x4551e94
        private (float, float, float, float, float, bool) CalcBaseParameters(float forwardControl, float sideControl, float torque, float breakTorque)
        {
            float helpRotation = (float)_helpRotation.GetAmount();
            float pivotMod = (float)_pivotTurningModificator.GetAmount();
            float fastSideMod = (float)_fastSideMoveTurningModificator.GetAmount();
            float slowSideMod = (float)_slowSideMoveTurningModificator.GetAmount();
            AtvState atvState = GetAtvState(forwardControl, sideControl);
            float leftTorque = 0f;
            float rightTorque = 0f;
            float leftBreakTorque = 0f;
            float rightBreakTorque = 0f;
            float resultHelpRotation = 0f;
            bool isPivot = false;
            switch (atvState)
            {
                case AtvState.Slowing:
                    leftBreakTorque = breakTorque;
                    rightBreakTorque = breakTorque;
                    break;
                case AtvState.Gas:
                    float driveMagnitude = TransportModel.DriveMagnitude;
                    if ((forwardControl > 0f && driveMagnitude > -StopToGasSpeedThreshold) || (forwardControl < 0f && driveMagnitude < StopToGasSpeedThreshold))
                    {
                        float signedTorque = forwardControl > 0.01f ? torque : -torque;
                        leftTorque = signedTorque;
                        rightTorque = signedTorque;
                    }
                    else
                    {
                        leftBreakTorque = breakTorque;
                        rightBreakTorque = breakTorque;
                    }
                    break;
                case AtvState.SlowingWithRotate:
                    leftBreakTorque = breakTorque;
                    rightBreakTorque = breakTorque;
                    resultHelpRotation = sideControl < -0.01f ? -helpRotation : helpRotation;
                    break;
                case AtvState.PivotRotate:
                    leftTorque = (sideControl < -0.01f ? -torque : torque) * pivotMod;
                    rightTorque = (sideControl > 0.01f ? -torque : torque) * pivotMod;
                    resultHelpRotation = sideControl < -0.01f ? -helpRotation : helpRotation;
                    isPivot = true;
                    break;
                case AtvState.GasWithRotate:
                    float currentSpeed = TransportModel.DriveMagnitude;
                    if ((forwardControl > 0.01f && currentSpeed > -StopToGasSpeedThreshold) || (forwardControl < 0.01f && currentSpeed < StopToGasSpeedThreshold))
                    {
                        float signedTorque = forwardControl > 0.01f ? torque : -torque;
                        float leftMod = sideControl < -0.01f ? slowSideMod : fastSideMod;
                        float rightMod = sideControl < -0.01f ? fastSideMod : slowSideMod;
                        leftTorque = signedTorque * leftMod;
                        rightTorque = signedTorque * rightMod;
                    }
                    else
                    {
                        leftBreakTorque = breakTorque;
                        rightBreakTorque = breakTorque;
                    }
                    bool invertHelp = forwardControl > 0.01f ? sideControl < -0.01f : sideControl >= -0.01f;
                    resultHelpRotation = invertHelp ? -helpRotation : helpRotation;
                    break;
            }
            return (leftTorque, rightTorque, leftBreakTorque, rightBreakTorque, resultHelpRotation, isPivot);
        }

        // PORTED_RVA: 0x45522d8
        private AtvState GetAtvState(float forwardControl, float sideControl)
        {
            if (Mathf.Abs(forwardControl) > 0.01f)
            {
                return Mathf.Abs(sideControl) > 0.01f ? AtvState.GasWithRotate : AtvState.Gas;
            }
            float absSpeed = Mathf.Abs(TransportModel.DriveMagnitude);
            if (Mathf.Abs(sideControl) > 0.01f)
            {
                return absSpeed > StopToGasSpeedThreshold ? AtvState.SlowingWithRotate : AtvState.PivotRotate;
            }
            return absSpeed > StopToGasSpeedThreshold ? AtvState.Slowing : AtvState.Stop;
        }

        // PORTED_RVA: 0x4551c84
        private void DecreaseDurability(double deltaTime)
        {
            foreach (IInventoryCell cell in TransportModel.ModuleBox.Cells)
            {
                if (cell.Stack is IDriveDurabilityInventoryStack durabilityStack)
                {
                    durabilityStack.Drive(TransportModel, deltaTime);
                }
            }
        }

        // PORTED_RVA: 0x4552350
        protected override void Disposed()
        {
            _leaveLocationState.Changed -= OnLeaveLocation;
            _driveStateValue.Changed -= OnDriveChanged;
            _driveAtvStateValue.Changed -= OnDriveChanged;
            Character.Stats["health"].AmountChanged -= OnHealthChanged;
            BattleContext.ManagerModelView.TransportModeModelView.SetMode(false);
        }
    }
}
