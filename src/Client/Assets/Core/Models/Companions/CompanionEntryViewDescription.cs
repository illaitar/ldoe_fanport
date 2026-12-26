// PORTED_CLASS: Assets.Core.Models.Companions.CompanionEntryViewDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionEntryViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x44f88d4
        public static readonly CompanionEntryViewDescription Empty = new CompanionEntryViewDescription(string.Empty, new Dictionary<string, object>());
        private static readonly Color DefaultAimColor = new Color(0.25f, 0.88f, 0.82f, 1f);
        private static readonly Color DefaultAimBlockedColor = new Color(1f, 0f, 0f, 1f);

        // PORTED_RVA: 0x44f8178
        public string Name { get; }

        // PORTED_RVA: 0x44f8180
        public string Description { get; }

        // PORTED_RVA: 0x44f8188
        public IReadOnlyList<string> DescriptionStats { get; }

        // PORTED_RVA: 0x44f8190
        public string Icon { get; }

        // PORTED_RVA: 0x44f8198
        public string AimArea { get; }

        // PORTED_RVA: 0x44f81a0
        public string AimMarker { get; }

        // PORTED_RVA: 0x44f81a8
        public float AimMarkerRadius { get; }

        // PORTED_RVA: 0x44f81b0
        public string AimAreaAction { get; }

        // PORTED_RVA: 0x44f81b8
        public string AimTrajectory { get; }

        // PORTED_RVA: 0x44f81c0
        public Color AimColor { get; }

        // PORTED_RVA: 0x44f81cc
        public Color AimBlockedColor { get; }

        // PORTED_RVA: 0x44f81d8
        public string Type { get; }

        // PORTED_RVA: 0x44f81e0
        public string Format { get; }

        // PORTED_RVA: 0x44f81e8
        public string ExpiringTerm { get; }

        // PORTED_RVA: 0x44f81f0
        public IAmount ExpiringTs { get; }

        // PORTED_RVA: 0x44f81f8
        public CompanionEntryViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            DescriptionStats = descrNode.GetStringList("description_stats");
            Icon = descrNode.GetString("icon", string.Empty);
            AimArea = descrNode.GetString("aim_area", string.Empty);
            AimMarker = descrNode.GetString("aim_marker", string.Empty);
            AimMarkerRadius = descrNode.GetFloat("aim_marker_radius", 0f);
            AimAreaAction = descrNode.GetString("aim_area_action", string.Empty);
            AimTrajectory = descrNode.GetString("aim_trajectory", string.Empty);
            AimColor = descrNode.GetColor("aim_color", DefaultAimColor);
            AimBlockedColor = descrNode.GetColor("aim_blocked_color", DefaultAimBlockedColor);
            Type = descrNode.GetString("type", string.Empty);
            Format = descrNode.GetString("format", string.Empty);
            ExpiringTerm = descrNode.GetString("expiring_term", string.Empty);
            IDictionary<string, object> expiringTsNode = descrNode.TryGetNode("expiring_ts");
            ExpiringTs = expiringTsNode.Count > 0 ? BuildTypedDescription<IAmount>(expiringTsNode) : null;
        }

        // PORTED_RVA: 0x44f867c
        private CompanionEntryViewDescription(CompanionEntryViewDescription entry, CompanionEntryViewDescription fallback)
            : base(entry.Id, null)
        {
            Name = string.IsNullOrEmpty(entry.Name) ? fallback.Name : entry.Name;
            Description = string.IsNullOrEmpty(entry.Description) ? fallback.Description : entry.Description;
            DescriptionStats = string.IsNullOrEmpty(entry.Description) ? fallback.DescriptionStats : entry.DescriptionStats;
            Icon = string.IsNullOrEmpty(entry.Icon) ? fallback.Icon : entry.Icon;
            AimArea = entry.AimArea;
            AimMarker = entry.AimMarker;
            AimMarkerRadius = entry.AimMarkerRadius;
            AimAreaAction = entry.AimAreaAction;
            AimTrajectory = entry.AimTrajectory;
            AimColor = entry.AimColor;
            AimBlockedColor = entry.AimBlockedColor;
            Type = string.IsNullOrEmpty(entry.Type) ? fallback.Type : entry.Type;
            Format = string.IsNullOrEmpty(entry.Format) ? fallback.Format : entry.Format;
            ExpiringTerm = string.IsNullOrEmpty(entry.ExpiringTerm) ? fallback.ExpiringTerm : entry.ExpiringTerm;
            ExpiringTs = entry.ExpiringTs ?? fallback.ExpiringTs;
        }

        // PORTED_RVA: 0x44f886c
        public CompanionEntryViewDescription WithFallback(CompanionEntryViewDescription fallback)
        {
            return new CompanionEntryViewDescription(this, fallback);
        }
    }
}
