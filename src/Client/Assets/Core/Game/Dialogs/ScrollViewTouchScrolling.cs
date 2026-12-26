// PORTED_CLASS: Assets.Core.Game.Dialogs.ScrollViewTouchScrolling
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal static class ScrollViewTouchScrolling
    {
        private const float StopVelocityOnlySpeed = 10f;
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private static MethodInfo _init;
        private static MethodInfo _compute;
        private static MethodInfo _release;
        private static FieldInfo _velocity;
        private static FieldInfo _postPointerUpAnimation;
        private static FieldInfo _touchStoppedVelocity;
        private static FieldInfo _scrollThresholdSquared;
        private static object _forwardResult;
        private static float _thresholdSquared;
        private static bool _isResolved;
        private static bool _isAvailable;

        // PORTED_RVA: 0x4d4c358
        public static float ThresholdSquared => _thresholdSquared;

        // PORTED_RVA: 0x4d4c3a0
        public static bool IsAvailable
        {
            get
            {
                Resolve();
                return _isAvailable;
            }
        }

        // PORTED_RVA: 0x4d4ca20
        public static bool Begin(ScrollView scrollView, Vector2 position)
        {
            (_postPointerUpAnimation.GetValue(scrollView) as IVisualElementScheduledItem)?.Pause();
            Vector2 vector = (Vector2)_velocity.GetValue(scrollView);
            bool flag = Mathf.Max(Mathf.Abs(vector.x), Mathf.Abs(vector.y)) > 10f;
            _init.Invoke(scrollView, new object[] { position });
            if (flag)
            {
                _touchStoppedVelocity.SetValue(scrollView, true);
            }
            return flag;
        }

        // PORTED_RVA: 0x4d4cc90
        public static bool Move(ScrollView scrollView, Vector2 position)
        {
            bool flag = object.Equals(_compute.Invoke(scrollView, new object[] { position }), _forwardResult);
            if (flag)
            {
                _velocity.SetValue(scrollView, Vector2.zero);
            }
            return !flag;
        }

        // PORTED_RVA: 0x4d4ce28
        public static void Release(ScrollView scrollView, int pointerId)
        {
            _release.Invoke(scrollView, new object[] { pointerId, scrollView.contentContainer });
        }

        // PORTED_RVA: 0x4d4c3ec
        private static void Resolve()
        {
            if (_isResolved)
            {
                return;
            }

            _isResolved = true;
            Type typeFromHandle = typeof(ScrollView);
            _init = typeFromHandle.GetMethod("InitTouchScrolling", BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(Vector2) }, null);
            _compute = typeFromHandle.GetMethod("ComputeTouchScrolling", BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(Vector2) }, null);
            _release = typeFromHandle.GetMethod("ReleaseScrolling", BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(int), typeof(IEventHandler) }, null);
            _velocity = GetField(typeFromHandle, "m_Velocity", typeof(Vector2));
            _postPointerUpAnimation = GetField(typeFromHandle, "m_PostPointerUpAnimation", typeof(IVisualElementScheduledItem));
            _touchStoppedVelocity = GetField(typeFromHandle, "m_TouchStoppedVelocity", typeof(bool));
            _scrollThresholdSquared = typeFromHandle.GetField("ScrollThresholdSquared", BindingFlags.Static | BindingFlags.NonPublic);
            Type type = _compute?.ReturnType;
            if (type != null && type.IsEnum && Enum.IsDefined(type, "Forward"))
            {
                _forwardResult = Enum.Parse(type, "Forward");
            }
            object obj = _scrollThresholdSquared?.GetValue(null);
            if (obj is float num)
            {
                _thresholdSquared = num;
            }
            _isAvailable = _init != null && _compute != null && _release != null && _velocity != null && _postPointerUpAnimation != null && _touchStoppedVelocity != null && _forwardResult != null && _thresholdSquared > 0f;
        }

        // PORTED_RVA: 0x4d4cf78
        private static FieldInfo GetField(Type type, string name, Type fieldType)
        {
            FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null && field.FieldType != fieldType)
            {
                field = null;
            }
            return field;
        }
    }
}
