// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.Basic.BasicTupleValueViewsHolder
using System;
using frame8.Logic.Misc.Other.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.Basic
{
    public class BasicTupleValueViewsHolder : TupleValueViewsHolder
    {
        private RectTransform _ImagePanel;
        private RawImage _Image;
        private RectTransform _TextPanel;
        private RectTransform _TogglePanel;
        private Toggle _Toggle;
        private bool _ForwardValueChanges = true;
        private RectTransform _InputAvailableDot;

        // PORTED_RVA: 0x9047014
        public override void CollectViews()
        {
            base.CollectViews();

            root.GetComponentAtPath("ImagePanel", out _ImagePanel);
            _ImagePanel.GetComponentAtPath("Image", out _Image);
            root.GetComponentAtPath("TextPanel", out _TextPanel);
            root.GetComponentAtPath("Toggle", out _TogglePanel);
            _Toggle = _TogglePanel.GetComponent<Toggle>();
            root.GetComponentAtPath("InputAvailableDot", out _InputAvailableDot);

            _Toggle.onValueChanged.AddListener(OnToggleValueChanged);
        }

        // PORTED_RVA: 0x9047200
        public override void UpdateViews(object value, ITableColumns columnsProvider)
        {
            var column = columnsProvider.GetColumnState(ItemIndex);
            if (value == null)
            {
                UpdateAsNullText(column);
                return;
            }

            UpdateViews(value, column);
        }

        // PORTED_RVA: 0x90472f0
        private void UpdateAsNullText(IColumnState column)
        {
            UpdateAsText("<color=#88444499>NULL</color>", false);
            SetInputAvailable(!column.CurrentlyReadOnly && IsStringInputType(column.Info.ValueType));
        }

        // PORTED_RVA: 0x9048204
        private void UpdateIntOrLong(string asStr, bool canChangeValue)
        {
            SetInputAvailable(UpdateAsText(asStr, canChangeValue) && canChangeValue);
        }

        // PORTED_RVA: 0x9048234
        private void UpdateFloatOrDouble(string asStr, bool canChangeValue)
        {
            SetInputAvailable(UpdateAsText(asStr, canChangeValue) && canChangeValue);
        }

        // PORTED_RVA: 0x90474c0
        private void UpdateViews(object value, IColumnState column)
        {
            bool canChangeValue = !column.CurrentlyReadOnly;
            bool? inputAvailable = null;

            switch (column.Info.ValueType)
            {
                case TableValueType.RAW:
                    UpdateAsText("<color=#22552266>" + value.GetType().Name + "</color> " + value.ToString(), false);
                    inputAvailable = false;
                    break;
                case TableValueType.STRING:
                    inputAvailable = UpdateAsText((string)value, canChangeValue) && canChangeValue;
                    break;
                case TableValueType.INT:
                    UpdateIntOrLong(((int)value).ToString(), canChangeValue);
                    return;
                case TableValueType.LONG_INT:
                    UpdateIntOrLong(((long)value).ToString(), canChangeValue);
                    return;
                case TableValueType.FLOAT:
                    UpdateFloatOrDouble(((float)value).ToString("G9"), canChangeValue);
                    return;
                case TableValueType.DOUBLE:
                    UpdateFloatOrDouble(((double)value).ToString("G17"), canChangeValue);
                    return;
                case TableValueType.ENUMERATION:
                    string name = null;
                    if (column.Info.EnumValueType != null && column.Info.EnumValueType.IsEnum)
                        name = Enum.GetName(column.Info.EnumValueType, value);
                    if (string.IsNullOrEmpty(name))
                        name = value.ToString();
                    UpdateAsText(name, false);
                    inputAvailable = false;
                    break;
                case TableValueType.BOOL:
                    UpdateAsCheckbox((bool)value, canChangeValue);
                    return;
                case TableValueType.TEXTURE:
                    UpdateAsImage((Texture)value);
                    return;
            }

            if (inputAvailable.HasValue)
                SetInputAvailable(inputAvailable.Value);
        }

        // PORTED_RVA: 0x9048334
        protected void UpdateAsImage(Texture texture)
        {
            if (ActivatePanelOnlyFor(_Image))
                _Image.texture = texture;
            SetInputAvailable(false);
        }

        // PORTED_RVA: 0x90480ac
        protected bool UpdateAsText(string text, bool editable)
        {
            if (TextComponent)
                TextComponent.supportRichText = !editable;

            bool active = ActivatePanelOnlyFor(TextComponent);
            if (active)
            {
                _ForwardValueChanges = false;
                HasPendingTransversalSizeChanges = TextComponent.text != text;
                if (HasPendingTransversalSizeChanges)
                    TextComponent.text = text;
                _ForwardValueChanges = true;
            }

            return active;
        }

        // PORTED_RVA: 0x9048264
        protected bool UpdateAsCheckbox(bool value, bool editable)
        {
            if (_Toggle)
                _Toggle.interactable = editable;
            SetInputAvailable(false);

            bool active = ActivatePanelOnlyFor(_Toggle);
            if (active)
            {
                _ForwardValueChanges = false;
                _Toggle.isOn = value;
                _ForwardValueChanges = true;
            }

            return active;
        }

        // PORTED_RVA: 0x9048380
        private bool ActivatePanelOnlyFor(MonoBehaviour uiElement)
        {
            bool any = false;
            if (_Image)
            {
                bool active = _Image == uiElement;
                _ImagePanel.gameObject.SetActive(active);
                any |= active;
            }

            if (TextComponent)
            {
                bool active = TextComponent == uiElement;
                _TextPanel.gameObject.SetActive(active);
                any |= active;
            }

            if (_Toggle)
            {
                bool active = _Toggle == uiElement;
                _TogglePanel.gameObject.SetActive(active);
                any |= active;
            }

            return any;
        }

        // PORTED_RVA: 0x90481d4
        private void SetInputAvailable(bool available)
        {
            _InputAvailableDot.gameObject.SetActive(available);
        }

        // PORTED_RVA: 0x9048570
        private void OnToggleValueChanged(bool newValue)
        {
            if (_ForwardValueChanges && _TogglePanel.gameObject.activeSelf)
                NotifyValueChangedFromInput(newValue);
        }

        // PORTED_RVA: 0x90481c4
        private bool IsStringInputType(TableValueType type)
        {
            return type == TableValueType.STRING
                || type == TableValueType.INT
                || type == TableValueType.LONG_INT
                || type == TableValueType.FLOAT
                || type == TableValueType.DOUBLE;
        }

        // PORTED_RVA: 0x90485f0
        public BasicTupleValueViewsHolder()
        {
        }
    }
}
