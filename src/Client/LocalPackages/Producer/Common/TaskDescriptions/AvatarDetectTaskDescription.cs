// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarDetectTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Detect", "Развилка: есть ли у аватара цель. С Lock Target сначала берёт лок таргет игрока не дальше Lose Radius. Держит текущую, пока та жива и не дальше Lose Radius, иначе ищет новую в Detect Radius и назначает аватару. Decide = Every Pulse — решает заново на каждом пульсе, Once — один раз, когда до неё дошёл поток, и дальше идёт цепочка", 0.3f, 0.65f, 0.55f, true, true, 2)]
    [NodeHint("Замечает в радиусе {detect_radius} м")]
    [NodeSearchAliases("detect", "sense", "детект", "заметить", "чуять", "target", "цель", "aggro", "агро", "threat", "угроза", "guard", "охрана", "watch", "leash", "поводок")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_detect")]
    public class AvatarDetectTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Found", false)]
        public const string FoundPort = "found";

        [FlowOutput("None", false)]
        public const string NonePort = "none";

        // PORTED_RVA: 0x44dcc34
        public static readonly FlowPort FoundFlowPort = new FlowPort("found");
        public static readonly FlowPort NoneFlowPort = new FlowPort("none");

        // PORTED_RVA: 0x44dbdb8
        [FieldLabel(null)]
        public AvatarDetectDecide Decide { get; }

        // PORTED_RVA: 0x44dbdc0
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44dbdcc
        [FieldLabel("Target Kind")]
        public AvatarDetectTargetKind TargetKind { get; }

        // PORTED_RVA: 0x44dbdd4
        [FieldLabel(null)]
        public AvatarDetectAround Around { get; }

        // PORTED_RVA: 0x44dbddc
        [FieldLabel("Detect Radius")]
        public ProducerInput<float> DetectRadius { get; }

        // PORTED_RVA: 0x44dbde8
        [FieldLabel("Lose Radius")]
        public ProducerInput<float> LoseRadius { get; }

        // PORTED_RVA: 0x44dbdf4
        [FieldLabel("View Angle")]
        [ShowWhen("Around", "self")]
        public ProducerInput<float> ViewAngle { get; }

        // PORTED_RVA: 0x44dbe00
        [FieldLabel("Hostile Only")]
        [ShowWhen("TargetKind", "character")]
        public ProducerInput<bool> HostileOnly { get; }

        // PORTED_RVA: 0x44dbe0c
        [FieldLabel("Lock Target")]
        [ShowWhen("TargetKind", "character")]
        public ProducerInput<bool> LockTarget { get; }

        // PORTED_RVA: 0x44dbe18
        [FieldLabel(null)]
        [HideWhen("TargetKind", "location_object")]
        public ProducerInput<bool> Retaliate { get; }

        // PORTED_RVA: 0x44dbe24
        [FieldLabel(null)]
        [ShowWhen("TargetKind", "character")]
        [StringList]
        public List<string> Tags { get; }

        // PORTED_RVA: 0x44dbe2c
        [ContentDropdownList("location_objects")]
        [FieldLabel("Object Ids")]
        [ShowWhen("TargetKind", "location_object")]
        public List<string> ObjectIds { get; }

        // PORTED_RVA: 0x44dc204
        public override bool IsPulseDecision => Decide == AvatarDetectDecide.EveryPulse;

        // PORTED_RVA: 0x44dbe34
        public AvatarDetectTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Decide = ParseEnumField(descrNode, "decide", "every_pulse", AvatarDetectDecide.EveryPulse);
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            TargetKind = ParseEnumField(descrNode, "target_kind", "player", AvatarDetectTargetKind.Player);
            Around = ParseEnumField(descrNode, "around", "self", AvatarDetectAround.Self);
            DetectRadius = FloatInput(descrNode, "detect_radius", 6f);
            LoseRadius = FloatInput(descrNode, "lose_radius", 0f);
            ViewAngle = FloatInput(descrNode, "view_angle", 0f);
            HostileOnly = BoolInput(descrNode, "hostile_only", false);
            Tags = descrNode.GetStringList("tags");
            ObjectIds = descrNode.GetStringList("object_ids");
            LockTarget = BoolInput(descrNode, "lock_target", false);
            Retaliate = BoolInput(descrNode, "retaliate", false);
        }

        // PORTED_RVA: 0x44dc214
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Detect нужен Tracking Key с именем аватара, которому она ищет цель");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);
            ValidateRadii(context);

            if (Around == AvatarDetectAround.Self && !context.HasRootInputBinding("view_angle") && (ViewAngle.FallbackValue < 0f || ViewAngle.FallbackValue > 360f))
            {
                context.ErrorAt("avatar-detect-view-angle", "view_angle", "View Angle задаётся в градусах и должен быть от 0 до 360; 0 — круговой обзор");
            }

            if (TargetKind == AvatarDetectTargetKind.Player)
            {
                if (Around != AvatarDetectAround.Player)
                {
                    return;
                }

                context.ErrorAt("avatar-detect-around", "around", "Игрок всегда рядом с самим собой: чтобы замечать игрока, ищи вокруг аватара — Around = Self");
            }

            if (TargetKind == AvatarDetectTargetKind.LocationObject)
            {
                if (ObjectIds.Count != 0)
                {
                    return;
                }

                context.ErrorAt("avatar-detect-object-ids", "object_ids", "Поиску объектов нужен хотя бы один id объекта");
            }

            if (TargetKind == AvatarDetectTargetKind.Character && Tags.Count < 1 && !HostileOnly.FallbackValue && !context.HasRootInputBinding("hostile_only"))
            {
                if (Around == AvatarDetectAround.Player)
                {
                    context.ErrorAt("avatar-detect-tags", "tags", "Без тегов и без Hostile Only поиск вокруг игрока первым найдёт самого игрока: задай теги или включи Hostile Only");
                }
                else
                {
                    context.WarningAt("avatar-detect-tags", "tags", "Без тегов и без Hostile Only аватар замечает любого персонажа на локации, включая игрока");
                }
            }
        }

        // PORTED_RVA: 0x44dc840
        private void ValidateRadii(IProducerNodeValidationContext context)
        {
            bool hasDetectBinding = context.HasRootInputBinding("detect_radius");
            bool hasLoseBinding = context.HasRootInputBinding("lose_radius");
            float detect = DetectRadius.FallbackValue;
            float lose = LoseRadius.FallbackValue;

            if (!hasDetectBinding && detect < 0f)
            {
                context.ErrorAt("avatar-detect-detect-radius", "detect_radius", "Detect Radius не может быть отрицательным: оставь 0, чтобы искать по всей локации");
            }

            if (!hasLoseBinding && lose < 0f)
            {
                context.ErrorAt("avatar-detect-lose-radius", "lose_radius", "Lose Radius не может быть отрицательным: оставь 0, чтобы держать цель, пока она жива");
            }

            if (hasDetectBinding || hasLoseBinding || lose <= 0f)
            {
                return;
            }

            if (detect == 0f)
            {
                context.ErrorAt("avatar-detect-lose-radius", "lose_radius", "Detect Radius 0 ищет по всей локации, и найденная цель тут же окажется дальше Lose Radius: задай Detect Radius или оставь Lose Radius 0");
            }
            else if (lose < detect)
            {
                context.ErrorAt("avatar-detect-lose-radius", "lose_radius", "Lose Radius меньше Detect Radius: цель, замеченная у края, тут же потеряется, и аватар будет метаться. Сделай Lose Radius не меньше Detect Radius или 0 — держать цель, пока она жива");
            }
        }
    }
}
