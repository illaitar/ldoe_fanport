// PORTED_CLASS: UnityEngine.UI.Extensions.AutoCompleteComboBox
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("UI/Extensions/AutoComplete ComboBox")]
    public class AutoCompleteComboBox : MonoBehaviour
    {
        public Color disabledTextColor;

        public List<string> AvailableOptions;

        public Action<int> OnSelectionChanged;

        private bool _isPanelActive;

        private bool _hasDrawnOnce;

        private InputField _mainInput;

        private RectTransform _inputRT;

        private RectTransform _rectTransform;

        private RectTransform _overlayRT;

        private RectTransform _scrollPanelRT;

        private RectTransform _scrollBarRT;

        private RectTransform _slidingAreaRT;

        private RectTransform _itemsPanelRT;

        private Canvas _canvas;

        private RectTransform _canvasRT;

        private ScrollRect _scrollRect;

        private List<string> _panelItems;

        private List<string> _prunedPanelItems;

        private Dictionary<string, GameObject> panelObjects;

        private GameObject itemTemplate;

        [SerializeField]
        private float _scrollBarWidth = 20f;

        [SerializeField]
        private int _itemsToDisplay;

        public DropDownListItem SelectedItem
        {
            // PORTED_RVA: 0x9552ab0
            get;
            // PORTED_RVA: 0x9552ab8
            private set;
        }

        public string Text
        {
            // PORTED_RVA: 0x9552ac0
            get;
            // PORTED_RVA: 0x9552ac8
            private set;
        }

        public float ScrollBarWidth
        {
            // PORTED_RVA: 0x9552ad0
            get => _scrollBarWidth;
            // PORTED_RVA: 0x9552ad8
            set
            {
                _scrollBarWidth = value;
                RedrawPanel();
            }
        }

        public int ItemsToDisplay
        {
            // PORTED_RVA: 0x9552e98
            get => _itemsToDisplay;
            // PORTED_RVA: 0x9552ea0
            set
            {
                _itemsToDisplay = value;
                RedrawPanel();
            }
        }

        // PORTED_RVA: 0x9552ea8
        public void Awake()
        {
            Initialize();
        }

        // PORTED_RVA: 0x9552eac
        private bool Initialize()
        {
            bool result = true;
            try
            {
                _rectTransform = GetComponent<RectTransform>();
                _inputRT = _rectTransform.Find("InputField").GetComponent<RectTransform>();
                _mainInput = _inputRT.GetComponent<InputField>();
                _overlayRT = _rectTransform.Find("Overlay").GetComponent<RectTransform>();
                _overlayRT.gameObject.SetActive(false);
                _scrollPanelRT = _overlayRT.Find("ScrollPanel").GetComponent<RectTransform>();
                _scrollBarRT = _scrollPanelRT.Find("Scrollbar").GetComponent<RectTransform>();
                _slidingAreaRT = _scrollBarRT.Find("SlidingArea").GetComponent<RectTransform>();
                _itemsPanelRT = _scrollPanelRT.Find("Items").GetComponent<RectTransform>();
                _canvas = GetComponentInParent<Canvas>();
                _canvasRT = _canvas.GetComponent<RectTransform>();
                _scrollRect = _scrollPanelRT.GetComponent<ScrollRect>();
                _scrollRect.scrollSensitivity = _rectTransform.sizeDelta.y / 2f;
                _scrollRect.movementType = ScrollRect.MovementType.Clamped;
                _scrollRect.content = _itemsPanelRT;
                itemTemplate = _rectTransform.Find("ItemTemplate").gameObject;
                itemTemplate.SetActive(false);
            }
            catch (NullReferenceException exception)
            {
                Debug.LogException(exception);
                Debug.LogError("Something is setup incorrectly with the dropdownlist component causing a Null Refernece Exception");
                result = false;
            }
            panelObjects = new Dictionary<string, GameObject>();
            _prunedPanelItems = new List<string>();
            _panelItems = AvailableOptions.ToList();
            RebuildPanel();
            return result;
        }

        // PORTED_RVA: 0x95534b8
        // PORTED_RVA: 0x9553c30
        // PORTED_RVA: 0x955428c
        private void RebuildPanel()
        {
            _panelItems.Clear();
            foreach (string availableOption in AvailableOptions)
            {
                _panelItems.Add(availableOption.ToLower());
            }
            _panelItems.Sort();
            _prunedPanelItems.Clear();
            List<GameObject> list = new List<GameObject>(panelObjects.Values);
            panelObjects.Clear();
            int num = 0;
            while (list.Count < AvailableOptions.Count)
            {
                GameObject gameObject = Object.Instantiate(itemTemplate);
                gameObject.name = "Item " + num;
                gameObject.transform.SetParent(_itemsPanelRT, false);
                list.Add(gameObject);
                num++;
            }
            for (int i = 0; i < list.Count; i++)
            {
                list[i].SetActive(i <= AvailableOptions.Count);
                if (i < AvailableOptions.Count)
                {
                    list[i].name = "Item " + i + " " + _panelItems[i];
                    list[i].transform.Find("Text").GetComponent<Text>().text = _panelItems[i];
                    Button component = list[i].GetComponent<Button>();
                    component.onClick.RemoveAllListeners();
                    string textOfItem = _panelItems[i];
                    component.onClick.AddListener(delegate
                    {
                        OnItemClicked(textOfItem);
                    });
                    panelObjects[_panelItems[i]] = list[i];
                }
            }
        }

        // PORTED_RVA: 0x9553c38
        private void OnItemClicked(string item)
        {
            Text = item;
            _mainInput.text = Text;
            ToggleDropdownPanel(true);
        }

        // PORTED_RVA: 0x9552ae0
        private void RedrawPanel()
        {
            float num = (_panelItems.Count > ItemsToDisplay) ? _scrollBarWidth : 0f;
            _scrollBarRT.gameObject.SetActive(_panelItems.Count > ItemsToDisplay);
            if (!_hasDrawnOnce || _rectTransform.sizeDelta != _inputRT.sizeDelta)
            {
                _hasDrawnOnce = true;
                _inputRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _rectTransform.sizeDelta.x);
                _inputRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _rectTransform.sizeDelta.y);
                _scrollPanelRT.SetParent(transform, true);
                _scrollPanelRT.anchoredPosition = new Vector2(0f, 0f - _rectTransform.sizeDelta.y);
                _overlayRT.SetParent(_canvas.transform, false);
                _overlayRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _canvasRT.sizeDelta.x);
                _overlayRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _canvasRT.sizeDelta.y);
                _overlayRT.SetParent(transform, true);
                _scrollPanelRT.SetParent(_overlayRT, true);
            }
            if (_panelItems.Count >= 1)
            {
                float num2 = _rectTransform.sizeDelta.y * (float)Mathf.Min(_itemsToDisplay, _panelItems.Count);
                _scrollPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
                _scrollPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _rectTransform.sizeDelta.x);
                _itemsPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _scrollPanelRT.sizeDelta.x - num - 5f);
                _itemsPanelRT.anchoredPosition = new Vector2(5f, 0f);
                _scrollBarRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
                _scrollBarRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
                _slidingAreaRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
                _slidingAreaRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2 - _scrollBarRT.sizeDelta.x);
            }
        }

        // PORTED_RVA: 0x9553ce4
        public void OnValueChanged(string currText)
        {
            Text = currText;
            PruneItems(currText);
            RedrawPanel();
            if (_panelItems.Count == 0)
            {
                _isPanelActive = true;
                ToggleDropdownPanel(false);
            }
            else if (!_isPanelActive)
            {
                ToggleDropdownPanel(false);
            }
        }

        // PORTED_RVA: 0x9553c80
        public void ToggleDropdownPanel(bool directClick)
        {
            _isPanelActive = !_isPanelActive;
            _overlayRT.gameObject.SetActive(_isPanelActive);
            if (_isPanelActive)
            {
                transform.SetAsLastSibling();
            }
        }

        // PORTED_RVA: 0x9553d7c
        // PORTED_RVA: 0x9554274
        // PORTED_RVA: 0x95542a8
        // PORTED_RVA: 0x95542f4
        private void PruneItems(string currText)
        {
            List<string> second = _panelItems.Where((string x) => x.ToLower().Contains(currText.ToLower())).ToList();
            foreach (string item in _panelItems.Except(second).ToList())
            {
                panelObjects[item].SetActive(false);
                _panelItems.Remove(item);
                _prunedPanelItems.Add(item);
            }
            foreach (string item2 in _prunedPanelItems.Where((string x) => x.ToLower().Contains(currText)).ToList())
            {
                panelObjects[item2].SetActive(true);
                _panelItems.Add(item2);
                _prunedPanelItems.Remove(item2);
            }
        }

        // PORTED_RVA: 0x955427c
        public AutoCompleteComboBox()
        {
        }
    }
}
