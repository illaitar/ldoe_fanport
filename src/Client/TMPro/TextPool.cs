// PORTED_CLASS: TMPro.TextPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace TMPro
{
    public class TextPool : MonoBehaviour
    {
        private const char _prewarmCharacter = '0';

        [SerializeField]
        public int SmallSize;

        [SerializeField]
        private TextMeshProUGUI _referenceText;

        [SerializeField]
        private int _amount;

        [SerializeField]
        private List<TextMeshProUGUI> _cache;

        [Header("Prewarm")]
        [SerializeField]
        private bool _prewarmMeshes;

        [SerializeField]
        private int _bigPrewarmSize;

        private int _cacheIndex;
        private readonly Queue<TextPoolItem> _queueToRelease;
        private readonly List<Stack<TextPoolItem>> _queueSmall;
        private readonly Stack<TextPoolItem> _queueBig;
        private Transform _rootTransform;
        private bool _editorMode;

        public static TextPool Instance
        {
            // PORTED_RVA: 0x44ccc54
            get;
            // PORTED_RVA: 0x44ccc9c
            private set;
        }

        // PORTED_RVA: 0x44ce8f0
        public TextPool()
        {
            _cache = new List<TextMeshProUGUI>();
            _prewarmMeshes = true;
            _bigPrewarmSize = 16;
            _queueToRelease = new Queue<TextPoolItem>();
            _queueSmall = new List<Stack<TextPoolItem>>();
            _queueBig = new Stack<TextPoolItem>();
        }

        // PORTED_RVA: 0x44cccf4
        private void Awake()
        {
            _rootTransform = transform;
            Instance = this;
            _editorMode = false;
            if (_rootTransform.childCount > 0 || _cache.Count == 0)
            {
                Init();
            }
        }

        // PORTED_RVA: 0x44cd020
        public void Clear()
        {
            _rootTransform = transform;
            Instance = this;
            while (_rootTransform.childCount > 0)
            {
                Object.DestroyImmediate(_rootTransform.GetChild(0).gameObject);
            }

            _cache.Clear();
            _queueSmall.Clear();
            _queueBig.Clear();
            _queueToRelease.Clear();
            _cacheIndex = 0;
        }

        // PORTED_RVA: 0x44cd1f8
        public void FillPool()
        {
            _editorMode = true;
            Init();
        }

        // PORTED_RVA: 0x44cd204
        public void ShowTextPoolStatistic()
        {
            _ = _queueSmall.Count;
        }

        // PORTED_RVA: 0x44ccdcc
        public void Init()
        {
            _rootTransform = transform;
            Instance = this;
            _cacheIndex = 0;
            _queueToRelease.Clear();
            _queueSmall.Clear();
            _queueBig.Clear();

            for (int i = 0; i <= SmallSize; i++)
            {
                _queueSmall.Add(new Stack<TextPoolItem>());
                for (int j = 0; j < _amount; j++)
                {
                    AddToQueue(i);
                }
            }

            for (int j = 0; j <= _amount; j++)
            {
                AddToQueue(SmallSize + 1);
            }
        }

        // PORTED_RVA: 0x44cc01c
        public TextPoolItem GetText(MonoBehaviour owner, int size, bool fromPool = true)
        {
            TextPoolItem item;
            if (!fromPool)
            {
                item = InstantiateItem(size, false);
            }
            else
            {
                if (_queueSmall.Count == 0 && _queueBig.Count == 0 && _queueToRelease.Count == 0)
                {
                    Init();
                }

                Stack<TextPoolItem> stack = (size < 0 || size > SmallSize)
                    ? _queueBig
                    : _queueSmall[size];

                if (stack.Count > 0)
                {
                    item = stack.Pop();
                }
                else
                {
                    item = InstantiateItem(size, true);
                }
            }

            item.Prepare();
            return item;
        }

        // PORTED_RVA: 0x44cd570
        private static string GetInScenePath(Transform transform)
        {
            List<string> list = new List<string>();
            list.Add(transform.name);
            Transform current = transform;
            while (current != transform.root)
            {
                current = current.parent;
                list.Add(current.name);
            }

            StringBuilder sb = new StringBuilder();
            foreach (string name in list.AsEnumerable().Reverse())
            {
                sb.Append("\\" + name);
            }

            return sb.ToString().TrimStart('\\');
        }

        // PORTED_RVA: 0x44cc4ec
        public void Release(TextPoolItem poolItem)
        {
            if (poolItem == null)
            {
                return;
            }

            if (!poolItem.FromPool)
            {
                poolItem.Destroy();
                return;
            }

            _queueToRelease.Enqueue(poolItem);
        }

        // PORTED_RVA: 0x44cd248
        private void AddToQueue(int size)
        {
            TextPoolItem item = InstantiateItem(size, true);
            Stack<TextPoolItem> stack = size > SmallSize ? _queueBig : _queueSmall[size];
            stack.Push(item);
            if (_editorMode)
            {
                _cache.Add(item.Text);
            }
        }

        // PORTED_RVA: 0x44cd380
        private TextPoolItem InstantiateItem(int size, bool fromPool)
        {
            TextMeshProUGUI text;
            if (fromPool && _cacheIndex < _cache.Count && !_cache[_cacheIndex].IsDestroyed())
            {
                text = _cache[_cacheIndex];
                _cacheIndex++;
            }
            else
            {
                text = Object.Instantiate(_referenceText, _rootTransform, false);
            }

            ApplyRectTransformPropertiesToTMP(_referenceText.rectTransform, text.rectTransform);
            ResetTextStyle(text);
            if (_prewarmMeshes)
            {
                PrewarmText(text, GetPrewarmCapacity(size));
            }
            else
            {
                text.maxVisibleCharacters = 0;
                text.enabled = false;
            }

            return new TextPoolItem(text, fromPool, size);
        }

        // PORTED_RVA: 0x44ce398
        private int GetPrewarmCapacity(int size)
        {
            if (size < 0 || size > SmallSize)
            {
                int cap = SmallSize + 1;
                return _bigPrewarmSize >= cap ? _bigPrewarmSize : cap;
            }

            return size >= 2 ? size : 1;
        }

        // PORTED_RVA: 0x44ce3c8
        private void PrewarmText(TextMeshProUGUI text, int capacity)
        {
            if (capacity <= 0 || text == null)
            {
                return;
            }

            bool wasActive = text.gameObject.activeSelf;
            if (!wasActive)
            {
                text.gameObject.SetActive(true);
            }

            text.enabled = true;
            text.maxVisibleCharacters = int.MaxValue;
            text.text = new string(_prewarmCharacter, capacity);
            text.ForceMeshUpdate(true, true);
            text.maxVisibleCharacters = 0;
            text.enabled = false;
            if (!wasActive)
            {
                text.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x44ce538
        private void LateUpdate()
        {
            while (_queueToRelease.Count > 0)
            {
                TextPoolItem item = _queueToRelease.Dequeue();
                int size = item.Size;
                if (!item.Text.IsDestroyed())
                {
                    if (!item.Text.richText)
                    {
                        item.Text.richText = true;
                    }

                    item.Release();
                    item.Text.transform.SetParent(_rootTransform, false);
                    ApplyRectTransformPropertiesToTMP(_referenceText.rectTransform, item.Text.rectTransform);
                    ResetTextStyle(item.Text);

                    if (size < 0 || size > SmallSize)
                    {
                        _queueBig.Push(item);
                    }
                    else
                    {
                        _queueSmall[size].Push(item);
                    }
                }
                else
                {
                    item.Release();
                }
            }
        }

        // PORTED_RVA: 0x44cda68
        private void ApplyRectTransformPropertiesToTMP(RectTransform ownerTransform, RectTransform transform)
        {
            if (transform.anchoredPosition3D != ownerTransform.anchoredPosition3D)
            {
                transform.anchoredPosition3D = ownerTransform.anchoredPosition3D;
            }

            if (transform.pivot != ownerTransform.pivot)
            {
                transform.pivot = ownerTransform.pivot;
            }

            if (transform.rotation != ownerTransform.rotation)
            {
                transform.rotation = ownerTransform.rotation;
            }

            if (transform.localScale != ownerTransform.localScale)
            {
                transform.localScale = ownerTransform.localScale;
            }

            if (transform.sizeDelta != ownerTransform.sizeDelta)
            {
                transform.sizeDelta = ownerTransform.sizeDelta;
            }
        }

        // PORTED_RVA: 0x44cdca0
        public void ResetTextStyle(TextMeshProUGUI text)
        {
            if (text.fontSize != _referenceText.fontSize)
            {
                text.fontSize = _referenceText.fontSize;
            }

            if (text.enableAutoSizing != _referenceText.enableAutoSizing)
            {
                text.enableAutoSizing = _referenceText.enableAutoSizing;
            }

            if (text.fontSizeMin != _referenceText.fontSizeMin)
            {
                text.fontSizeMin = _referenceText.fontSizeMin;
            }

            if (text.fontSizeMax != _referenceText.fontSizeMax)
            {
                text.fontSizeMax = _referenceText.fontSizeMax;
            }

            if (text.characterWidthAdjustment != _referenceText.characterWidthAdjustment)
            {
                text.characterWidthAdjustment = _referenceText.characterWidthAdjustment;
            }

            if (text.lineSpacingAdjustment != _referenceText.lineSpacingAdjustment)
            {
                text.lineSpacingAdjustment = _referenceText.lineSpacingAdjustment;
            }

            if (text.fontStyle != _referenceText.fontStyle)
            {
                text.fontStyle = _referenceText.fontStyle;
            }

            if (text.color != _referenceText.color)
            {
                text.color = _referenceText.color;
            }

            if (text.alignment != _referenceText.alignment)
            {
                text.alignment = _referenceText.alignment;
            }

            if (text.characterSpacing != _referenceText.characterSpacing)
            {
                text.characterSpacing = _referenceText.characterSpacing;
            }

            if (text.wordSpacing != _referenceText.wordSpacing)
            {
                text.wordSpacing = _referenceText.wordSpacing;
            }

            if (text.lineSpacing != _referenceText.lineSpacing)
            {
                text.lineSpacing = _referenceText.lineSpacing;
            }

            if (text.paragraphSpacing != _referenceText.paragraphSpacing)
            {
                text.paragraphSpacing = _referenceText.paragraphSpacing;
            }

            if (text.font != _referenceText.font)
            {
                text.font = _referenceText.font;
            }

            if (text.enableVertexGradient != _referenceText.enableVertexGradient)
            {
                text.enableVertexGradient = _referenceText.enableVertexGradient;
            }

            VertexGradient g1 = text.colorGradient;
            VertexGradient g2 = _referenceText.colorGradient;
            if (g1.bottomLeft != g2.bottomLeft || g1.topLeft != g2.topLeft || g1.bottomRight != g2.bottomRight || g1.topRight != g2.topRight)
            {
                text.colorGradient = _referenceText.colorGradient;
            }

            if (_referenceText.fontSharedMaterial != null && text.fontSharedMaterial != _referenceText.fontSharedMaterial)
            {
                text.fontSharedMaterial = _referenceText.fontSharedMaterial;
            }

            if (text.raycastTarget != _referenceText.raycastTarget)
            {
                text.raycastTarget = _referenceText.raycastTarget;
            }

            if (text.isRightToLeftText != _referenceText.isRightToLeftText)
            {
                text.isRightToLeftText = _referenceText.isRightToLeftText;
            }

            if (text.textWrappingMode != _referenceText.textWrappingMode)
            {
                text.textWrappingMode = _referenceText.textWrappingMode;
            }

            if (text.overflowMode != _referenceText.overflowMode)
            {
                text.overflowMode = _referenceText.overflowMode;
            }

            if (text.margin != _referenceText.margin)
            {
                text.margin = _referenceText.margin;
            }
        }

        // PORTED_RVA: 0x44ce808
        public static void SceneUnload()
        {
        }

        // PORTED_RVA: 0x44ce80c
        private int GetSize(TextMeshProUGUI text)
        {
            if (text != null && text.textInfo != null)
            {
                return text.textInfo.characterCount;
            }

            return 0;
        }

        // PORTED_RVA: 0x44ce8a4
        private static void ResetStatics()
        {
            Instance = null;
        }
    }
}
