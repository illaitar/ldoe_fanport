// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampActivityDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Extensions;
using LocalPackages.Producer.Common.Validation;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampActivityDescription
    {
        public const float DefaultOffset = 0.3f;
        public const float DefaultSpotRadius = 3.5f;
        public const float DefaultPointDuration = 1.2f;
        public const float DefaultCooldown = 20f;
        public const int MaxPoints = 12;

        // PORTED_RVA: 0x44f9d8c
        public string Id { get; }

        // PORTED_RVA: 0x44f9d94
        public float Weight { get; }

        // PORTED_RVA: 0x44f9d9c
        public float MinDuration { get; }

        // PORTED_RVA: 0x44f9da4
        public float MaxDuration { get; }

        // PORTED_RVA: 0x44f9dac
        public float MinCooldown { get; }

        // PORTED_RVA: 0x44f9db4
        public float MaxCooldown { get; }

        // PORTED_RVA: 0x44f9dbc
        public string Animation { get; }

        // PORTED_RVA: 0x44f9dc4
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x44f9dcc
        public bool Seated { get; }

        // PORTED_RVA: 0x44f9dd4
        public List<string> Phrases { get; }

        // PORTED_RVA: 0x44f9ddc
        public float SpotRadius { get; }

        // PORTED_RVA: 0x44f9de4
        public List<string> Furniture { get; }

        // PORTED_RVA: 0x44f9dec
        public float Offset { get; }

        // PORTED_RVA: 0x44f9df4
        public bool DistanceFromCenter { get; }

        // PORTED_RVA: 0x44f9dfc
        public bool RequireActiveProduction { get; }

        // PORTED_RVA: 0x44f9e04
        public bool UseInteractionPoint { get; }

        // PORTED_RVA: 0x44f9e0c
        public int PointCount { get; }

        // PORTED_RVA: 0x44f9e14
        public float PointDuration { get; }

        // PORTED_RVA: 0x44f9e1c
        public bool NeedsTarget => Furniture.Count > 0;

        // PORTED_RVA: 0x44f9e6c
        public CompanionCampActivityDescription(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", string.Empty);
            Weight = descrNode.GetFloat("weight", 1f);
            MinDuration = descrNode.GetFloat("min_duration", 0f);
            MaxDuration = descrNode.GetFloat("max_duration", 0f);
            MinCooldown = descrNode.GetFloat("min_cooldown", DefaultCooldown);
            MaxCooldown = descrNode.GetFloat("max_cooldown", DefaultCooldown);
            Animation = descrNode.GetString("animation", string.Empty);
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            Seated = descrNode.GetBool("seated", false);
            Phrases = descrNode.GetStringList("phrases");
            SpotRadius = descrNode.GetFloat("spot_radius", DefaultSpotRadius);
            Furniture = descrNode.GetStringList("furniture");
            Offset = descrNode.GetFloat("offset", DefaultOffset);
            DistanceFromCenter = descrNode.GetBool("distance_from_center", false);
            RequireActiveProduction = descrNode.GetBool("require_active_production", false);
            UseInteractionPoint = descrNode.GetBool("use_interaction_point", false);
            PointCount = descrNode.GetInt("point_count", 1);
            PointDuration = descrNode.GetFloat("point_duration", DefaultPointDuration);
        }

        // PORTED_RVA: 0x44fa234
        public float RollDuration()
        {
            return Random.Range(MinDuration, MaxDuration);
        }

        // PORTED_RVA: 0x44fa244
        public float RollCooldown()
        {
            float value = Random.Range(MinCooldown, MaxCooldown);
            return value < 0f ? 0f : value;
        }

        // PORTED_RVA: 0x44fa268
        public string RollPhrase()
        {
            if (Phrases.Count < 1)
            {
                return string.Empty;
            }
            return Phrases[Random.Range(0, Phrases.Count)];
        }

        // PORTED_RVA: 0x44fa304
        public bool Accepts(IFurnitureBuilding furniture)
        {
            if (furniture == null || furniture.IsBroken)
            {
                return false;
            }
            if (!RequireActiveProduction)
            {
                return true;
            }
            if (furniture is WorkbenchFurnitureBuilding single)
            {
                return single.Workbench.Working;
            }
            if (furniture is MultiWorkbenchFurnitureBuilding multi)
            {
                return multi.Workbenches.Any(production => production.Working);
            }
            return false;
        }

        // PORTED_RVA: 0x44fa5a0
        public void Validate(IProducerNodeValidationContext context, string path)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                context.ErrorAt("camp-activity-id", path, "У занятия нет Id");
            }
            if (Weight < 0f)
            {
                context.ErrorAt("camp-activity-weight", path, "Вес не может быть меньше нуля. 0 — занятие не выпадает случайно, его включает только чит");
            }
            if (MinDuration <= 0f)
            {
                context.ErrorAt("camp-activity-duration", path, "Минимальная длительность должна быть больше нуля, иначе занятие кончится, едва начавшись");
            }
            else if (MaxDuration < MinDuration)
            {
                context.ErrorAt("camp-activity-duration", path, "Максимальная длительность меньше минимальной");
            }
            if (MinCooldown < 0f || MaxCooldown < MinCooldown)
            {
                context.ErrorAt("camp-activity-cooldown", path, "Кулдаун: минимум не меньше нуля, максимум не меньше минимума");
            }
            if (Phrases.Any(string.IsNullOrWhiteSpace))
            {
                context.ErrorAt("camp-activity-phrase", path, "В репликах есть пустая строка: выпав, она оставит компаньона молчать");
            }
            if (!NeedsTarget)
            {
                if (SpotRadius < 0f)
                {
                    context.ErrorAt("camp-activity-spot", path, "Радиус места у лагеря не может быть меньше нуля");
                }
                if (HasFurnitureSettings())
                {
                    context.WarningAt("camp-activity-furniture-only", path, "Поля Furniture действуют только на занятие с мебелью, а у этого мебели нет");
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(Animation))
                {
                    context.ErrorAt("camp-activity-animation", path, "Для занятия с мебелью нужна анимация, иначе компаньон дойдёт до мебели и будет просто стоять");
                }
                if (Offset < 0f)
                {
                    context.ErrorAt("camp-activity-offset", path, "Расстояние до центра или края мебели не может быть меньше нуля");
                }
                if (PointCount < 1 || PointCount > MaxPoints)
                {
                    context.ErrorAt("camp-activity-points", path, string.Format("Точек у мебели от 1 до {0}", MaxPoints));
                }
                if (PointDuration <= 0f)
                {
                    context.ErrorAt("camp-activity-point-duration", path, "Время на точку должно быть больше нуля");
                }
                if (UseInteractionPoint && PointCount != 1)
                {
                    context.ErrorAt("camp-activity-point", path, "Встроенная точка мебели поддерживает одну точку взаимодействия");
                }
                if (!Mathf.Approximately(SpotRadius, DefaultSpotRadius))
                {
                    context.WarningAt("camp-activity-ground-only", path, "Радиус места у лагеря действует только на занятие без мебели");
                }
            }
        }

        // PORTED_RVA: 0x44fb028
        private bool HasFurnitureSettings()
        {
            return !Mathf.Approximately(Offset, DefaultOffset)
                || DistanceFromCenter
                || RequireActiveProduction
                || UseInteractionPoint
                || PointCount != 1
                || !Mathf.Approximately(PointDuration, DefaultPointDuration);
        }
    }
}
