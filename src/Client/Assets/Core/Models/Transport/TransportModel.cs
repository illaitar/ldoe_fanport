// PORTED_CLASS: Assets.Core.Models.Transport.TransportModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Property;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using Client.Game.Battle.Location.Roads;
using Client.Game.Battle.Transport.DynamicParams;
using Client.Models.References;
using Extensions;
using Models.Model.GlobalTimers;
using UnityEngine;
using Utils;

namespace Assets.Core.Models.Transport
{
    public class TransportModel : LocationObjectModel
    {
        public readonly InventoryCellBox ModuleBox;
        private readonly LimitedResource _dirt;
        private IFuelBehaviour _fuelBehaviour;
        private readonly BoundsProperty _bounds;
        private readonly PrimitiveProperty<Vector3> _speed;
        private float _cachedDirt;
        private float _cachedMaxDirt;
        private double _fuelCached;
        private bool _areDynamicResourcesAlreadyRestored;
#pragma warning disable 0169
        private bool _surfaceModifiersApplied;
#pragma warning restore 0169
        private bool _isPlayerTransport;
        private readonly IResource _forwardSpeedResource;
        private readonly ActualProperty<float> _angularVelocity;
        private readonly IExperienceResource _transportExperience;
        private readonly SurfaceModifiersApplicator _surfaceModifiersApplicator;

        // PORTED_RVA: 0x5b86a0c
        // PORTED_RVA: 0x5b86abc
        public event Action<Vector3> OnPositionChanged;

        // PORTED_RVA: 0x5b86b6c
        // PORTED_RVA: 0x5b86c1c
        public event Action<Vector3> OnRotationChanged;

        // PORTED_RVA: 0x5b86ccc
        // PORTED_RVA: 0x5b86d7c
        public event Action<TransportModel, string, string> OnPaintChanged;

        // PORTED_RVA: 0x5b86e2c
        // PORTED_RVA: 0x5b86ec8
        public event Action OnExhaustShot;

        // PORTED_RVA: 0x5b86f64
        // PORTED_RVA: 0x5b87014
        public event Action<Vector3, float> OnPositionReset;

        // PORTED_RVA: 0x5b870c4
        // PORTED_RVA: 0x5b87174
        public event Action<IVisualizablePlaceholderAssignableInventoryStackDescription> UpgradeModuleVisualElementInstalled;

        // PORTED_RVA: 0x5b87224
        // PORTED_RVA: 0x5b872d4
        public event Action<IVisualizablePlaceholderAssignableInventoryStackDescription> UpgradeModuleVisualElementRemoved;

        // PORTED_RVA: 0x5b87384
        public string TransportType => TransportDescription.Type;

        // PORTED_RVA: 0x5b8739c
        public IResourceCollection Resources { get; }

        // PORTED_RVA: 0x5b873a4
        public IInventories Slots { get; }

        // PORTED_RVA: 0x5b873ac
        public IInventories Inventories { get; }

        // PORTED_RVA: 0x5b873b4
        public IInventories DragBoxInventories { get; }

        // PORTED_RVA: 0x5b873bc
        public LimitedResource Fuel { get; }

        // PORTED_RVA: 0x5b873c4
        public int FuelMin => TransportDescription.RideFuelMin;

        // PORTED_RVA: 0x5b873e8
        public TransportDescription TransportDescription { get; }

        // PORTED_RVA: 0x5b873f0
        // PORTED_RVA: 0x5b87404
        public ValueTuple<LocationTransportDescription, string>? SpawnDescription { get; private set; }

        // PORTED_RVA: 0x5b87428
        public SurfaceDescription SurfaceDescription => _surfaceModifiersApplicator.SurfaceDescription;

        // PORTED_RVA: 0x5b87440
        public IInventoryCell FuelCell => Slots.InventoryParts[0].Cells[1];

        // PORTED_RVA: 0x5b875a4
        // PORTED_RVA: 0x5b875ac
        public IInventoryCell SelectedDragBoxCell { get; private set; }

        // PORTED_RVA: 0x5b875bc
        // PORTED_RVA: 0x5b875c4
        public CharacterModel Driver { get; private set; }

        // PORTED_RVA: 0x5b875d4
        // PORTED_RVA: 0x5b875dc
        public string PaintPattern { get; private set; }

        // PORTED_RVA: 0x5b875ec
        // PORTED_RVA: 0x5b875f4
        public PaintPatternDescription PaintPatternDescription { get; private set; }

        // PORTED_RVA: 0x5b87604
        public UnlockModel UnlockModel { get; }

        // PORTED_RVA: 0x5b8760c
        public Vector3Property PositionProperty { get; }

        // PORTED_RVA: 0x5b87614
        public ActualProperty<Vector3> UsePoint { get; }

        // PORTED_RVA: 0x5b8761c
        // PORTED_RVA: 0x5b8762c
        public Vector3 Velocity { get; private set; }

        // PORTED_RVA: 0x5b8763c
        // PORTED_RVA: 0x5b87644
        public float Speed { get; private set; }

        // PORTED_RVA: 0x5b8764c
        // PORTED_RVA: 0x5b87654
        public float ForwardSpeed { get; private set; }

        // PORTED_RVA: 0x5b8765c
        public IResource Health { get; }

        // PORTED_RVA: 0x5b87664
        public LimitedResource Dirt => _dirt;

        // PORTED_RVA: 0x5b8766c
        public new Quaternion Rotation => Quaternion.Euler(RotationProperty.Value);

        // PORTED_RVA: 0x5b876cc
        // PORTED_RVA: 0x5b876d4
        public ITransportDynamicParameters DynamicParameters { get; private set; }

        // PORTED_RVA: 0x5b876e4
        public float DriveSpeedNormalized => DriveMagnitude / (float)_forwardSpeedResource.GetAmount();

        // PORTED_RVA: 0x5b878e8
        // PORTED_RVA: 0x5b878f0
        public float InputTorque { get; private set; }

        // PORTED_RVA: 0x5b878f8
        // PORTED_RVA: 0x5b87900
        public float InputSteer { get; private set; }

        // PORTED_RVA: 0x5b87908
        public AnimationCurve TorqueFromSpeed { get; }

        // PORTED_RVA: 0x5b87910
        // PORTED_RVA: 0x5b87918
        public TransportUsePointModel TransportDragBoxModel { get; set; }

        // PORTED_RVA: 0x5b87928
        // PORTED_RVA: 0x5b87930
        public bool IsSpawnedOnLocation { get; set; }

        // PORTED_RVA: 0x5b87938
        public float DirtMaximum => _cachedMaxDirt;

        // PORTED_RVA: 0x5b87940
        public override Vector3 Position => PositionProperty.Value;

        // PORTED_RVA: 0x5b8795c
        public Vector3Property RotationProperty { get; }

        // PORTED_RVA: 0x5b87964
        public int TransportLevelIndex => _transportExperience.CurrentLevelIndex;

        // PORTED_RVA: 0x5b87a08
        public Bounds Bounds => _bounds.Value;

        // PORTED_RVA: 0x5b87a4c
        public PlayerPerks.PlayerPerks Perks { get; }

        // PORTED_RVA: 0x5b877a8
        public float DriveMagnitude
        {
            get
            {
                float value = Velocity.magnitude * Vector3.Dot(Velocity, Rotation * Vector3.forward);
                return Mathf.Abs(value) < 0.001f ? 0f : value;
            }
        }

        public double FuelCached
        {
            // PORTED_RVA: 0x5b87a54
            get => _fuelCached;
            // PORTED_RVA: 0x5b868e0
            set
            {
                _fuelCached = Math.Max(0.0, value);
                double current = Fuel.GetAmount();
                double diff = current - _fuelCached;
                if (diff == 0.0 || double.IsNaN(diff))
                {
                    return;
                }
                if (Math.Abs(diff) < TransportDescription.FuelSyncDelta
                    && _fuelCached != Fuel.Maximum
                    && _fuelCached != 0.0
                    && _fuelCached != FuelMin)
                {
                    return;
                }
                Fuel.SetAmount(_fuelCached);
            }
        }

        // PORTED_RVA: 0x5b81248
        public TransportModel(string id, EntityContext context, TransportDescription description, IDictionary<string, object> initNode, Vector3? overridenPosition = default, Vector3? overridenRotation = default, bool playerTransport = false)
            : base(id, context, context.References.LocationObjectDescriptions[id], initNode)
        {
            TransportDescription = description;
            _isPlayerTransport = playerTransport;
            DynamicParameters = CreateDynamicParameters();
            PaintPattern = initNode.GetString("paint_pattern", description.DefaultPaintPattern);
            SetPaintPatternDescription(PaintPattern);
            Perks = AddProperty("perks", new PlayerPerks.PlayerPerks(Context.Player, References.Instance.TransportPerks[TransportDescription.Id], initNode.TryGetNode("perks"), GetTransportPerkRandomModel()));
            Resources = AddProperty("resources", new ResourceCollection(TransportDescription.Resources.Select(resourceDescription => resourceDescription.Value.BuildResource(this, initNode.TryGetNode("resources")))));
            PositionProperty = AddProperty("position", new Vector3Property(overridenPosition ?? initNode.GetVector3("position")));
            RotationProperty = AddProperty("rotation", new Vector3Property(overridenRotation ?? initNode.GetVector3("rotation")));
            UsePoint = AddProperty("use_point", new ActualProperty<Vector3>(Position));
            UnlockModel = AddProperty("unlock", new UnlockModel(Context, description.LockDescriptions, initNode.TryGetNode("unlock")));
            UnlockModel.OnChanged += UnlockModelOnOnChanged;
            _bounds = AddProperty("bounds", new BoundsProperty(default, true));
            _speed = AddProperty("speed", new Vector3Property(Vector3.zero));
            _angularVelocity = AddProperty("angular_velocity", new ActualProperty<float>(0f));
            Fuel = Resources.Get<LimitedResource>("motorcycle_fuel");
            _fuelCached = Fuel.GetAmount();
            Fuel.AmountChanged += FuelOnAmountChanged;
            Slots = AddProperty("slots", new Inventories(this, playerTransport, initNode.TryGetNode("slots")));
            Inventories = AddProperty("inventories", new Inventories(null, playerTransport, initNode.TryGetNode("inventories")));
            Inventories.InventoryChanged += OnInventoriesChanged;
            DragBoxInventories = AddProperty("drag_box_inventories", new Inventories(this, playerTransport, initNode.TryGetNode("drag_box_inventories")));
            if (Slots.CellsCount() == 0)
            {
                InventoryDescription slotsDescription = References.Instance.Inventories[TransportDescription.Slots];
                Slots.AddInventory(new Inventory(this, TransportDescription.Slots, 0, slotsDescription, playerTransport, new Dictionary<string, object>()));
                ModuleBox = CreateModuleBox(Slots);
                InventoryDescription inventoriesDescription = References.Instance.Inventories[TransportDescription.Inventories];
                Inventories.AddInventory(new Inventory(null, TransportDescription.Inventories, 0, inventoriesDescription, playerTransport, new Dictionary<string, object>()));
            }
            else
            {
                ModuleBox = CreateModuleBox(Slots);
            }
            if (DragBoxInventories.CellsCount() == 0 && !string.IsNullOrEmpty(TransportDescription.DragBoxInventories))
            {
                InventoryDescription dragBoxDescription = References.Instance.Inventories[TransportDescription.DragBoxInventories];
                DragBoxInventories.AddInventory(new Inventory(this, TransportDescription.DragBoxInventories, 0, dragBoxDescription, playerTransport, new Dictionary<string, object>()));
            }
            Health = Resources["health"];
            _dirt = (LimitedResource)Resources["dirt"];
            _dirt.AmountChanged += OnDirtAmountChanged;
            _dirt.BoostChanged += OnDirtMaxChange;
            FuelCell.StackAdded += FuelCellOnStackAdded;
            FuelCell.StackRemoved += FuelCellOnStackRemoved;
            ModuleBox.StackAdded += ModuleCellOnStackAdded;
            ModuleBox.StackRemoved += ModuleCellOnStackRemoved;
            DragBoxInventories.StackAdded += DragBoxCellOnStackAdded;
            DragBoxInventories.StackRemoved += DragBoxCellOnStackRemoved;
            Health.AmountChanged += OnHealthChanged;
            _transportExperience = Resources.Get<IExperienceResource>("experience");
            _transportExperience.LevelChanged += OnLevelChanged;
            if (!FuelCell.IsEmpty())
            {
                CreateFuelBehaviour(FuelCell.Stack);
            }
            TorqueFromSpeed = context.References.CurveReferences.GetByKey("BikeTorqueFromSpeed");
            _cachedDirt = (float)_dirt.GetAmount();
            _cachedMaxDirt = _dirt.Maximum;
            _forwardSpeedResource = Resources["forward_speed"];
            _surfaceModifiersApplicator = new SurfaceModifiersApplicator(context, this, Resources);
            TryInitLimitsReset();
        }

        // PORTED_RVA: 0x5b8822c
        private void TryInitLimitsReset()
        {
            string timerId = TransportDescription.LimitsResetGlobalTimerId;
            if (string.IsNullOrEmpty(timerId))
            {
                return;
            }
            if (!Context.GlobalTimersModelView.GlobalTimers.TryGetValue(timerId, out IGlobalTimer globalTimer))
            {
                return;
            }
            TimeSpan lastReset = TimeSpan.FromSeconds(Resources["last_location_reset_ts"].GetAmount());
            if (globalTimer.GetCompletionInfo(lastReset).Item1)
            {
                ResetExchangeLimits();
            }
            Context.GlobalTimersModelView.AddCompletionCallback(timerId, ResetExchangeLimits);
        }

        // PORTED_RVA: 0x5b88558
        private void ResetExchangeLimits()
        {
            foreach (string resourceId in TransportDescription.LimitsResetResources)
            {
                Resources[resourceId].SetAmount(0.0);
            }
            Resources["last_location_reset_ts"].SetAmount(Context.TsNow.Now);
        }

        // PORTED_RVA: 0x5b87a5c
        private ITransportDynamicParameters CreateDynamicParameters()
        {
            return TransportDescription.Type == "atv"
                ? (ITransportDynamicParameters)new AtvDynamicParameters()
                : new MotorcycleDynamicParameters();
        }

        // PORTED_RVA: 0x5b87c88
        private InventoryCellBox CreateModuleBox(IInventories source)
        {
            IInventoryCell[] cells = source.InventoryParts[0].Cells
                .Cast<TagInventoryCell>()
                .Where(n => n.Tag.EndsWith("_equip"))
                .ToArray();
            return new InventoryCellBox(cells);
        }

        // PORTED_RVA: 0x5b87b14
        private void SetPaintPatternDescription(string paintPatternId)
        {
            if (TransportDescription.PaintPatterns.TryGetValue(paintPatternId, out PaintPatternDescription description))
            {
                PaintPatternDescription = description;
            }
            else
            {
                PaintPatternDescription = TransportDescription.PaintPatterns[TransportDescription.DefaultPaintPattern];
            }
        }

        // PORTED_RVA: 0x5b87bd4
        private IRandomModel GetTransportPerkRandomModel()
        {
            string perkRandomId = Context.References.TransportPerks[TransportDescription.Id].PerkRandomId;
            return Context.Player.RandomModels[perkRandomId];
        }

        // PORTED_RVA: 0x5b88914
        private void FuelOnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            _fuelCached = newvalue;
            if (newvalue > 0.0 || oldvalue <= 0.0 || !TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "value_2", (TransportLevelIndex + 1).ToString() }
            };
            Context.AnalyticsManager.CustomTrack(
                true,
                true,
                TransportDescription.AnalyticsId,
                "gasoline_ended",
                GetPointOfInterestId(),
                1,
                Context.BattleContext.LocationsManager.GetCurrentLocationId(),
                fields);
        }

        // PORTED_RVA: 0x5b88c90
        private void OnDirtMaxChange(IResource resource, double oldvalue, double newvalue)
        {
            _cachedMaxDirt = _dirt.Maximum;
        }

        // PORTED_RVA: 0x5b88cb8
        private void OnDirtAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            _cachedDirt = (float)newvalue;
        }

        // PORTED_RVA: 0x5b88cc4
        public void RestoreDynamicResources()
        {
            if (_areDynamicResourcesAlreadyRestored)
            {
                return;
            }
            foreach (DynamicResource dynamicResource in Resources.Values.OfType<DynamicResource>())
            {
                dynamicResource.RestoreModifiers();
            }
            _areDynamicResourcesAlreadyRestored = true;
        }

        // PORTED_RVA: 0x5b89020
        public void HitTransport(double damageForTransport, ILocationObject damageDealer, string dealerLabel = default)
        {
            double health = Health.GetAmount();
            double actualDamage = Math.Min(damageForTransport, health);
            Health.SetAmount(health - actualDamage);
            TryTrackPlayerTransportDamageGet(actualDamage);
            TryToSendDamageAnalytics(actualDamage, damageDealer, dealerLabel);
        }

        // PORTED_RVA: 0x5b892d4
        private void TryToSendDamageAnalytics(double damage, ILocationObject damageDealer, string dealerLabel = default)
        {
            if (damage <= 0.0 || !TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            string label;
            if (damageDealer is CharacterModel character)
            {
                label = character.AvatarDescription.Id;
            }
            else
            {
                label = damageDealer?.LocationObjectId ?? dealerLabel ?? string.Empty;
            }
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "value_2", (TransportLevelIndex + 1).ToString() }
            };
            Context.AnalyticsManager.CustomTrack(
                true,
                true,
                TransportDescription.AnalyticsId,
                "get_damage",
                label,
                (int)damage,
                Context.BattleContext.LocationsManager.GetCurrentLocationId(),
                fields);
        }

        // PORTED_RVA: 0x5b891ac
        private void TryTrackPlayerTransportDamageGet(double damage)
        {
            if (damage <= 0.0 || Driver == null)
            {
                return;
            }
            Player player = Context.Player;
            if (player == null || player.Character == null)
            {
                return;
            }
            if (Driver.Id != Context.Player.Character.Id)
            {
                return;
            }
            if (!IsAtvOrRentAtv(this))
            {
                return;
            }
            int roundedDamage = Mathf.RoundToInt((float)damage);
            if (roundedDamage < 1)
            {
                return;
            }
            Context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("damage_get", roundedDamage, string.Empty);
        }

        // PORTED_RVA: 0x5b895f4
        private void OnLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            if (!TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "value_2", (TransportLevelIndex + 1).ToString() }
            };
            Context.AnalyticsManager.CustomTrack(
                true,
                true,
                TransportDescription.AnalyticsId,
                "lvl_up",
                string.Empty,
                1,
                Context.BattleContext.LocationsManager.GetCurrentLocationId(),
                fields);
        }

        // PORTED_RVA: 0x5b89764
        public void ChangeArmorDurability(int diffAmount)
        {
            IInventoryCell[] cells = ModuleBox.Cells;
            for (int i = 0; i < cells.Length; i++)
            {
                IInventoryCell cell = cells[i];
                if (cell.Stack is IDurabilityInventoryStack durabilityStack && durabilityStack.GetDescription().Tags.Contains("armor"))
                {
                    durabilityStack.ChangeDurability(diffAmount);
                    if (durabilityStack.Durability < 1)
                    {
                        cell.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5b89a68
        public void ChangeUpgradeModuleStackDurability(int value, IDurabilityInventoryStack stack)
        {
            stack.ChangeDurability(value);
            if (stack.Durability < 1 && ModuleBox.TryGetCell(stack, out IInventoryCell cell))
            {
                cell.Clear();
            }
        }

        // PORTED_RVA: 0x5b89c18
        public bool HasFuel()
        {
            return _fuelCached > 0.0 && Fuel.GetAmount() > 0.0;
        }

        // PORTED_RVA: 0x5b89c5c
        public void StoreFuelResource()
        {
            Fuel.SetAmount(_fuelCached);
            _dirt.SetAmount(_cachedDirt);
        }

        // PORTED_RVA: 0x5b89cc8
        public void SetDriver(CharacterModel driver)
        {
            if (driver == null)
            {
                return;
            }
            Driver = driver;
            driver.SetTransport(this);
        }

        // PORTED_RVA: 0x5b89d04
        public bool IsBroken()
        {
            return Health.GetAmount() <= Resources["hp_broken_limit"].GetAmount();
        }

        // PORTED_RVA: 0x5b89eb4
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            SendAnalyticsOnHealthChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x5b89eb8
        private void SendAnalyticsOnHealthChanged(double oldValue, double newValue)
        {
            if (!TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            double brokenLimit = Resources["hp_broken_limit"].GetAmount();
            if (oldValue <= brokenLimit || newValue > brokenLimit)
            {
                return;
            }
            string poiId = GetPointOfInterestId();
            IExperienceResource exp = Resources.Get<IExperienceResource>("experience");
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "value_2", (exp.CurrentLevelIndex + 1).ToString() }
            };
            Context.AnalyticsManager.CustomTrack(
                true,
                true,
                TransportDescription.AnalyticsId,
                "break",
                poiId,
                1,
                Context.BattleContext.LocationsManager.GetCurrentLocationId(),
                fields);
        }

        // PORTED_RVA: 0x5b89524
        private static bool IsAtvOrRentAtv(TransportModel transportModel)
        {
            return transportModel.TransportDescription.Type == "atv"
                || transportModel.LocationObjectId == "atv"
                || transportModel.LocationObjectId == "rent_atv"
                || transportModel.Id == "atv"
                || transportModel.Id == "rent_atv";
        }

        // PORTED_RVA: 0x5b88aa8
        private string GetPointOfInterestId()
        {
            GameSceneManager sceneManager = Context.BattleContext.ManagerModelView.ViewContext.GameSceneManager;
            if (sceneManager.CurrentScene?.SceneController is BattleController battleController
                && battleController.LocationController.PointsOfInterestsController.AlreadyIntersectedPointsOfInterests.Count != 0)
            {
                return battleController.LocationController.PointsOfInterestsController.AlreadyIntersectedPointsOfInterests.First();
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5b8a260
        public void ResetDriver()
        {
            if (Driver == null)
            {
                return;
            }
            Driver.SetTransport(null);
            Driver = null;
        }

        // PORTED_RVA: 0x5b8a298
        public void SetVelocity(Vector3 velocity, float forwardSpeed)
        {
            Velocity = velocity;
            _speed.Value = velocity;
            ForwardSpeed = forwardSpeed;
            Speed = Velocity.magnitude;
        }

        // PORTED_RVA: 0x5b8a34c
        public void SetRotation(Quaternion rotation)
        {
            RotationProperty.Value = rotation.eulerAngles;
        }

        // PORTED_RVA: 0x5b8a3ac
        public void SetPosition(Vector3 position)
        {
            PositionProperty.Value = position;
            OnPositionChanged?.Invoke(position);
        }

        // PORTED_RVA: 0x5b8a420
        public void SetSpawnDescription(ValueTuple<LocationTransportDescription, string> spawnDescription)
        {
            SpawnDescription = spawnDescription;
        }

        // PORTED_RVA: 0x5b8a4b0
        public void SetBounds(Bounds bounds)
        {
            _bounds.Value = bounds;
        }

        // PORTED_RVA: 0x5b8a4f4
        private void OnInventoriesChanged(IInventories inventories)
        {
            MarkChanged();
            SendTriggerEvent();
        }

        // PORTED_RVA: 0x5b8a744
        private void UnlockModelOnOnChanged(bool state)
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5b8a74c
        private bool AvailableRide()
        {
            return Fuel.GetAmount() >= FuelMin;
        }

        // PORTED_RVA: 0x5b8a798
        public void Ride()
        {
            if (!AvailableRide())
            {
                return;
            }
            TransportDescription.RideReward.Award(Context.Player, Context.Arguments);
            SetCurrentPlayerTransport();
        }

        // PORTED_RVA: 0x5b8ace8
        public bool ComeWithTransport()
        {
            return TransportDescription.ComeWithTransportRequirement.Check(Context.Player);
        }

        // PORTED_RVA: 0x5b8adac
        public void SetDirt(float dirt)
        {
            _cachedDirt = Mathf.Min(dirt, _cachedMaxDirt);
        }

        // PORTED_RVA: 0x5b8adc0
        public float GetDirt()
        {
            return _cachedDirt;
        }

        // PORTED_RVA: 0x5b8adc8
        public void Reset()
        {
            TransportDescription.ResetRideReward.Award(this);
            ResetCurrentPlayerTransport();
        }

        // PORTED_RVA: 0x5b8afd8
        public void ChangePaintPattern(Player player, string paintId)
        {
            PaintPatternDescription patternDescription = TransportDescription.PaintPatterns[paintId];
            BoolFlag flag = player.BoolFlags[patternDescription.RepaintFlag];
            if (!flag.IsActive)
            {
                if (!patternDescription.Price.Check(player, null, 1))
                {
                    return;
                }
                patternDescription.Price.Pay(player, null, 1);
                flag.SetActive(true);
            }
            Paint(paintId);
        }

        // PORTED_RVA: 0x5b8b1b8
        public void Paint(string paintId)
        {
            string oldPaint = PaintPattern;
            PaintPattern = paintId;
            SetPaintPatternDescription(PaintPattern);
            RemovePlayerPrefsKey(PaintPattern);
            MarkChanged();
            CallPaintChanged(oldPaint, paintId);
            PaintPatternView view = Context.References.TransportViews[TransportDescription.Id].PaintPatternViews[paintId];
            if (Context.Player.Transport.Get<TransportModel>("motorcycle") == this)
            {
                Context.AnalyticsManager.SendSkinsUse("chopper", paintId, view.RareNumber.ToString());
            }
            else if (TransportDescription.Type == "atv")
            {
                Context.AnalyticsManager.SendSkinsUse("atv", paintId, view.RareNumber.ToString());
            }
        }

        // PORTED_RVA: 0x5b8b3d8
        private void RemovePlayerPrefsKey(string paintId)
        {
            string key = TransportDescription.PaintPatterns[paintId].PlayerPrefsFreeKey;
            if (!string.IsNullOrEmpty(key) && LdoePlayerPrefs.HasKey(key))
            {
                LdoePlayerPrefs.DeleteKey(key);
            }
        }

        // PORTED_RVA: 0x5b8b4ac
        private void CallPaintChanged(string oldPaint, string newPaint)
        {
            OnPaintChanged?.Invoke(this, oldPaint, newPaint);
        }

        // PORTED_RVA: 0x5b8b4d8
        private void FuelCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            _fuelBehaviour = null;
        }

        // PORTED_RVA: 0x5b8b4ec
        private void FuelCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            CreateFuelBehaviour(stack);
        }

        // PORTED_RVA: 0x5b87f18
        private void CreateFuelBehaviour(IInventoryStack stack)
        {
            if (!TransportDescription.FuelBehaviors.ContainsKey(stack.Id))
            {
                return;
            }
            IDictionary<string, object> node = TransportDescription.FuelBehaviors.GetNode(stack.Id);
            _fuelBehaviour = FactoryManager.Factory.Build<IFuelBehaviour>(node.GetString("type", string.Empty), node, stack);
        }

        // PORTED_RVA: 0x5b8b4f4
        public void ResetPosition(Vector3 position, float rotation)
        {
            PositionProperty.Value = position;
            RotationProperty.Value = new Vector3(0f, rotation, 0f);
            OnPositionReset?.Invoke(position, rotation);
        }

        // PORTED_RVA: 0x5b8b590
        public bool CheckAvailableToFuel(Player selfPlayer, TransportModel transportModel)
        {
            return _fuelBehaviour != null && _fuelBehaviour.Check(selfPlayer, transportModel, 1, null);
        }

        // PORTED_RVA: 0x5b8b660
        public bool IsAddFuelBehaviour()
        {
            return _fuelBehaviour is AddFuelBehaviour;
        }

        // PORTED_RVA: 0x5b8b6dc
        public void SetRotation(Vector3 transformEulerAngles)
        {
            RotationProperty.Value = transformEulerAngles;
            OnRotationChanged?.Invoke(transformEulerAngles);
        }

        // PORTED_RVA: 0x5b8b750
        public void SetControls(float inputTorque, float inputSteer)
        {
            InputTorque = inputTorque;
            InputSteer = inputSteer;
        }

        // PORTED_RVA: 0x5b8b75c
        public void SetAngularVelocity(float velocity)
        {
            _angularVelocity.Value = velocity;
        }

        // PORTED_RVA: 0x5b8b778
        private void ModuleCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            InstallUpgradeModuleVisualElements(stack);
            UpdateSurfaceModifiers();
            SendTriggerEvent();
        }

        // PORTED_RVA: 0x5b8b8a8
        private void ModuleCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            RemoveUpgradeModuleVisualElements(stack);
            UpdateSurfaceModifiers();
            SendTriggerEvent();
            SendAnalyticsOnModuleRemoved(stack);
        }

        // PORTED_RVA: 0x5b8b9d8
        private void SendAnalyticsOnModuleRemoved(IInventoryStack stack)
        {
            if (!TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            int level = TransportLevelIndex + 1;
            bool hasDurability = stack is IDurabilityInventoryStack durabilityStack && durabilityStack.Durability > 0;
            if (TransportDescription.Type == "atv")
            {
                Context.AnalyticsManager.SendAtvTrack(
                    "take_off_atv_equip",
                    stack.Id,
                    hasDurability ? 1 : 0,
                    Context.LocationsManager.GetCurrentLocationId(),
                    level);
            }
            else
            {
                Dictionary<string, object> fields = new Dictionary<string, object>
                {
                    { "value_2", level.ToString() }
                };
                Context.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    TransportDescription.AnalyticsId,
                    "take_off_chopper_equip",
                    stack.Id,
                    hasDurability ? 1 : 0,
                    Context.BattleContext.LocationsManager.GetCurrentLocationId(),
                    fields);
            }
        }

        // PORTED_RVA: 0x5b8bd50
        private void DragBoxCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            SendTriggerEvent();
        }

        // PORTED_RVA: 0x5b8bd54
        private void DragBoxCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            SendTriggerEvent();
        }

        // PORTED_RVA: 0x5b8a510
        private void SendTriggerEvent()
        {
            HashSet<string> dragBoxIds = GetDragBoxStackIds();
            HashSet<string> moduleIds = ModuleBox.Ids;
            HashSet<string> inventoryIds = Inventories.Stacks.Select(stack => stack.Id).ToHashSet();
            Context.ModelView.GameEventsManager.TriggerEvent(new TransportInventoryEventData(Id, dragBoxIds, moduleIds, inventoryIds));
        }

        // PORTED_RVA: 0x5b8bd58
        private HashSet<string> GetDragBoxStackIds()
        {
            return DragBoxInventories.Cells.Where(n => n.Stack != null).Select(n => n.Stack.Id).ToHashSet();
        }

        // PORTED_RVA: 0x5b8bfbc
        public void UpdateSurface(IRoadsController roadsController)
        {
            _surfaceModifiersApplicator.UpdateSurface(roadsController);
        }

        // PORTED_RVA: 0x5b8bfd4
        public void UpdateSurfaceByPositions(IRoadsController roadsController, IEnumerable<Vector3> positions)
        {
            _surfaceModifiersApplicator.UpdateSurfaceByPositions(roadsController, positions);
        }

        // PORTED_RVA: 0x5b8b890
        private void UpdateSurfaceModifiers()
        {
            _surfaceModifiersApplicator.UpdateSurfaceModifiers();
        }

        // PORTED_RVA: 0x5b8bfec
        public void UseFuel(Player selfPlayer, TransportModel transportModel)
        {
            if (_fuelBehaviour == null)
            {
                return;
            }
            Fuel.SetAmount(_fuelCached);
            _fuelBehaviour.Use(selfPlayer, transportModel, 1, null);
            _fuelCached = Fuel.GetAmount();
            _cachedDirt = (float)_dirt.GetAmount();
        }

        // PORTED_RVA: 0x5b8c120
        public void SetSelectedDragBoxCell(IInventoryCell cell)
        {
            SelectedDragBoxCell = cell;
        }

        // PORTED_RVA: 0x5b8c130
        public void ClearSelectedDragBoxCell()
        {
            SelectedDragBoxCell = null;
        }

        // PORTED_RVA: 0x5b8c144
        public bool HasFreeDragBoxSlot()
        {
            return DragBoxInventories.FreeCellsCount() > 0;
        }

        // PORTED_RVA: 0x5b8c1f4
        public bool CanPlaceCarriedDragBox(IInventoryStack stack)
        {
            return DragBoxInventories.CanPlace(stack);
        }

        // PORTED_RVA: 0x5b8c2a0
        public Vector3 GetClosestPointToFollow(Vector3 npcPosition)
        {
            if (!TransportDescription.UseExtents)
            {
                return Driver != null ? Driver.Position : Vector3.zero;
            }
            Quaternion rotation = Rotation;
            Vector3 localDir = Quaternion.Inverse(rotation) * (npcPosition - Position);
            float mag = localDir.magnitude;
            Vector3 dir = mag >= 0.001f ? localDir / mag : Vector3.forward;
            float tx = dir.x == 0f ? float.MaxValue : TransportDescription.Extents.x / Mathf.Abs(dir.x);
            float tz = dir.z == 0f ? float.MaxValue : TransportDescription.Extents.z / Mathf.Abs(dir.z);
            float t = Mathf.Min(tx, tz);
            return Position + rotation * (dir * t);
        }

        // PORTED_RVA: 0x5b8c520
        public bool IsTransportInAoEAttack(Vector3 aoeCenter, float sqrRadius)
        {
            if (Driver == null)
            {
                return false;
            }
            if (!TransportDescription.UseExtents)
            {
                return (Driver.Position - aoeCenter).sqrMagnitude <= sqrRadius;
            }
            Vector3 localPos = Quaternion.Inverse(Rotation) * (aoeCenter - Position);
            float clampedX = Mathf.Clamp(localPos.x, -TransportDescription.Extents.x, TransportDescription.Extents.x);
            float clampedZ = Mathf.Clamp(localPos.z, -TransportDescription.Extents.z, TransportDescription.Extents.z);
            float dx = localPos.x - clampedX;
            float dz = localPos.z - clampedZ;
            float sqrDist = localPos.y * localPos.y + dx * dx + dz * dz;
            return sqrDist <= sqrRadius;
        }

        // PORTED_RVA: 0x5b8c678
        public void ExhaustShot()
        {
            OnExhaustShot?.Invoke();
        }

        // PORTED_RVA: 0x5b8c694
        public bool CheckToSelect(BattleContext context, ILocationObject owner)
        {
            return ProcessCheckers(context, owner, context.References.LocationObjectDescriptions[LocationObjectId].UseSelectCheckers);
        }

        // PORTED_RVA: 0x5b8c71c
        private bool ProcessCheckers(BattleContext context, ILocationObject owner, List<string> checkerIds)
        {
            Descriptions<ILocationObjectChecker> checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in checkerIds)
            {
                if (!checkers[checkerId].Check(context, owner, this, EmptyReasoner.Default))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5b8b7a8
        private void InstallUpgradeModuleVisualElements(IInventoryStack stack)
        {
            if (stack?.GetDescription() is IVisualizablePlaceholderAssignableInventoryStackDescription description)
            {
                UpgradeModuleVisualElementInstalled?.Invoke(description);
            }
        }

        // PORTED_RVA: 0x5b8b8f0
        private void RemoveUpgradeModuleVisualElements(IInventoryStack stack)
        {
            if (stack?.GetDescription() is IVisualizablePlaceholderAssignableInventoryStackDescription description)
            {
                UpgradeModuleVisualElementRemoved?.Invoke(description);
            }
        }

        // PORTED_RVA: 0x5b8a8a4
        private void SetCurrentPlayerTransport()
        {
            if (!_isPlayerTransport)
            {
                return;
            }
            foreach (TransportModel transport in Context.Player.Transport.GetAllTransport())
            {
                if (transport.Resources.TryGetValue("motorcycle_ride", out IResource resource))
                {
                    resource.SetAmount(transport.Id == Id ? 1.0 : 0.0);
                }
            }
        }

        // PORTED_RVA: 0x5b8ae84
        private void ResetCurrentPlayerTransport()
        {
            if (!_isPlayerTransport)
            {
                return;
            }
            if (Resources.TryGetValue("motorcycle_ride", out IResource resource))
            {
                resource.SetAmount(0.0);
            }
        }

        // PORTED_RVA: 0x5b8c990
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("unlock", UnlockModel);
            writer.NextValue();
            writer.WriteKeyValue("id", Id);
            writer.NextValue();
            writer.WriteKeyValue("perks", Perks);
            writer.NextValue();
            writer.WriteKeyValue("paint_pattern", PaintPattern);
            writer.NextValue();
            writer.WriteKeyValue("resources", Resources);
            writer.NextValue();
            writer.WriteKeyValue("slots", Slots);
            writer.NextValue();
            writer.WriteKeyValue("inventories", Inventories);
            writer.NextValue();
            writer.WriteKeyValue("drag_box_inventories", DragBoxInventories);
            writer.NextValue();
            writer.WriteKeyValue("position", PositionProperty);
            writer.NextValue();
            writer.WriteKeyValue("rotation", RotationProperty);
            writer.WriteDictionaryEnd();
        }
    }
}
