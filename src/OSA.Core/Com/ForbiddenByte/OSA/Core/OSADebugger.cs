// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.OSADebugger
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using frame8.Logic.Misc.Other;
using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.Core
{
    public class OSADebugger : MonoBehaviour, IDragHandler, IEventSystemHandler
    {
        public bool onlyAcceptedGameObjects;
        public string[] acceptedGameObjectsNames;
        private IOSA _AdapterImpl;
        public Text debugText1;
        public Text debugText2;
        public Text debugText3;
        public Text debugText4;
        public bool allowReinitializationWithOtherAdapter;
        private Toggle _EndStationary;
        private InputField _AmountInputField;
        private const BindingFlags BINDING_FLAGS = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        // PORTED_RVA: 0x902e51c
        private void Update()
        {
            if (_AdapterImpl == null)
                return;

            var visItems = GetFieldValue("_VisibleItems") as IList;
            int indexInViewOfFirst = -1;
            int indexInViewOfLast = -1;
            if (visItems != null && visItems.Count > 0)
            {
                indexInViewOfFirst = (visItems[0] as BaseItemViewsHolder).itemIndexInView;
                indexInViewOfLast = (visItems[visItems.Count - 1] as BaseItemViewsHolder).itemIndexInView;
            }

            var recItems = GetFieldValue("_RecyclableItems") as IList;
            string recyclableSiblingIndices = "";
            if (recItems != null && recItems.Count > 0)
            {
                for (int i = 0; i < recItems.Count; ++i)
                    recyclableSiblingIndices += (recItems[i] as BaseItemViewsHolder).root.GetSiblingIndex() + ", ";
            }

            debugText1.text =
                "ctVrtIns: " + GetInternalStatePropertyValue("ctVirtualInsetFromVPS_Cached") +
                "\nindexInViewOfFirst: " + indexInViewOfFirst +
                "\nindexInViewOfLast: " + indexInViewOfLast +
                "\nvisCount: " + GetPropertyValue("VisibleItemsCount") +
                "\nrecyclableSiblingIndices: " + recyclableSiblingIndices +
                "\nctVrtSz: " + GetInternalStateFieldValue("ctVirtualSize") +
                "\nrec: " + _AdapterImpl.RecyclableItemsCount +
                "bufRec: " + _AdapterImpl.BufferedRecyclableItemsCount;
        }

        // PORTED_RVA: 0x902f050
        // PORTED_RVA: 0x902f674
        // PORTED_RVA: 0x902fcbc
        // PORTED_RVA: 0x902fdf0
        // PORTED_RVA: 0x902ff7c
        // PORTED_RVA: 0x9030108
        // PORTED_RVA: 0x9030240
        // PORTED_RVA: 0x9030258
        // PORTED_RVA: 0x9030270
        internal void InitWithAdapter(IOSA adapterImpl)
        {
            if (_AdapterImpl != null && !allowReinitializationWithOtherAdapter)
                return;

            if (onlyAcceptedGameObjects && acceptedGameObjectsNames != null)
            {
                if (Array.IndexOf(acceptedGameObjectsNames, adapterImpl.gameObject.name) == -1)
                    return;
            }

            _AdapterImpl = adapterImpl;

            Button b;
            transform.GetComponentAtPath("ComputePanel/ComputeNowButton", out b);
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => Call("ComputeVisibilityForCurrentPosition", true, false));

            transform.GetComponentAtPath("ComputePanel/ComputeNowButton_PlusDelta", out b);
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => Call("ComputeVisibilityForCurrentPositionRawParams", true, false, 0.1f));

            transform.GetComponentAtPath("ComputePanel/ComputeNowButton_MinusDelta", out b);
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => Call("ComputeVisibilityForCurrentPositionRawParams", true, false, -0.1f));

            transform.GetComponentAtPath("ComputePanel/CorrectNowButton", out b);
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => Call("CorrectPositionsOfVisibleItems", true, true));

            transform.GetComponentAtPath("DataManipPanel/EndStationaryToggle", out _EndStationary);
            transform.GetComponentAtPath("DataManipPanel/AmountInputField", out _AmountInputField);

            transform.GetComponentAtPath("DataManipPanel/head", out b);
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => AddOrRemove(true));

            transform.GetComponentAtPath("DataManipPanel/tail", out b);
            b.onClick.AddListener(() => AddOrRemove(false));
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => Call("RemoveItems", adapterImpl.GetItemsCount() - 2, int.Parse(_AmountInputField.text), _EndStationary.isOn, false));
        }

        // PORTED_RVA: 0x902f67c
        private void AddOrRemove(bool atStart)
        {
            int itemsCount = _AdapterImpl.GetItemsCount();
            int amount = int.Parse(_AmountInputField.text);
            if (amount < 0)
                Call("RemoveItems", atStart ? 0 : itemsCount + amount - 1, -amount, _EndStationary.isOn, false);
            else
                Call("InsertItems", atStart ? 0 : itemsCount - 1, amount, _EndStationary.isOn, false);
        }

        // PORTED_RVA: 0x902ee78
        private object GetFieldValue(string field)
        {
            return GetBaseType().GetField(field, BINDING_FLAGS).GetValue(_AdapterImpl);
        }

        // PORTED_RVA: 0x902ef64
        private object GetPropertyValue(string prop)
        {
            return GetBaseType().GetProperty(prop, BINDING_FLAGS).GetValue(_AdapterImpl, null);
        }

        // PORTED_RVA: 0x902efb4
        private object GetInternalStateFieldValue(string field)
        {
            var internalState = GetFieldValue("_InternalState");
            return GetInternalStateBaseType(internalState).GetField(field, BINDING_FLAGS).GetValue(internalState);
        }

        // PORTED_RVA: 0x902eecc
        private object GetInternalStatePropertyValue(string prop)
        {
            var internalState = GetFieldValue("_InternalState");
            return GetInternalStateBaseType(internalState).GetProperty(prop, BINDING_FLAGS).GetValue(internalState, null);
        }

        // PORTED_RVA: 0x902fb04
        private Type GetBaseType()
        {
            Type t = _AdapterImpl.GetType();
            while (!t.Name.Contains("OSA") || !t.IsGenericType)
                t = t.BaseType;
            return t;
        }

        // PORTED_RVA: 0x902fbbc
        private Type GetInternalStateBaseType(object internalState)
        {
            return internalState.GetType();
        }

        // PORTED_RVA: 0x902f984
        // PORTED_RVA: 0x902fc34
        // PORTED_RVA: 0x902fc9c
        // PORTED_RVA: 0x902fca4
        private void Call(string methodName, params object[] parameters)
        {
            if (_AdapterImpl == null)
                return;

            Type t = GetBaseType();
            var types = DotNETCoreCompat.ConvertAllToArray(parameters, p => p.GetType());
            MethodInfo mi = t.GetMethod(methodName, BINDING_FLAGS, null, types, null);
            mi.Invoke(_AdapterImpl, parameters);
        }

        // PORTED_RVA: 0x902fbd4
        public void OnDrag(PointerEventData eventData)
        {
            transform.position += (Vector3)eventData.delta;
        }

        // PORTED_RVA: 0x902fc2c
        public OSADebugger()
        {
        }
    }
}
