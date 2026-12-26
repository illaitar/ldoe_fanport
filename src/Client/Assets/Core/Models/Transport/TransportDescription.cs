// PORTED_CLASS: Assets.Core.Models.Transport.TransportDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Unlock;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Transport
{
    public class TransportDescription : TypedDescription
    {
        private readonly IntPrivate _rideFuelMin;
        private readonly DoublePrivate _rideSpeed;

        // PORTED_RVA: 0x5b8571c
        public string Slots { get; }

        // PORTED_RVA: 0x5b85724
        public string Inventories { get; }

        // PORTED_RVA: 0x5b8572c
        public string DefaultPaintPattern { get; }

        // PORTED_RVA: 0x5b85734
        public float FuelSyncDelta { get; }

        // PORTED_RVA: 0x5b8573c
        public float DefaultDirtPerSecond { get; }

        // PORTED_RVA: 0x5b85744
        public IRequirement AvailableRequirement { get; }

        // PORTED_RVA: 0x5b8574c
        public IRequirement ComeWithTransportRequirement { get; }

        // PORTED_RVA: 0x5b85754
        public IReward RideReward { get; }

        // PORTED_RVA: 0x5b8575c
        public IReward ResetRideReward { get; }

        // PORTED_RVA: 0x5b85764
        public IAmount SecondsPerFuel { get; }

        // PORTED_RVA: 0x5b8576c
        public IRequirement MinFuelRequired { get; }

        // PORTED_RVA: 0x5b85774
        public IDictionary<string, object> FuelBehaviors { get; }

        // PORTED_RVA: 0x5b8577c
        public List<LockDescriptionBase> LockDescriptions { get; }

        // PORTED_RVA: 0x5b85784
        public List<string> IncomingResolvers { get; }

        // PORTED_RVA: 0x5b8578c
        public Descriptions<IResourceDescription> Resources { get; }

        // PORTED_RVA: 0x5b85794
        public Dictionary<string, PaintPatternDescription> PaintPatterns { get; }

        // PORTED_RVA: 0x5b8579c
        public int RideFuelMin => _rideFuelMin.GetValue();

        // PORTED_RVA: 0x5b857b4
        public float RideSpeed => (float)_rideSpeed.GetValue();

        // PORTED_RVA: 0x5b857d8
        public bool PlaceToGarage { get; }

        // PORTED_RVA: 0x5b857e0
        public bool HeavyTransport { get; }

        // PORTED_RVA: 0x5b857e8
        public float ArriveOffset { get; }

        // PORTED_RVA: 0x5b857f0
        public float ArriveDriverOffset { get; }

        // PORTED_RVA: 0x5b857f8
        public string AnalyticsId { get; }

        // PORTED_RVA: 0x5b85800
        public float ArrowTutorialOffset { get; }

        // PORTED_RVA: 0x5b85808
        public bool SendAdditionalAnalytics { get; }

        // PORTED_RVA: 0x5b85810
        public string LimitsResetGlobalTimerId { get; }

        // PORTED_RVA: 0x5b85818
        public List<string> LimitsResetResources { get; }

        // PORTED_RVA: 0x5b85820
        public string DragBoxInventories { get; }

        // PORTED_RVA: 0x5b85828
        public string DragBoxSlotLocationObjectId { get; }

        // PORTED_RVA: 0x5b85830
        public string AlternativeGetOnPointLocationObjectId { get; }

        // PORTED_RVA: 0x5b85838
        public string InventoriesLocationObjectId { get; }

        // PORTED_RVA: 0x5b85840
        public bool UseExtents { get; }

        // PORTED_RVA: 0x5b85848
        public Vector3 Extents { get; }

        // PORTED_RVA: 0x5b85854
        public TransportDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AvailableRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("available_requirement"));
            ComeWithTransportRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("come_with_transport_requirement"));
            MinFuelRequired = BuildTypedDescription<IRequirement>(descrNode.GetNode("min_fuel_required"));
            RideReward = BuildTypedDescription<IReward>(descrNode.GetNode("ride_reward"));
            ResetRideReward = BuildTypedDescription<IReward>(descrNode.GetNode("reset_ride_reward"));

            LockDescriptions = new List<LockDescriptionBase>();
            foreach (IDictionary<string, object> lockNode in descrNode.GetNodeList("lock_descriptions"))
            {
                LockDescriptions.Add(FactoryManager.Factory.Build<LockDescriptionBase>(lockNode.GetString("type", string.Empty), lockNode));
            }

            Slots = descrNode.GetString("slots", string.Empty);
            Inventories = descrNode.GetString("inventories", string.Empty);
            DefaultPaintPattern = descrNode.GetString("default_paint_pattern", string.Empty);
            Resources = CreateTypedDescriptions<IResourceDescription>(descrNode.GetNode("resources"));
            PaintPatterns = BuildDictionaryDescription<PaintPatternDescription>(descrNode.GetNode("paint_patterns"));
            SecondsPerFuel = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("seconds_per_fuel", 0));
            _rideSpeed = new DoublePrivate(descrNode.GetDouble("ride_speed", 1.2));
            _rideFuelMin = new IntPrivate(descrNode.GetInt("ride_fuel_min", 0));
            FuelBehaviors = RawNodeDetacher.DetachRawNode(descrNode.GetNode("fuel_behaviors"));
            FuelSyncDelta = descrNode.GetFloat("fuel_sync_delta", 3f);
            IncomingResolvers = descrNode.GetStringList("incoming_resolvers");
            DefaultDirtPerSecond = descrNode.GetFloat("default_dirt_per_second", 0f);
            PlaceToGarage = descrNode.GetBool("place_to_garage", false);
            ArriveOffset = descrNode.GetFloat("arrive_offset", 0f);
            ArriveDriverOffset = descrNode.GetFloat("arrive_driver_offset", 0f);
            ArrowTutorialOffset = descrNode.GetFloat("arrow_tutorial_offset", 1f);
            HeavyTransport = descrNode.GetBool("heavy_transport", false);
            AnalyticsId = descrNode.GetString("analytics_id", string.Empty);
            SendAdditionalAnalytics = descrNode.GetBool("send_additional_analytics", false);
            LimitsResetGlobalTimerId = descrNode.GetString("limits_reset_global_timer_id", string.Empty);
            LimitsResetResources = descrNode.GetStringList("limits_reset_resources");
            DragBoxInventories = descrNode.GetString("drag_box_inventories", string.Empty);
            DragBoxSlotLocationObjectId = descrNode.GetString("drag_box_slot_location_object_id", "transport_drag_box");
            AlternativeGetOnPointLocationObjectId = descrNode.GetString("alternative_get_on_point_location_object_id", string.Empty);
            InventoriesLocationObjectId = descrNode.GetString("inventories_location_object_id", string.Empty);
            UseExtents = descrNode.GetBool("use_extents", false);
            Extents = descrNode.GetVector3("extents");
        }

        // PORTED_RVA: 0x5b865c8
        public void ConsumeFuel(TransportModel model, float deltaTime, float throttleNormalized)
        {
            double fuelPerSecond = (throttleNormalized > 0f
                ? model.Resources["forward_fuel_per_second"]
                : model.Resources["backward_fuel_per_second"]).GetAmount();
            double modifier = model.Resources["fuel_consumption_modifier"].GetAmount();
            model.FuelCached -= fuelPerSecond * deltaTime * modifier;
        }
    }
}
