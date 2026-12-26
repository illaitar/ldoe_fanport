// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SpawnAvatarTaskDescription
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Blackboard;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "spawn_avatar")]
    public class SpawnAvatarTaskDescription : ProducerTaskDescription, IProducerReferencingNode, IProducerSpawnPlanner
    {
        private const string CountKey = "count";
        private const string AvatarIdKey = "avatar_id";

        // PORTED_RVA: 0x461e61c
        [ContentDropdown("avatars")]
        [FieldLabel("Avatar")]
        public string AvatarId { get; }

        // PORTED_RVA: 0x461e624
        [FieldLabel(null)]
        public ProducerInput<int> Count { get; }

        // PORTED_RVA: 0x461e630
        [FieldLabel(null)]
        public SpawnType SpawnType { get; }

        // PORTED_RVA: 0x461e638
        [ContentDropdown("locations")]
        [FieldLabel(null)]
        [ShowWhen("SpawnType", new object[] { "zone" })]
        public string SpawnLocationId { get; }

        // PORTED_RVA: 0x461e640
        [DependentContentDropdown("SpawnLocationId", "locations", "spawn_zones")]
        [FieldLabel(null)]
        [ShowWhen("SpawnType", new object[] { "zone" })]
        public string SpawnZoneId { get; }

        // PORTED_RVA: 0x461e648
        [ContentDropdown("poi_spawn_points")]
        [FieldLabel("POI")]
        [ShowWhen("SpawnType", new object[] { "poi" })]
        public string PoiId { get; }

        // PORTED_RVA: 0x461e650
        [ShowWhen("SpawnType", new object[] { "global", "poi" })]
        public Vector3 SpawnPosition { get; }

        // PORTED_RVA: 0x461e65c
        [FieldLabel(null)]
        [ShowWhen("SpawnType", new object[] { "near_player" })]
        public float SpawnRadius { get; }

        // PORTED_RVA: 0x461e664
        [FieldLabel(null)]
        [ShowWhen("SpawnType", new object[] { "edge" })]
        public float SpawnBorder { get; }

        // PORTED_RVA: 0x461e66c
        [FieldLabel(null)]
        public bool WaitForDeath { get; }

        // PORTED_RVA: 0x461e674
        [FieldLabel("Required Deaths")]
        [ShowWhen("WaitForDeath", new object[] { true })]
        public ProducerInput<int> RequiredDeathCount { get; }

        // PORTED_RVA: 0x461e680
        [ContentDropdown("behaviours")]
        [FieldLabel(null)]
        public string Behaviour { get; }

        // PORTED_RVA: 0x461e688
        [ContentDropdown("location_objects")]
        [FieldLabel("Location Object")]
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x461e690
        [DefaultValue(true)]
        [FieldLabel("Random Rotation")]
        public bool RandomRotation { get; }

        // PORTED_RVA: 0x461e698
        [FieldLabel(null)]
        [HideWhen("RandomRotation", new object[] { true })]
        public float Rotation { get; }

        // PORTED_RVA: 0x461e6a0
        [FieldLabel(null)]
        public List<AvatarStateEntry> States { get; }

        // PORTED_RVA: 0x461e6a8
        [FieldLabel(null)]
        public List<AvatarStatEntry> Stats { get; }

        // PORTED_RVA: 0x461e6b0
        [FieldExclude]
        public IList<object> RewardsRaw { get; }

        // PORTED_RVA: 0x461e6b8
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x461e6c0
        [FieldLabel("Spawn As Dog")]
        public bool SpawnAsDog { get; }

        // PORTED_RVA: 0x461e6c8
        [FieldLabel("Tracking Key")]
        [TrackingKeySource]
        public string TrackingKey { get; }

        // PORTED_RVA: 0x461e6d0
        [FieldLabel("Spawn Group")]
        public string Group { get; }

        // PORTED_RVA: 0x461e6d8
        [ContentDropdown("producers", PreferredKind = "behavior")]
        [FieldLabel("Owner Producer")]
        public string ProducerId { get; }

        // PORTED_RVA: 0x461e6e0
        [FieldLabel("Cleanup On End")]
        public bool CleanupOnEnd { get; }

        // PORTED_RVA: 0x461e6e8
        [FieldLabel("Cleanup On Leave")]
        public bool CleanupOnLeave { get; }

        // PORTED_RVA: 0x461e6f0
        [FieldLabel("Deterministic Seed")]
        [FieldNoInput]
        public bool DeterministicSeed { get; }

        // PORTED_RVA: 0x461e6f8
        [FieldLabel("Link Producer Blackboard")]
        public bool LinkProducerBlackboard { get; }

        // PORTED_RVA: 0x461e700
        [FieldExclude]
        public List<BlackboardInjectionEntry> BlackboardInjections { get; }

        // PORTED_RVA: 0x461e708
        // PORTED_RVA: 0x462048c
        [FieldExclude]
        public IEnumerable<string> ReferencedProducerIds
        {
            get
            {
                yield return ProducerId;
            }
        }

        // PORTED_RVA: 0x461e7bc
        public SpawnAvatarTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            AvatarId = descrNode.GetString(AvatarIdKey, string.Empty);
            Count = IntInput(descrNode, CountKey, 1);
            SpawnType = ParseEnumField(descrNode, "spawn_type", "zone", SpawnType.Zone);
            SpawnLocationId = descrNode.GetString("spawn_location_id", string.Empty);
            SpawnZoneId = descrNode.GetString("spawn_zone_id", string.Empty);
            SpawnPosition = ParseVector3Field(descrNode, "spawn_position", default);
            PoiId = descrNode.GetString("poi_id", string.Empty);
            SpawnRadius = ParseFloatField(descrNode, "spawn_radius", 5f);
            SpawnBorder = ParseFloatField(descrNode, "spawn_border", 2f);
            WaitForDeath = ParseBoolField(descrNode, "wait_for_death", false);
            RequiredDeathCount = IntInput(descrNode, "required_death_count", 0);
            Behaviour = descrNode.GetString("behaviour", string.Empty);
            LocationObjectId = descrNode.GetString("location_object_id", string.Empty);
            Rotation = ParseFloatField(descrNode, "rotation", 0f);
            RandomRotation = ParseBoolField(descrNode, "random_rotation", Rotation == 0f && SpawnType != SpawnType.Poi);
            States = AvatarStateEntry.ParseList(descrNode, AddParseDiagnostic);
            Stats = AvatarStatEntry.ParseList(descrNode, AddParseDiagnostic);
            RewardsRaw = descrNode.GetObjectList("rewards");
            Rewards = RewardTaskDescription.BuildRewards(RewardsRaw, AddParseDiagnostic);
            SpawnAsDog = ParseBoolField(descrNode, "spawn_as_dog", false);
            TrackingKey = descrNode.GetString("tracking_key", string.Empty);
            Group = descrNode.GetString("group", string.Empty);
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            CleanupOnEnd = ParseBoolField(descrNode, "cleanup_on_end", false);
            CleanupOnLeave = ParseBoolField(descrNode, "cleanup_on_leave", false);
            DeterministicSeed = ParseBoolField(descrNode, "deterministic_seed", false);
            LinkProducerBlackboard = ParseBoolField(descrNode, "link_producer_blackboard", false);
            BlackboardInjections = new List<BlackboardInjectionEntry>();

            int index = 0;
            foreach (object item in descrNode.GetObjectList("blackboard"))
            {
                if (!(item is IDictionary<string, object> dict))
                {
                    AddParseDiagnostic(string.Format("{0}[{1}]", "blackboard", index), "Инъекция blackboard должна быть объектом");
                }
                else
                {
                    try
                    {
                        BlackboardInjections.Add(new BlackboardInjectionEntry(dict));
                    }
                    catch (Exception ex)
                    {
                        AddParseDiagnostic(string.Format("{0}[{1}]", "blackboard", index), "Некорректная инъекция blackboard: " + ex.Message);
                    }
                }

                index++;
            }
        }

        // PORTED_RVA: 0x461f45c
        // PORTED_RVA: 0x46201dc
        public IEnumerable<ProducerPlannedSpawn> GetPlannedSpawns()
        {
            string entityId = HasRootInputBinding(AvatarIdKey) ? null : AvatarId;
            yield return new ProducerPlannedSpawn(
                Id,
                Group,
                false,
                entityId,
                Count.FallbackValue,
                HasRootInputBinding(CountKey),
                CountKey);
        }

        // PORTED_RVA: 0x461f510
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(AvatarId) && !context.HasRootInputBinding(AvatarIdKey))
            {
                context.ErrorAt("spawn-avatar-id", AvatarIdKey, "Spawn Avatar нужен Avatar Id");
            }

            ProducerTrackingKeys.ValidateSource(context, "tracking_key", TrackingKey);

            if (SpawnType == SpawnType.PointOfInterest)
            {
                context.ErrorAt("spawn-avatar-spawn-type", "spawn_type", string.Format("Рантайм Spawn Avatar не поддерживает '{0}'", SpawnType.PointOfInterest));
            }

            ValidatePoiPlacement(context);
            ValidateRequiredDeathCount(context);
            ValidateOwnerProducer(context);
            ValidateBlackboardLink(context);
        }

        // PORTED_RVA: 0x461f818
        private void ValidatePoiPlacement(IProducerNodeValidationContext context)
        {
            if (SpawnType != SpawnType.Poi)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(PoiId))
            {
                context.ErrorAt("spawn-avatar-poi", "poi_id", "Spawn Avatar в режиме POI нужен POI, от которого считается позиция");
            }

            if (SpawnPosition.y != 0f && !context.HasRootInputBinding("spawn_position"))
            {
                context.WarningAt("spawn-avatar-poi-height", "spawn_position", "Высота позиции от POI не учитывается: аватар встаёт на землю");
            }
        }

        // PORTED_RVA: 0x461fa74
        private void ValidateRequiredDeathCount(IProducerNodeValidationContext context)
        {
            if (!WaitForDeath)
            {
                return;
            }

            if (context.HasRootInputBinding(CountKey) || context.HasRootInputBinding("required_death_count"))
            {
                return;
            }

            if (RequiredDeathCount.FallbackValue > 0 && RequiredDeathCount.FallbackValue > Count.FallbackValue)
            {
                context.ErrorAt("spawn-avatar-required-deaths", "required_death_count", "Required Deaths не может быть больше Count");
            }
        }

        // PORTED_RVA: 0x461fc3c
        private void ValidateOwnerProducer(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(ProducerId))
            {
                return;
            }

            if (!context.TryGetProducer(ProducerId, out IProducerDescription owner))
            {
                context.ErrorAt("owner-producer", "producer_id", "Продюсера-владельца '" + ProducerId + "' не существует");
                return;
            }

            if (ProducerGraphKinds.IsQuest(owner))
            {
                context.ErrorAt("owner-producer", "producer_id", "'" + ProducerId + "' - граф квеста: продюсером-владельцем он быть не может");
                return;
            }

            ProducerReferenceCycle.Report(context, ProducerId, "producer_id", "Владелец Spawn Avatar");
        }

        // PORTED_RVA: 0x461feb8
        private void ValidateBlackboardLink(IProducerNodeValidationContext context)
        {
            if (!LinkProducerBlackboard)
            {
                return;
            }

            if (context.Producer?.Blackboard != null && context.Producer.Blackboard.Count > 0)
            {
                return;
            }

            context.WarningAt("spawn-avatar-blackboard-link", "link_producer_blackboard", "Spawn Avatar связывает blackboard продюсера, но в этом продюсере не объявлено ни одного ключа");
        }
    }
}
