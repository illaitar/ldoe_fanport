// PORTED_CLASS: TMPro.CustomText
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TMPro
{
    public class CustomText : UIBehaviour, ILayoutElement
    {
        [SerializeField]
        private TextMeshProUGUI _linkedTMP;

        [SerializeField]
        private bool _serializeRichTextProperty;

        [SerializeField]
        private float _maxTextWidth;

        [SerializeField]
        private bool _isTextObjectScaleRuntime;

        private TextPoolItem _poolItem;

        [HideInInspector]
        [SerializeField]
        protected Material m_Material;

        [HideInInspector]
        [SerializeField]
        private bool m_RaycastTarget;

        [HideInInspector]
        [SerializeField]
        private bool m_isRichText;

        [HideInInspector]
        [SerializeField]
        protected string m_text;

        [HideInInspector]
        [SerializeField]
        protected bool m_isRightToLeft;

        [HideInInspector]
        [SerializeField]
        protected TMP_FontAsset m_fontAsset;

        [HideInInspector]
        [SerializeField]
        protected Material m_sharedMaterial;

        [HideInInspector]
        [SerializeField]
        protected Material m_fontMaterial;

        [SerializeField]
        protected Color m_fontColor;

        [HideInInspector]
        [SerializeField]
        protected bool m_enableVertexGradient;

        [HideInInspector]
        [SerializeField]
        protected VertexGradient m_fontColorGradient;

        [HideInInspector]
        [SerializeField]
        protected float m_fontSize;

        [HideInInspector]
        [SerializeField]
        protected bool m_enableAutoSizing;

        [HideInInspector]
        [SerializeField]
        protected float m_fontSizeMin;

        [HideInInspector]
        [SerializeField]
        protected float m_fontSizeMax;

        [HideInInspector]
        [SerializeField]
        protected FontStyles m_fontStyle;

        [HideInInspector]
        [SerializeField]
        protected TextAlignmentOptions m_textAlignment;

        [HideInInspector]
        [SerializeField]
        private bool m_isAlignmentEnumConverted;

        [HideInInspector]
        [SerializeField]
        protected float m_characterSpacing;

        [HideInInspector]
        [SerializeField]
        protected float m_wordSpacing;

        [HideInInspector]
        [SerializeField]
        protected float m_lineSpacing;

        [HideInInspector]
        [SerializeField]
        protected float m_lineSpacingMax;

        [HideInInspector]
        [SerializeField]
        protected float m_paragraphSpacing;

        [HideInInspector]
        [SerializeField]
        protected float m_charWidthMaxAdj;

        [HideInInspector]
        [SerializeField]
        protected bool m_enableWordWrapping;

        [HideInInspector]
        [SerializeField]
        protected TextOverflowModes m_overflowMode;

        [HideInInspector]
        [SerializeField]
        protected Vector4 m_margin;

        protected RectTransform m_rectTransform;

        // PORTED_RVA: 0x44ccad4
        public CustomText()
        {
            m_RaycastTarget = true;
            m_fontColor = Color.white;
            m_fontColorGradient = new VertexGradient(Color.white);
            m_fontSize = 36f;
            m_textAlignment = TextAlignmentOptions.TopLeft;
            m_margin = Vector4.zero;
        }

        public virtual Material material
        {
            // PORTED_RVA: 0x44c9f28
            get
            {
                if (_linkedTMP != null)
                {
                    return _linkedTMP.material;
                }

                if (m_Material != null)
                {
                    return m_Material;
                }

                return Graphic.defaultGraphicMaterial;
            }
            // PORTED_RVA: 0x44ca014
            set
            {
                if (m_Material == value)
                {
                    return;
                }

                if (_linkedTMP != null)
                {
                    _linkedTMP.material = value;
                }

                m_Material = value;
            }
        }

        public virtual bool raycastTarget
        {
            // PORTED_RVA: 0x44ca0f0
            get
            {
                if (_linkedTMP != null)
                {
                    return _linkedTMP.raycastTarget;
                }

                return m_RaycastTarget;
            }
            // PORTED_RVA: 0x44ca180
            set
            {
                m_RaycastTarget = false;
                if (_linkedTMP != null)
                {
                    _linkedTMP.raycastTarget = m_RaycastTarget;
                }
            }
        }

        public virtual bool richText
        {
            // PORTED_RVA: 0x44ca214
            get
            {
                if (_linkedTMP != null)
                {
                    return _linkedTMP.richText;
                }

                return m_isRichText;
            }
            // PORTED_RVA: 0x44ca298
            set
            {
                if (m_isRichText == value)
                {
                    return;
                }

                if (_linkedTMP != null)
                {
                    _linkedTMP.richText = value;
                    m_isRichText = value;
                    MarkLayoutForRebuildIfNeeded();
                    return;
                }

                m_isRichText = value;
            }
        }

        public string text
        {
            // PORTED_RVA: 0x44ca42c
            get => m_text;
            // PORTED_RVA: 0x44c7934
            set
            {
                if (m_text == value)
                {
                    return;
                }

                if (!string.IsNullOrEmpty(value) && value[0] == '\0')
                {
                    value = string.Empty;
                }

                if (NeedRebindPooledText(value))
                {
                    RebindPooledText(value);
                }
                else
                {
                    m_text = value;
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.SetText(value);
                    }
                    else
                    {
                        return;
                    }
                }

                MarkLayoutForRebuildIfNeeded();
            }
        }

        public bool isRightToLeftText
        {
            // PORTED_RVA: 0x44ca5e0
            get => m_isRightToLeft;
            // PORTED_RVA: 0x44c9c60
            set
            {
                if (m_isRightToLeft != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.isRightToLeftText = value;
                    }

                    m_isRightToLeft = value;
                }
            }
        }

        public TMP_FontAsset font
        {
            // PORTED_RVA: 0x44ca5e8
            get => m_fontAsset;
            // PORTED_RVA: 0x44c9af8
            set
            {
                if (m_fontAsset == value)
                {
                    return;
                }

                if (_linkedTMP != null)
                {
                    _linkedTMP.font = value;
                }

                m_fontAsset = value;
            }
        }

        public virtual Material fontSharedMaterial
        {
            // PORTED_RVA: 0x44ca5f0
            get => m_sharedMaterial;
            // PORTED_RVA: 0x44ca5f8
            set
            {
                if (m_sharedMaterial == value)
                {
                    return;
                }

                if (_linkedTMP != null)
                {
                    _linkedTMP.fontSharedMaterial = value;
                }

                m_sharedMaterial = value;
            }
        }

        public Material fontMaterial
        {
            // PORTED_RVA: 0x44ca6d4
            get => m_fontMaterial;
            // PORTED_RVA: 0x44ca6dc
            set
            {
                if (m_sharedMaterial != null && m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
                {
                    return;
                }

                if (_linkedTMP != null)
                {
                    _linkedTMP.fontMaterial = value;
                }

                m_sharedMaterial = value;
            }
        }

        public Color color
        {
            // PORTED_RVA: 0x44ca7dc
            get => m_fontColor;
            // PORTED_RVA: 0x44ca7e8
            set
            {
                if (m_fontColor != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.color = value;
                    }

                    m_fontColor = value;
                }
            }
        }

        public bool enableVertexGradient
        {
            // PORTED_RVA: 0x44ca8e8
            get => m_enableVertexGradient;
            // PORTED_RVA: 0x44ca8f0
            set
            {
                if (m_enableVertexGradient != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.enableVertexGradient = value;
                    }

                    m_enableVertexGradient = value;
                }
            }
        }

        public VertexGradient colorGradient
        {
            // PORTED_RVA: 0x44ca990
            get => m_fontColorGradient;
            // PORTED_RVA: 0x44ca9ac
            set
            {
                if (_linkedTMP != null)
                {
                    _linkedTMP.colorGradient = value;
                }

                m_fontColorGradient = value;
            }
        }

        public float fontSize
        {
            // PORTED_RVA: 0x44caaa0
            get => m_fontSize;
            // PORTED_RVA: 0x44caaa8
            set
            {
                if (m_fontSize != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.fontSize = value;
                    }

                    m_fontSize = value;
                }
            }
        }

        public bool enableAutoSizing
        {
            // PORTED_RVA: 0x44cab44
            get => m_enableAutoSizing;
            // PORTED_RVA: 0x44cab4c
            set
            {
                if (m_enableAutoSizing != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.enableAutoSizing = value;
                    }

                    m_enableAutoSizing = value;
                }
            }
        }

        public float fontSizeMin
        {
            // PORTED_RVA: 0x44cabec
            get => m_fontSizeMin;
            // PORTED_RVA: 0x44cabf4
            set
            {
                if (m_fontSizeMin != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.fontSizeMin = value;
                    }

                    m_fontSizeMin = value;
                }
            }
        }

        public float fontSizeMax
        {
            // PORTED_RVA: 0x44cac90
            get => m_fontSizeMax;
            // PORTED_RVA: 0x44cac98
            set
            {
                if (m_fontSizeMax != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.fontSizeMax = value;
                    }

                    m_fontSizeMax = value;
                }
            }
        }

        public FontStyles fontStyle
        {
            // PORTED_RVA: 0x44cad34
            get => m_fontStyle;
            // PORTED_RVA: 0x44cad3c
            set
            {
                if (m_fontStyle != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.fontStyle = value;
                    }

                    m_fontStyle = value;
                }
            }
        }

        public TextAlignmentOptions alignment
        {
            // PORTED_RVA: 0x44cadd0
            get => m_textAlignment;
            // PORTED_RVA: 0x44c9bcc
            set
            {
                if (m_textAlignment != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.alignment = value;
                    }

                    m_textAlignment = value;
                }
            }
        }

        public float characterSpacing
        {
            // PORTED_RVA: 0x44cadd8
            get => m_characterSpacing;
            // PORTED_RVA: 0x44cade0
            set
            {
                if (m_characterSpacing != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.characterSpacing = value;
                    }

                    m_characterSpacing = value;
                }
            }
        }

        public float wordSpacing
        {
            // PORTED_RVA: 0x44cae7c
            get => m_wordSpacing;
            // PORTED_RVA: 0x44cae84
            set
            {
                if (m_wordSpacing != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.wordSpacing = value;
                    }

                    m_wordSpacing = value;
                }
            }
        }

        public float lineSpacing
        {
            // PORTED_RVA: 0x44caf20
            get => m_lineSpacing;
            // PORTED_RVA: 0x44caf28
            set
            {
                if (m_lineSpacing != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.lineSpacing = value;
                    }

                    m_lineSpacing = value;
                }
            }
        }

        public float lineSpacingAdjustment
        {
            // PORTED_RVA: 0x44cafc4
            get => m_lineSpacingMax;
            // PORTED_RVA: 0x44cafcc
            set
            {
                if (m_lineSpacingMax != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.lineSpacingAdjustment = value;
                    }

                    m_lineSpacingMax = value;
                }
            }
        }

        public float paragraphSpacing
        {
            // PORTED_RVA: 0x44cb068
            get => m_paragraphSpacing;
            // PORTED_RVA: 0x44cb070
            set
            {
                if (m_paragraphSpacing != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.paragraphSpacing = value;
                    }

                    m_paragraphSpacing = value;
                }
            }
        }

        public float characterWidthAdjustment
        {
            // PORTED_RVA: 0x44cb10c
            get => m_charWidthMaxAdj;
            // PORTED_RVA: 0x44cb114
            set
            {
                if (m_charWidthMaxAdj != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.characterWidthAdjustment = value;
                    }

                    m_charWidthMaxAdj = value;
                }
            }
        }

        public bool enableWordWrapping
        {
            // PORTED_RVA: 0x44cb1b0
            get => m_enableWordWrapping;
            // PORTED_RVA: 0x44cb1b8
            set
            {
                if (m_enableWordWrapping != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.enableWordWrapping = value;
                    }

                    m_enableWordWrapping = value;
                }
            }
        }

        public TextOverflowModes overflowMode
        {
            // PORTED_RVA: 0x44cb258
            get => m_overflowMode;
            // PORTED_RVA: 0x44cb260
            set
            {
                if (m_overflowMode != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.overflowMode = value;
                    }

                    m_overflowMode = value;
                }
            }
        }

        public virtual Vector4 margin
        {
            // PORTED_RVA: 0x44cb2f4
            get => m_margin;
            // PORTED_RVA: 0x44cb308
            set
            {
                if (m_margin != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.margin = value;
                    }

                    m_margin = value;
                }
            }
        }

        public RectTransform rectTransform
        {
            // PORTED_RVA: 0x44cb418
            get
            {
                if (m_rectTransform == null)
                {
                    m_rectTransform = GetComponent<RectTransform>();
                }

                return m_rectTransform;
            }
        }

        public Bounds textBounds
        {
            // PORTED_RVA: 0x44cb4b4
            get
            {
                if (_linkedTMP != null)
                {
                    return _linkedTMP.textBounds;
                }

                return default(Bounds);
            }
        }

        public float alpha
        {
            // PORTED_RVA: 0x44cb564
            get => m_fontColor.a;
            // PORTED_RVA: 0x44cb56c
            set
            {
                if (m_fontColor.a != value)
                {
                    if (_linkedTMP != null)
                    {
                        _linkedTMP.alpha = value;
                        color = _linkedTMP.color;
                    }
                    else
                    {
                        m_fontColor.a = value;
                    }
                }
            }
        }

        public float minWidth
        {
            // PORTED_RVA: 0x44cc744
            get => _linkedTMP != null ? _linkedTMP.minWidth : 0f;
        }

        public float preferredWidth
        {
            // PORTED_RVA: 0x44cc7c0
            get => _linkedTMP != null ? _linkedTMP.preferredWidth : 0f;
        }

        public float flexibleWidth
        {
            // PORTED_RVA: 0x44cc850
            get => _linkedTMP != null ? _linkedTMP.flexibleWidth : 0f;
        }

        public float minHeight
        {
            // PORTED_RVA: 0x44cc8cc
            get => _linkedTMP != null ? _linkedTMP.minHeight : 0f;
        }

        public float preferredHeight
        {
            // PORTED_RVA: 0x44cc948
            get => _linkedTMP != null ? _linkedTMP.preferredHeight : 0f;
        }

        public float flexibleHeight
        {
            // PORTED_RVA: 0x44cc9d8
            get => _linkedTMP != null ? _linkedTMP.flexibleHeight : 0f;
        }

        public int layoutPriority
        {
            // PORTED_RVA: 0x44cca54
            get => _linkedTMP != null ? _linkedTMP.layoutPriority : 0;
        }

        // PORTED_RVA: 0x44cb634
        public void ApplyToLinkedText(bool changeMaterial)
        {
            if (_linkedTMP == null)
            {
                return;
            }

            ConvertAligement();

            if (_linkedTMP.text != m_text)
            {
                _linkedTMP.SetText(m_text);
            }

            if (_linkedTMP.fontSize != m_fontSize)
            {
                _linkedTMP.fontSize = m_fontSize;
            }

            if (m_enableAutoSizing != _linkedTMP.enableAutoSizing)
            {
                _linkedTMP.enableAutoSizing = m_enableAutoSizing;
            }

            if (_linkedTMP.fontSizeMin != m_fontSizeMin)
            {
                _linkedTMP.fontSizeMin = m_fontSizeMin;
            }

            if (_linkedTMP.fontSizeMax != m_fontSizeMax)
            {
                _linkedTMP.fontSizeMax = m_fontSizeMax;
            }

            if (_linkedTMP.characterWidthAdjustment != m_charWidthMaxAdj)
            {
                _linkedTMP.characterWidthAdjustment = m_charWidthMaxAdj;
            }

            if (_linkedTMP.lineSpacingAdjustment != m_lineSpacingMax)
            {
                _linkedTMP.lineSpacingAdjustment = m_lineSpacingMax;
            }

            if (_linkedTMP.fontStyle != m_fontStyle)
            {
                _linkedTMP.fontStyle = m_fontStyle;
            }

            if (_linkedTMP.color != m_fontColor)
            {
                _linkedTMP.color = m_fontColor;
            }

            if (_linkedTMP.alignment != m_textAlignment)
            {
                _linkedTMP.alignment = m_textAlignment;
            }

            if (_linkedTMP.characterSpacing != m_characterSpacing)
            {
                _linkedTMP.characterSpacing = m_characterSpacing;
            }

            if (_linkedTMP.wordSpacing != m_wordSpacing)
            {
                _linkedTMP.wordSpacing = m_wordSpacing;
            }

            if (_linkedTMP.lineSpacing != m_lineSpacing)
            {
                _linkedTMP.lineSpacing = m_lineSpacing;
            }

            if (_linkedTMP.paragraphSpacing != m_paragraphSpacing)
            {
                _linkedTMP.paragraphSpacing = m_paragraphSpacing;
            }

            if (m_enableVertexGradient != _linkedTMP.enableVertexGradient)
            {
                _linkedTMP.enableVertexGradient = m_enableVertexGradient;
            }

            VertexGradient g1 = _linkedTMP.colorGradient;
            VertexGradient g2 = m_fontColorGradient;
            if (g1.bottomLeft != g2.bottomLeft || g1.topLeft != g2.topLeft || g1.bottomRight != g2.bottomRight || g1.topRight != g2.topRight)
            {
                _linkedTMP.colorGradient = m_fontColorGradient;
            }

            if (_linkedTMP.raycastTarget)
            {
                _linkedTMP.raycastTarget = false;
            }

            if (m_isRightToLeft != _linkedTMP.isRightToLeftText)
            {
                _linkedTMP.isRightToLeftText = m_isRightToLeft;
            }

            if (m_enableWordWrapping != _linkedTMP.enableWordWrapping)
            {
                _linkedTMP.enableWordWrapping = m_enableWordWrapping;
            }

            if (_linkedTMP.overflowMode != m_overflowMode)
            {
                _linkedTMP.overflowMode = m_overflowMode;
            }

            if (_linkedTMP.margin != m_margin)
            {
                _linkedTMP.margin = m_margin;
            }

            if (_serializeRichTextProperty && m_isRichText != _linkedTMP.richText)
            {
                _linkedTMP.richText = m_isRichText;
            }

            if (changeMaterial)
            {
                if (m_Material != null)
                {
                    _linkedTMP.material = m_Material;
                }

                if (m_sharedMaterial != null && _linkedTMP.fontSharedMaterial != m_sharedMaterial)
                {
                    _linkedTMP.fontSharedMaterial = m_sharedMaterial;
                }

                if (_linkedTMP.font != m_fontAsset)
                {
                    _linkedTMP.font = m_fontAsset;
                }
            }
        }

        // PORTED_RVA: 0x44cbcf0
        private void ConvertAligement()
        {
            if (!m_isAlignmentEnumConverted)
            {
                m_isAlignmentEnumConverted = true;
                m_textAlignment = TMP_Compatibility.ConvertTextAlignmentEnumValues(m_textAlignment);
            }
        }

        // PORTED_RVA: 0x44cbd24
        protected override void OnEnable()
        {
            FillText();
        }

        // PORTED_RVA: 0x44cbe98
        protected override void OnDisable()
        {
            ReleaseText();
        }

        // PORTED_RVA: 0x44cbf98
        public void Prepare()
        {
            if (gameObject.activeInHierarchy && enabled)
            {
                FillText();
            }
        }

        // PORTED_RVA: 0x44cbfe0
        public void Release()
        {
            ReleaseText();
        }

        // PORTED_RVA: 0x44cbd28
        private void FillText()
        {
            if (_linkedTMP == null)
            {
                _poolItem = TextPool.Instance.GetText(this, GetCurrentTextLength());
                _linkedTMP = _poolItem.Text;
                _linkedTMP.transform.SetParent(transform, false);
            }

            if (_isTextObjectScaleRuntime)
            {
                _linkedTMP.isTextObjectScaleStatic = false;
            }

            if (_poolItem != null)
            {
                ApplyToLinkedText(true);
                ApplyTextRect();
            }
        }

        // PORTED_RVA: 0x44cbfe4
        private int GetCurrentTextLength()
        {
            return string.IsNullOrEmpty(m_text) ? 0 : m_text.Length;
        }

        // PORTED_RVA: 0x44cc4b8
        private int GetTextLength(string value)
        {
            return string.IsNullOrEmpty(value) ? 0 : value.Length;
        }

        // PORTED_RVA: 0x44ca434
        private bool NeedRebindPooledText(string value)
        {
            if (_poolItem == null || TextPool.Instance == null)
            {
                return false;
            }

            int len = GetTextLength(value);
            if (_poolItem.Size >= 0 && _poolItem.Size <= TextPool.Instance.SmallSize)
            {
                return _poolItem.Size < len;
            }

            return false;
        }

        // PORTED_RVA: 0x44ca568
        private void RebindPooledText(string value)
        {
            ReleaseText();
            m_text = value;
            Prepare();
        }

        // PORTED_RVA: 0x44cbe9c
        private void ReleaseText()
        {
            if (_isTextObjectScaleRuntime && _linkedTMP != null)
            {
                _linkedTMP.isTextObjectScaleStatic = true;
            }

            if (_poolItem != null)
            {
                TextPool.Instance.Release(_poolItem);
                _poolItem = null;
                _linkedTMP = null;
            }
        }

        // PORTED_RVA: 0x44cc168
        private void ApplyTextRect()
        {
            RectTransform rt = _linkedTMP.rectTransform;
            if (rt.anchorMin != Vector2.zero ||
                rt.anchorMax != Vector2.one ||
                rt.anchoredPosition != Vector2.zero ||
                rt.sizeDelta != Vector2.zero ||
                rt.pivot != Vector2.one * 0.5f)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = Vector2.zero;
                rt.pivot = Vector2.one * 0.5f;
                MarkLayoutForRebuildIfNeeded();
            }
        }

        // PORTED_RVA: 0x44cc570
        public void SetAlpha(float alpha)
        {
            if (_linkedTMP != null)
            {
                _linkedTMP.SetAlpha(alpha);
            }
            else
            {
                color = new Color(m_fontColor.r, m_fontColor.g, m_fontColor.b, Mathf.Clamp01(alpha));
            }
        }

        // PORTED_RVA: 0x44c7824
        public void SetText(string description)
        {
            text = description;
        }

        // PORTED_RVA: 0x44ca350
        private void MarkLayoutForRebuildIfNeeded()
        {
            if (isActiveAndEnabled && gameObject.activeInHierarchy && rectTransform != null)
            {
                LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
            }
        }

        // PORTED_RVA: 0x44cc624
        protected override void OnDidApplyAnimationProperties()
        {
            if (_poolItem != null)
            {
                ApplyToLinkedText(false);
            }
        }

        // PORTED_RVA: 0x44cc638
        protected override void OnDestroy()
        {
            ReleaseText();
        }

        // PORTED_RVA: 0x44cc63c
        public void CalculateLayoutInputHorizontal()
        {
            if (_linkedTMP != null)
            {
                _linkedTMP.CalculateLayoutInputHorizontal();
            }
        }

        // PORTED_RVA: 0x44cc6c0
        public void CalculateLayoutInputVertical()
        {
            if (_linkedTMP != null)
            {
                _linkedTMP.CalculateLayoutInputVertical();
            }
        }
    }
}
