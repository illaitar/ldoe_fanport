// PORTED_CLASS: Assets.Core.Game.Dialogs.ScrollViewInertia
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal static class ScrollViewInertia
    {
        private const string VelocityFieldName = "m_Velocity";
        private const float EdgeTolerance = 0.5f;
        private static FieldInfo _velocityField;
        private static bool _isResolved;
        private static bool _isMissingReported;

        // PORTED_RVA: 0x4d4b9ec
        public static void Stop(ScrollView scrollView)
        {
            if (scrollView == null)
            {
                return;
            }

            Resolve();
            if (_velocityField == null)
            {
                ReportMissingOnce();
                return;
            }

            _velocityField.SetValue(scrollView, Vector2.zero);
        }

        // PORTED_RVA: 0x4d4c058
        public static void StopIfLooksStill(ScrollView scrollView, float maxSpeed)
        {
            if (scrollView == null)
            {
                return;
            }

            Resolve();
            if (_velocityField == null)
            {
                ReportMissingOnce();
                return;
            }

            Vector2 vector = (Vector2)_velocityField.GetValue(scrollView);
            if (!(vector == Vector2.zero) && ((!(Mathf.Abs(vector.x) < maxSpeed) && !(Mathf.Abs(vector.y) < maxSpeed)) || (IsAgainstEdge(scrollView.horizontalScroller, vector.x) && IsAgainstEdge(scrollView.verticalScroller, vector.y))))
            {
                if (IsAgainstEdge(scrollView.horizontalScroller, vector.x) && IsAgainstEdge(scrollView.verticalScroller, vector.y))
                {
                    _velocityField.SetValue(scrollView, Vector2.zero);
                }
                return;
            }

            if (!(vector == Vector2.zero))
            {
                _velocityField.SetValue(scrollView, Vector2.zero);
            }
        }

        // PORTED_RVA: 0x4d4c26c
        private static bool IsAgainstEdge(Scroller scroller, float velocity)
        {
            if (Mathf.Approximately(velocity, 0f))
            {
                return true;
            }
            if (scroller == null)
            {
                return false;
            }

            float value = scroller.value;
            return velocity < 0f ? value <= scroller.lowValue + 0.5f : value >= scroller.highValue - 0.5f;
        }

        // PORTED_RVA: 0x4d4be90
        private static void Resolve()
        {
            if (_isResolved)
            {
                return;
            }

            _isResolved = true;
            FieldInfo field = typeof(ScrollView).GetField("m_Velocity", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null && field.FieldType != typeof(Vector2))
            {
                field = null;
            }
            _velocityField = field;
        }

        // PORTED_RVA: 0x4d4c004
        private static void ReportMissingOnce()
        {
            if (!_isMissingReported)
            {
                _isMissingReported = true;
            }
        }
    }
}
