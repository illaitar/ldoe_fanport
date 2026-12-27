// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionTexts
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Globalization;
using System.Linq;
using Assets.Core.Models.Companions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal static class CompanionTexts
    {
        private const string LevelTerm = "ui_mercenary_dialog_level";
        private const string SkillRequirementTerm = "ui_mercenary_dialog_skill_requirement";

        // PORTED_RVA: 0x52ff938
        public static string Level(int level)
        {
            return Format(LevelTerm, level.ToString(CultureInfo.InvariantCulture));
        }

        // PORTED_RVA: 0x53101b0
        public static string SkillRequirement(int rank)
        {
            return Format(SkillRequirementTerm, rank.ToString(CultureInfo.InvariantCulture));
        }

        // PORTED_RVA: 0x531325c
        public static string StatValue(CompanionEntryViewDescription stat, double value)
        {
            string formatted = Number(value);
            return string.IsNullOrEmpty(stat.Format) ? formatted : Format(stat.Format, formatted);
        }

        // PORTED_RVA: 0x5310244
        // PORTED_RVA: 0x5313524
        public static string SkillDescription(CompanionEntryViewDescription skill, Func<string, double> getStat)
        {
            string translated = LocalizationManager.GetTermTranslation(skill.Description, true);
            if (!string.IsNullOrEmpty(translated) && skill.DescriptionStats.Count != 0)
            {
                object[] args = skill.DescriptionStats.Select(statId => (object)Number(getStat(statId))).ToArray();
                return string.Format(translated, args);
            }

            return translated;
        }

        // PORTED_RVA: 0x53132ac
        private static string Number(double value)
        {
            float floatValue = (float)value;
            if (!Mathf.Approximately(Mathf.Round(floatValue), floatValue))
            {
                return value.ToString("0.##", CultureInfo.InvariantCulture);
            }

            return ((int)Math.Round((double)floatValue)).ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x5313134
        private static string Format(string term, string value)
        {
            string translated = LocalizationManager.GetTermTranslation(term, true);
            if (string.IsNullOrEmpty(translated))
            {
                return value;
            }

            if (translated.Contains("{0}"))
            {
                return string.Format(translated, value);
            }

            return translated + " " + value;
        }
    }
}
