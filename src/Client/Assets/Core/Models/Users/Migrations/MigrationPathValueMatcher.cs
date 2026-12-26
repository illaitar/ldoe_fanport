// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationPathValueMatcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public static class MigrationPathValueMatcher
    {
        // PORTED_RVA: 0x5fef50c
        public static bool IsMatch(object value, in MigrationPathSegment segment)
        {
            if (value == null)
            {
                return false;
            }
            if (value is string s)
            {
                return s == segment.FilterValue;
            }
            if (value is int i)
            {
                if (segment.HasInt && i == segment.FilterValueInt)
                {
                    return true;
                }
                return segment.HasLong && segment.FilterValueLong == i;
            }
            if (value is long l)
            {
                if (segment.HasLong && l == segment.FilterValueLong)
                {
                    return true;
                }
                return segment.HasInt && l == segment.FilterValueInt;
            }
            if (value is float f)
            {
                return IsMatchNumeric(f, in segment);
            }
            if (value is double d)
            {
                return IsMatchNumeric(d, in segment);
            }
            if (value is bool b)
            {
                return segment.HasBool && b == segment.FilterValueBool;
            }
            if (value is IntValueCustom intCustom)
            {
                if (segment.HasInt && intCustom._value == segment.FilterValueInt)
                {
                    return true;
                }
                return segment.HasLong && segment.FilterValueLong == intCustom._value;
            }
            if (value is LongValueCustom longCustom)
            {
                if (segment.HasLong && longCustom._value == segment.FilterValueLong)
                {
                    return true;
                }
                return segment.HasInt && longCustom._value == segment.FilterValueInt;
            }
            if (value is FloatValueCustom floatCustom)
            {
                return IsMatchNumeric(floatCustom._value, in segment);
            }
            if (value is DoubleValueCustom doubleCustom)
            {
                return IsMatchNumeric(doubleCustom._value, in segment);
            }
            if (value is BoolValueCustom boolCustom)
            {
                return segment.HasBool && boolCustom._value == segment.FilterValueBool;
            }
            if (value is StringValueCustom stringCustom)
            {
                return stringCustom._value == segment.FilterValue;
            }
            return false;
        }

        // PORTED_RVA: 0x5fef828
        private static bool IsMatchNumeric(float value, in MigrationPathSegment segment)
        {
            if (segment.HasFloat && segment.FilterValueFloat == value)
            {
                return true;
            }
            if (segment.HasDouble && segment.FilterValueDouble == value)
            {
                return true;
            }
            if (segment.HasLong && (float)segment.FilterValueLong == value)
            {
                return true;
            }
            return segment.HasInt && (float)segment.FilterValueInt == value;
        }

        // PORTED_RVA: 0x5fef898
        private static bool IsMatchNumeric(double value, in MigrationPathSegment segment)
        {
            if (segment.HasDouble && segment.FilterValueDouble == value)
            {
                return true;
            }
            if (segment.HasFloat && (double)segment.FilterValueFloat == value)
            {
                return true;
            }
            if (segment.HasLong && (double)segment.FilterValueLong == value)
            {
                return true;
            }
            return segment.HasInt && (double)segment.FilterValueInt == value;
        }
    }
}
