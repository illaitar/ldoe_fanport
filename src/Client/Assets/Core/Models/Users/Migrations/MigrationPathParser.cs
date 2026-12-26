// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationPathParser
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Globalization;

namespace Assets.Core.Models.Users.Migrations
{
    public static class MigrationPathParser
    {
        private const string _forEachPattern = "*";
        private const string _firstAnyPattern = "<first>";
        private const string _selectPatternPrefix = "<select:";
        private const string _firstPatternPrefix = "<first:";

        // PORTED_RVA: 0x5feee18
        public static MigrationPathSegment[] ParsePath(string path)
        {
            string[] parts = path.Split('.');
            MigrationPathSegment[] segments = new MigrationPathSegment[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                segments[i] = ParseSegment(parts[i]);
            }
            return segments;
        }

        // PORTED_RVA: 0x5feef14
        private static MigrationPathSegment ParseSegment(string rawSegment)
        {
            if (rawSegment == _forEachPattern)
            {
                return new MigrationPathSegment
                {
                    Type = MigrationPathSegmentType.ForEach,
                    RawKey = rawSegment
                };
            }
            if (rawSegment == _firstAnyPattern)
            {
                return new MigrationPathSegment
                {
                    Type = MigrationPathSegmentType.FirstAny,
                    RawKey = rawSegment
                };
            }
            if (rawSegment.StartsWith(_selectPatternPrefix, StringComparison.Ordinal) &&
                rawSegment.EndsWith(">", StringComparison.Ordinal))
            {
                if (TryParseCondition(rawSegment, _selectPatternPrefix.Length, out string filterKey, out string filterValue))
                {
                    return CreateFilterSegment(MigrationPathSegmentType.Select, rawSegment, filterKey, filterValue);
                }
                return new MigrationPathSegment
                {
                    Type = MigrationPathSegmentType.Select,
                    RawKey = rawSegment,
                    IsValidFilter = false
                };
            }
            if (rawSegment.StartsWith(_firstPatternPrefix, StringComparison.Ordinal) &&
                rawSegment.EndsWith(">", StringComparison.Ordinal))
            {
                if (TryParseCondition(rawSegment, _firstPatternPrefix.Length, out string filterKey, out string filterValue))
                {
                    return CreateFilterSegment(MigrationPathSegmentType.First, rawSegment, filterKey, filterValue);
                }
                return new MigrationPathSegment
                {
                    Type = MigrationPathSegmentType.First,
                    RawKey = rawSegment,
                    IsValidFilter = false
                };
            }
            return new MigrationPathSegment
            {
                Type = MigrationPathSegmentType.Key,
                RawKey = rawSegment
            };
        }

        // PORTED_RVA: 0x5fef170
        private static bool TryParseCondition(string patternKey, int prefixLength, out string filterKey, out string filterValue)
        {
            filterKey = null;
            filterValue = null;
            int endIndex = patternKey.Length - 1;
            if (prefixLength >= endIndex)
            {
                return false;
            }
            int eqIndex = -1;
            for (int i = prefixLength; i < endIndex; i++)
            {
                if (patternKey[i] == '=')
                {
                    if (eqIndex >= 0)
                    {
                        return false;
                    }
                    eqIndex = i;
                }
            }
            if (eqIndex < 0)
            {
                return false;
            }
            filterKey = patternKey.Substring(prefixLength, eqIndex - prefixLength);
            filterValue = patternKey.Substring(eqIndex + 1, endIndex - eqIndex - 1);
            return true;
        }

        // PORTED_RVA: 0x5fef284
        private static MigrationPathSegment CreateFilterSegment(MigrationPathSegmentType type, string rawKey, string filterKey, string filterValue)
        {
            bool hasInt = int.TryParse(filterValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out int filterValueInt);
            bool hasLong = long.TryParse(filterValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out long filterValueLong);
            bool hasFloat = float.TryParse(filterValue, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out float filterValueFloat);
            bool hasDouble = double.TryParse(filterValue, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double filterValueDouble);
            bool hasBool = bool.TryParse(filterValue, out bool filterValueBool);

            return new MigrationPathSegment
            {
                Type = type,
                RawKey = rawKey,
                IsValidFilter = true,
                FilterKey = filterKey,
                FilterValue = filterValue,
                HasInt = hasInt,
                FilterValueInt = hasInt ? filterValueInt : 0,
                HasLong = hasLong,
                FilterValueLong = hasLong ? filterValueLong : 0L,
                HasFloat = hasFloat,
                FilterValueFloat = hasFloat ? filterValueFloat : 0f,
                HasDouble = hasDouble,
                FilterValueDouble = hasDouble ? filterValueDouble : 0d,
                HasBool = hasBool,
                FilterValueBool = hasBool && filterValueBool
            };
        }
    }
}
