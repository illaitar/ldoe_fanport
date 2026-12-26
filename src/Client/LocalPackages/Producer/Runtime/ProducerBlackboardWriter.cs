// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerBlackboardWriter
using System;
using System.Collections.Generic;
using Kefir.Blackboard;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public static class ProducerBlackboardWriter
    {
        // PORTED_RVA: 0x5d85e24
        public static void SetDeclaredTyped(Blackboard blackboard, string key, object value)
        {
            if (TrySetNumberIntoExistingCell(blackboard, key, value))
                return;

            switch (value)
            {
                case int intValue:
                    blackboard.SetValue(key, intValue);
                    break;
                case long longValue:
                    blackboard.SetValue(key, longValue);
                    break;
                case float floatValue:
                    blackboard.SetValue(key, floatValue);
                    break;
                case double doubleValue:
                    blackboard.SetValue(key, doubleValue);
                    break;
                case bool boolValue:
                    blackboard.SetValue(key, boolValue);
                    break;
                case string stringValue:
                    blackboard.SetValue(key, stringValue);
                    break;
                case Vector3 vectorValue:
                    blackboard.SetValue(key, vectorValue);
                    break;
                case List<Bounds> boundsList:
                    blackboard.SetValue(key, boundsList);
                    break;
                default:
                    blackboard.SetValue<object>(key, value);
                    break;
            }
        }

        // PORTED_RVA: 0x5d86120
        private static bool TrySetNumberIntoExistingCell(Blackboard blackboard, string key, object value)
        {
            BlackboardVariable variable = blackboard.GetVariable(key);
            if (variable == null || value == null)
                return false;

            if (variable.ValueType == value.GetType())
                return false;

            if (!NumericValue.TryFromObject(value, out NumericValue number))
                return false;

            Type targetType = variable.ValueType;
            if (targetType == typeof(float))
            {
                blackboard.SetValue(key, (float)number.AsDouble());
                return true;
            }

            if (targetType == typeof(double))
            {
                blackboard.SetValue(key, number.AsDouble());
                return true;
            }

            if (!TryGetWholeNumber(number, out long whole))
                return false;

            if (targetType == typeof(long))
            {
                blackboard.SetValue(key, whole);
                return true;
            }

            if (targetType == typeof(int) && whole == (int)whole)
            {
                blackboard.SetValue(key, (int)whole);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5d863e4
        private static bool TryGetWholeNumber(NumericValue number, out long whole)
        {
            whole = 0L;
            if (number.IsIntegral)
            {
                whole = number.AsLong();
                return true;
            }

            double d = number.AsDouble();
            if (d >= 9.223372036854776E+18 || d < -9.223372036854776E+18 || d != Math.Truncate(d))
                return false;

            whole = (long)d;
            return true;
        }
    }
}
