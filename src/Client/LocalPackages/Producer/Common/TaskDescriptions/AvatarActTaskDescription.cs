// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarActTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Assets.Core.Any.NotifyHud;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior, ProducerGraphKind.Quest)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Act", "Отыгрыш аватара: анимация, реплика и поворот в одной ноде", 0.9f, 0.7f, 0.25f, true, true, 2)]
    [NodeSearchAliases("act", "отыгрыш", "animation", "анимация", "phrase", "реплика", "look", "поворот")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_act")]
    public class AvatarActTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44da1d8
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44da1e4
        [FieldLabel(null)]
        [FieldPlaceholder("напр. ActionRage")]
        public ProducerInput<string> Animation { get; }

        // PORTED_RVA: 0x44da1f0
        [FieldLabel("Animation Index")]
        public ProducerInput<int> AnimationIndex { get; }

        // PORTED_RVA: 0x44da1fc
        [FieldLabel(null)]
        [FieldPlaceholder("loc-ключ, напр. raider_bye")]
        public ProducerInput<string> Phrase { get; }

        // PORTED_RVA: 0x44da208
        [FieldLabel("Phrase Variants")]
        [StringList]
        public List<string> PhraseVariants { get; }

        // PORTED_RVA: 0x44da210
        [FieldLabel("Phrase With Player Name")]
        public bool PhrasePlayerName { get; }

        // PORTED_RVA: 0x44da218
        [DefaultValue("neutral")]
        [FieldLabel("Phrase Style")]
        public NotifyHudType PhraseHud { get; }

        // PORTED_RVA: 0x44da220
        [FieldLabel(null)]
        [FieldPlaceholder("напр. sounds_radio_universal")]
        public ProducerInput<string> Sound { get; }

        // PORTED_RVA: 0x44da22c
        [FieldLabel("Animator Integer")]
        [FieldPlaceholder("напр. Sit")]
        public string AnimatorInteger { get; }

        // PORTED_RVA: 0x44da234
        [FieldLabel("Animator Value")]
        public int AnimatorIntegerValue { get; }

        // PORTED_RVA: 0x44da23c
        [FieldLabel("Look At")]
        public AvatarLookAtMode LookAt { get; }

        // PORTED_RVA: 0x44da244
        [FieldLabel("Look Position")]
        [ShowWhen("LookAt", "position")]
        public Vector3 LookPosition { get; }

        // PORTED_RVA: 0x44da250
        [ContentDropdown("poi_spawn_points")]
        [FieldLabel("Look POI")]
        [ShowWhen("LookAt", "position")]
        public string LookPoiId { get; }

        // PORTED_RVA: 0x44da258
        [FieldLabel("Look Tracking Key")]
        [ShowWhen("LookAt", "tracked")]
        [TrackingKey]
        public ProducerInput<string> LookTrackingKey { get; }

        // PORTED_RVA: 0x44da264
        [FieldLabel(null)]
        public ProducerInput<float> Duration { get; }

        // PORTED_RVA: 0x44da270
        public AvatarActTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Animation = StringInput(descrNode, "animation", string.Empty);
            AnimationIndex = IntInput(descrNode, "animation_index", 0);
            Phrase = StringInput(descrNode, "phrase", string.Empty);
            PhraseVariants = descrNode.GetStringList("phrase_variants");
            PhrasePlayerName = ParseBoolField(descrNode, "phrase_player_name", false);
            PhraseHud = ParseEnumField(descrNode, "phrase_hud", "neutral", NotifyHudType.Neutral);
            Sound = StringInput(descrNode, "sound", string.Empty);
            AnimatorInteger = descrNode.GetString("animator_integer", string.Empty);
            AnimatorIntegerValue = descrNode.GetInt("animator_integer_value", 0);
            LookAt = ParseEnumField(descrNode, "look_at", "none", AvatarLookAtMode.None);
            LookPosition = ParseVector3Field(descrNode, "look_position", default);
            LookPoiId = descrNode.GetString("look_poi_id", string.Empty);
            LookTrackingKey = StringInput(descrNode, "look_tracking_key", string.Empty);
            Duration = FloatInput(descrNode, "duration", 0f);
        }

        // PORTED_RVA: 0x44da6b8
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Act нужен Tracking Key с именем аватара, которым он управляет");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (Duration.FallbackValue < 0f && !context.HasRootInputBinding("duration"))
            {
                context.ErrorAt("avatar-act-duration", "duration", "Duration не может быть отрицательным: оставь 0, чтобы действие заняло один кадр");
            }

            if (LookAt == AvatarLookAtMode.Tracked)
            {
                if (string.IsNullOrWhiteSpace(LookTrackingKey.FallbackValue) && !context.HasRootInputBinding("look_tracking_key"))
                {
                    context.ErrorAt("avatar-act-look-key", "look_tracking_key", "Look At Tracked нужен Look Tracking Key аватара, на которого смотреть");
                }

                if (LookAt == AvatarLookAtMode.Tracked)
                {
                    ProducerTrackingKeys.ValidateRead(context, "look_tracking_key", LookTrackingKey.FallbackValue, true);
                }
            }

            if (PhraseVariants.Count > 0 && (!string.IsNullOrWhiteSpace(Phrase.FallbackValue) || context.HasRootInputBinding("phrase")))
            {
                context.WarningAt("avatar-act-phrase-variants", "phrase", "Phrase не используется: задан Phrase Variants, и реплика берётся случайно из него");
            }

            if (PhraseVariants.Exists(string.IsNullOrWhiteSpace))
            {
                context.WarningAt("avatar-act-phrase-variant-empty", "phrase_variants", "В Phrase Variants есть пустая строка: выпав, она оставит аватара молчать");
            }

            if (string.IsNullOrWhiteSpace(Animation.FallbackValue)
                && string.IsNullOrWhiteSpace(Phrase.FallbackValue)
                && PhraseVariants.Count == 0
                && string.IsNullOrWhiteSpace(Sound.FallbackValue)
                && string.IsNullOrWhiteSpace(AnimatorInteger)
                && LookAt == AvatarLookAtMode.None
                && !context.HasRootInputBinding("animation")
                && !context.HasRootInputBinding("phrase")
                && !context.HasRootInputBinding("sound"))
            {
                context.WarningAt("avatar-act-empty", "animation", "Avatar Act ничего не делает: задай анимацию, фразу, звук или направление взгляда");
            }
        }
    }
}
