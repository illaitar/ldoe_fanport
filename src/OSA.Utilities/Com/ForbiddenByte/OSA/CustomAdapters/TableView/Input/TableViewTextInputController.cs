// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input.TableViewTextInputController
using System;
using Com.ForbiddenByte.OSA.Core;
using frame8.Logic.Misc.Other.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input
{
    public class TableViewTextInputController : MonoBehaviour
    {
        private RectTransform _RT;
        private InputField _InputField;
        private TableViewText _Text;
        private LayoutElement _TextLayoutElement;
        private Action<string> _CurrentEndEditCallback;
        private Action _CurrentCancelCallback;

        private string text
        {
            // PORTED_RVA: 0x904a3c4
            get => _InputField.text;
            // PORTED_RVA: 0x904a3dc
            set
            {
                _InputField.text = value;
                UpdateSizeControllerText(_InputField.text);
            }
        }

        public int fontSize
        {
            // PORTED_RVA: 0x904a444
            get => _Text.fontSize;
            // PORTED_RVA: 0x904a468
            set
            {
                _Text.fontSize = value;
                _InputField.textComponent.fontSize = value;
            }
        }

        private bool interactable
        {
            // PORTED_RVA: 0x904a4b8
            get => _InputField.interactable;
            // PORTED_RVA: 0x904a4d0
            set => _InputField.interactable = value;
        }

        private bool MultiLine
        {
            // PORTED_RVA: 0x904a4ec
            get => _InputField.multiLine;
            // PORTED_RVA: 0x904a504
            set => _InputField.lineType = value ? InputField.LineType.MultiLineNewline : InputField.LineType.SingleLine;
        }

        // PORTED_RVA: 0x904a528
        private void Awake()
        {
            _RT = transform as RectTransform;
            _RT.pivot = new Vector2(0f, 1f);

            for (int i = 0; i < transform.childCount; i++)
            {
                var ch = transform.GetChild(i);
                if (!_InputField)
                    _InputField = ch.GetComponent<InputField>();
                if (!_Text)
                    _Text = ch.GetComponent<TableViewText>();
            }

            if (!_InputField)
                throw new OSAException("TableView: no " + typeof(InputField).Name + " component found in direct children");
            if (!_Text)
                throw new OSAException("TableView: no " + typeof(TableViewText).Name + " component field found in direct children");
            if (!_InputField.textComponent)
                throw new OSAException("TableView: the " + typeof(InputField).Name + " has no text component specified");

            var inputFieldLE = _InputField.GetComponent<LayoutElement>();
            if (!inputFieldLE)
                inputFieldLE = _InputField.gameObject.AddComponent<LayoutElement>();
            inputFieldLE.ignoreLayout = true;
            (inputFieldLE.transform as RectTransform).MatchParentSize(true);

            _TextLayoutElement = _Text.GetComponent<LayoutElement>();
            if (!_TextLayoutElement)
                _TextLayoutElement = _Text.gameObject.AddComponent<LayoutElement>();
            _TextLayoutElement.preferredWidth = -1f;
            _TextLayoutElement.preferredHeight = -1f;
            _TextLayoutElement.flexibleWidth = -1f;
            _TextLayoutElement.flexibleHeight = -1f;

            var hlg = GetComponent<HorizontalLayoutGroup>();
            if (!hlg)
                hlg = gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;

            var csf = GetComponent<ContentSizeFitter>();
            if (!csf)
                csf = gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _InputField.onValueChanged.AddListener(UpdateSizeControllerText);
            _InputField.onEndEdit.AddListener(OnEndEdit);
        }

        // PORTED_RVA: 0x904ad14
        private void OnDestroy()
        {
            if (_InputField)
                _InputField.onValueChanged.RemoveListener(UpdateSizeControllerText);
        }

        // PORTED_RVA: 0x904adfc
        public void ShowFloating(RectTransform atParent, string initialText, bool multiLine, Action<string> onEndEdit, Action onCancel)
        {
            _CurrentEndEditCallback = null;
            _CurrentCancelCallback = null;
            gameObject.SetActive(true);
            _CurrentEndEditCallback = onEndEdit;
            _CurrentCancelCallback = onCancel;

            var rect = atParent.rect;
            _RT.position = atParent.position;

            _TextLayoutElement.preferredWidth = rect.width;
            _TextLayoutElement.minWidth = rect.width;
            _TextLayoutElement.preferredHeight = rect.height;
            _TextLayoutElement.minHeight = rect.height;

            _RT.TryClampPositionToParentBoundary();
            MultiLine = multiLine;
            ActivateInputField();
            text = initialText;
        }

        // PORTED_RVA: 0x904b000
        public void Hide()
        {
            _CurrentEndEditCallback = null;
            var cancelCb = _CurrentCancelCallback;
            _CurrentCancelCallback = null;

            bool deactivated = false;
            if (_InputField && _InputField.isActiveAndEnabled && _InputField.isFocused)
            {
                DeactivateInputField();
                deactivated = true;
            }

            gameObject.SetActive(false);

            if (deactivated && cancelCb != null)
                cancelCb();
        }

        // PORTED_RVA: 0x904afe8
        private void ActivateInputField()
        {
            _InputField.ActivateInputField();
        }

        // PORTED_RVA: 0x904b114
        private void DeactivateInputField()
        {
            _InputField.DeactivateInputField();
        }

        // PORTED_RVA: 0x904a40c
        private void UpdateSizeControllerText(string _)
        {
            _Text.text = _InputField.text;
        }

        // PORTED_RVA: 0x904b12c
        private void OnEndEdit(string text)
        {
            var cb = _CurrentEndEditCallback;
            Hide();
            if (cb != null)
                cb(text);
        }

        // PORTED_RVA: 0x904b16c
        public TableViewTextInputController()
        {
        }
    }
}
