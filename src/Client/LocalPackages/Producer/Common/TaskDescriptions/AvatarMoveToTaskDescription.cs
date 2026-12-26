// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarMoveToTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [DrivesAvatar(false)]
    [GraphKinds(ProducerGraphKind.Behavior, ProducerGraphKind.Quest)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Move To", "Уводит аватара в точку: к месту спавна, к заданной позиции или к игроку", 0.3f, 0.65f, 0.5f, true, true, 2)]
    [NodeHint("Идёт в {destination}")]
    [NodeSearchAliases("move", "движение", "home", "домой", "return", "возврат", "walk", "идти")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_move_to")]
    public class AvatarMoveToTaskDescription : ProducerTaskDescription
    {
        private readonly bool _hasTeleportPosition;

        [FlowOutput("Arrived", false)]
        public const string ArrivedPort = "arrived";

        [FlowOutput("Blocked", true)]
        public const string BlockedPort = "blocked";

        // PORTED_RVA: 0x44df0bc
        public static readonly FlowPort ArrivedFlowPort = new FlowPort("arrived");
        public static readonly FlowPort BlockedFlowPort = new FlowPort("blocked");

        // PORTED_RVA: 0x44de540
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44de54c
        [FieldLabel(null)]
        public AvatarDestination Destination { get; }

        // PORTED_RVA: 0x44de554
        [FieldLabel(null)]
        [ShowWhen("Destination", "position")]
        public Vector3 Position { get; }

        // PORTED_RVA: 0x44de560
        [ContentDropdown("poi_spawn_points")]
        [FieldLabel("POI")]
        [ShowWhen("Destination", "position")]
        public string PoiId { get; }

        // PORTED_RVA: 0x44de568
        [FieldLabel("Scatter Radius")]
        public ProducerInput<float> ScatterRadius { get; }

        // PORTED_RVA: 0x44de574
        [FieldLabel("Arrive Radius")]
        public ProducerInput<float> ArriveRadius { get; }

        // PORTED_RVA: 0x44de580
        [FieldLabel("Speed")]
        public ProducerInput<float> SpeedModifier { get; }

        // PORTED_RVA: 0x44de58c
        [FieldLabel("Clear Target")]
        public ProducerInput<bool> ClearTarget { get; }

        // PORTED_RVA: 0x44de598
        [FieldLabel("Teleport If Blocked")]
        public ProducerInput<bool> TeleportIfBlocked { get; }

        // PORTED_RVA: 0x44de5a4
        [FieldLabel("Teleport Before Move")]
        public ProducerInput<bool> TeleportBeforeMove { get; }

        // PORTED_RVA: 0x44de5b0
        [FieldLabel("Teleport Position")]
        public ProducerInput<Vector3> TeleportPosition { get; }

        // PORTED_RVA: 0x44de5c4
        public AvatarMoveToTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Destination = ParseEnumField(descrNode, "destination", "spawn_point", AvatarDestination.SpawnPoint);
            Position = ParseVector3Field(descrNode, "position", default);
            PoiId = descrNode.GetString("poi_id", string.Empty);
            ScatterRadius = FloatInput(descrNode, "scatter_radius", 0f);
            ArriveRadius = FloatInput(descrNode, "arrive_radius", 1.5f);
            SpeedModifier = FloatInput(descrNode, "speed_modifier", 1f);
            ClearTarget = BoolInput(descrNode, "clear_target", true);
            TeleportIfBlocked = BoolInput(descrNode, "teleport_if_blocked", false);
            TeleportBeforeMove = BoolInput(descrNode, "teleport_before_move", false);
            TeleportPosition = Input("teleport_position", ParseVector3Field(descrNode, "teleport_position", default));
            _hasTeleportPosition = descrNode.ContainsKey("teleport_position");
        }

        // PORTED_RVA: 0x44dea00
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (TeleportBeforeMove.FallbackValue && !_hasTeleportPosition && !context.HasRootInputBinding("teleport_position"))
            {
                context.ErrorAt("avatar-move-teleport-position", "teleport_position", "Teleport Before Move нужна точка телепортации");
            }

            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Move To нужен Tracking Key с именем аватара, которого он ведёт");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (ScatterRadius.FallbackValue < 0f && !context.HasRootInputBinding("scatter_radius"))
            {
                context.ErrorAt("avatar-move-scatter-radius", "scatter_radius", "Scatter Radius не может быть отрицательным: оставь 0, чтобы идти точно в точку");
            }

            if (ArriveRadius.FallbackValue <= 0f && !context.HasRootInputBinding("arrive_radius"))
            {
                context.ErrorAt("avatar-move-arrive-radius", "arrive_radius", "Arrive Radius должен быть больше нуля, иначе аватар никогда не считается пришедшим");
            }

            if (SpeedModifier.FallbackValue <= 0f && !context.HasRootInputBinding("speed_modifier"))
            {
                context.ErrorAt("avatar-move-speed", "speed_modifier", "Speed должен быть больше нуля");
            }
        }
    }
}
