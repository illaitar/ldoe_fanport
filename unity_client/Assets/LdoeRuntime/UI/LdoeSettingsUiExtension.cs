using System;
using Assets.Core.Game.Dialogs;
using I2.Loc;
using Ldoe.Runtime.Rendering;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ldoe.Runtime.UI
{
    public sealed class LdoeSettingsUiExtension : MonoBehaviour
    {
        private static LdoeSettingsUiExtension _instance;

        private SettingsDialogContainer _boundContainer;
        private GameObject _openButtonGo;
        private GameObject _panelGo;
        private TMP_FontAsset _fontAsset;

        private TMP_Text _grassValText;
        private Image _grassBtnBg;
        private TMP_Text _postValText;
        private Image _postBtnBg;
        private TMP_Text _procValText;
        private Image _procBtnBg;
        private TMP_Text _combatValText;
        private Image _combatBtnBg;

        private float _nextScanTime;

        private static readonly Color ColBgDim = new Color(0.05f, 0.06f, 0.08f, 0.82f);
        private static readonly Color ColCard = new Color(0.14f, 0.16f, 0.19f, 0.98f);
        private static readonly Color ColRow = new Color(0.19f, 0.22f, 0.26f, 0.95f);
        private static readonly Color ColAccentOn = new Color(0.24f, 0.58f, 0.34f, 1.0f);
        private static readonly Color ColAccentMed = new Color(0.68f, 0.54f, 0.20f, 1.0f);
        private static readonly Color ColAccentOff = new Color(0.36f, 0.39f, 0.44f, 1.0f);
        private static readonly Color ColOpenBtn = new Color(0.20f, 0.44f, 0.62f, 0.96f);
        private static readonly Color ColCloseBtn = new Color(0.55f, 0.24f, 0.24f, 0.96f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrap()
        {
            if (_instance != null) return;
            GameObject go = new GameObject("[LdoeSettingsUiExtension]");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LdoeSettingsUiExtension>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        private void Update()
        {
            if (_boundContainer == null)
            {
                float now = Time.unscaledTime;
                if (now < _nextScanTime) return;
                _nextScanTime = now + 0.35f;

                SettingsDialogContainer found = FindFirstObjectByType<SettingsDialogContainer>(FindObjectsInactive.Include);
                if (found != null && found.Root != null)
                {
                    AttachToSettingsDialog(found);
                }
                return;
            }

            if (_boundContainer.Root == null)
            {
                _boundContainer = null;
                return;
            }

            // Auto-hide drawer if SettingsDialog itself was closed
            if (!_boundContainer.Root.activeInHierarchy && _panelGo != null && _panelGo.activeSelf)
            {
                _panelGo.SetActive(false);
            }
        }

        private static bool IsRussian()
        {
            string lang = LocalizationManager.CurrentLanguage;
            if (string.IsNullOrEmpty(lang)) return true;
            return lang.IndexOf("Rus", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void AttachToSettingsDialog(SettingsDialogContainer container)
        {
            _boundContainer = container;
            Transform rootTr = container.Root.transform;

            // Borrow native SDF font from SettingsDialog so Cyrillic renders sharply
            TMP_Text nativeTmp = container.Root.GetComponentInChildren<TMP_Text>(true);
            _fontAsset = nativeTmp != null ? nativeTmp.font : TMP_Settings.defaultFontAsset;

            // 1. Compact "ГРАФИКА +" button placed cleanly inside SettingsDialog Root (bottom-right area)
            _openButtonGo = new GameObject("LdoeGraphicsPlusButton", typeof(RectTransform), typeof(Image), typeof(Button));
            _openButtonGo.transform.SetParent(rootTr, false);
            RectTransform btnRt = _openButtonGo.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.5f, 0.0f);
            btnRt.anchorMax = new Vector2(0.5f, 0.0f);
            btnRt.pivot = new Vector2(0.5f, 0.0f);
            btnRt.anchoredPosition = new Vector2(0f, 18f);
            btnRt.sizeDelta = new Vector2(240f, 52f);

            Image btnImg = _openButtonGo.GetComponent<Image>();
            btnImg.color = ColOpenBtn;
            Button openBtn = _openButtonGo.GetComponent<Button>();
            openBtn.targetGraphic = btnImg;
            openBtn.onClick.AddListener(TogglePanel);

            CreateLabel(_openButtonGo.transform, IsRussian() ? "ГРАФИКА +" : "GRAPHICS +", 22, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

            // 2. Clean modal drawer inside SettingsDialog Root
            _panelGo = new GameObject("LdoeGraphicsPlusPanel", typeof(RectTransform), typeof(Image));
            _panelGo.transform.SetParent(rootTr, false);
            RectTransform panelRt = _panelGo.GetComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;
            _panelGo.GetComponent<Image>().color = ColBgDim;

            GameObject cardGo = new GameObject("Card", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            cardGo.transform.SetParent(_panelGo.transform, false);
            RectTransform cardRt = cardGo.GetComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.pivot = new Vector2(0.5f, 0.5f);
            cardRt.sizeDelta = new Vector2(700f, 440f);
            cardGo.GetComponent<Image>().color = ColCard;

            VerticalLayoutGroup vlg = cardGo.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(28, 28, 22, 22);
            vlg.spacing = 14f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            bool ru = IsRussian();

            // Header
            GameObject headerGo = CreateBox(cardGo.transform, "Header", 44f, Color.clear);
            CreateLabel(headerGo.transform, ru ? "ГРАФИКА И ФИЗИКА" : "GRAPHICS & PHYSICS", 26, FontStyles.Bold, new Color(0.95f, 0.88f, 0.65f, 1f), TextAlignmentOptions.Center);

            // Row 1: 3D Grass Density
            CreateToggleRow(
                cardGo.transform,
                ru ? "3D Трава (плотность)" : "3D Grass Density",
                OnCycleGrassDensity,
                out _grassBtnBg,
                out _grassValText);

            // Row 2: Post-processing / Contact Shadows / AO
            CreateToggleRow(
                cardGo.transform,
                ru ? "Контактные тени, AO и ACES" : "Contact Shadows, AO & ACES",
                OnTogglePostFx,
                out _postBtnBg,
                out _postValText);

            // Row 3: Procedural Player Animation (Second-Order + Uncharted IK)
            CreateToggleRow(
                cardGo.transform,
                ru ? "Процедурный персонаж (IK + инерция)" : "Procedural Character (IK + Inertia)",
                OnToggleProceduralPlayer,
                out _procBtnBg,
                out _procValText);

            // Row 4: Zombie Procedural Anim & Combat Impact Physics
            CreateToggleRow(
                cardGo.transform,
                ru ? "Живые зомби и физика попаданий" : "Lively Zombies & Hit Physics",
                OnToggleCombatPhysics,
                out _combatBtnBg,
                out _combatValText);

            // Close button
            GameObject closeRow = CreateBox(cardGo.transform, "CloseRow", 54f, Color.clear);
            GameObject closeBtnGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            closeBtnGo.transform.SetParent(closeRow.transform, false);
            RectTransform closeRt = closeBtnGo.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(0.5f, 0.5f);
            closeRt.anchorMax = new Vector2(0.5f, 0.5f);
            closeRt.sizeDelta = new Vector2(220f, 48f);
            Image closeImg = closeBtnGo.GetComponent<Image>();
            closeImg.color = ColCloseBtn;
            Button closeBtn = closeBtnGo.GetComponent<Button>();
            closeBtn.targetGraphic = closeImg;
            closeBtn.onClick.AddListener(ClosePanel);
            CreateLabel(closeBtnGo.transform, ru ? "ГОТОВО" : "DONE", 22, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

            _panelGo.SetActive(false);
            RefreshToggleLabels();
        }

        private GameObject CreateBox(Transform parent, string name, float height, Color bg)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            return go;
        }

        private void CreateToggleRow(
            Transform parent,
            string title,
            UnityEngine.Events.UnityAction onClick,
            out Image btnBg,
            out TMP_Text valText)
        {
            GameObject row = CreateBox(parent, "Row_" + title, 58f, ColRow);
            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(20, 14, 8, 8);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            GameObject lblGo = new GameObject("Title", typeof(RectTransform), typeof(LayoutElement));
            lblGo.transform.SetParent(row.transform, false);
            LayoutElement lblLe = lblGo.GetComponent<LayoutElement>();
            lblLe.flexibleWidth = 1f;
            CreateLabel(lblGo.transform, title, 21, FontStyles.Normal, new Color(0.94f, 0.94f, 0.94f, 1f), TextAlignmentOptions.MidlineLeft);

            GameObject btnGo = new GameObject("ToggleBtn", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(row.transform, false);
            LayoutElement btnLe = btnGo.GetComponent<LayoutElement>();
            btnLe.preferredWidth = 160f;
            btnLe.minWidth = 160f;

            btnBg = btnGo.GetComponent<Image>();
            btnBg.color = ColAccentOn;
            Button btn = btnGo.GetComponent<Button>();
            btn.targetGraphic = btnBg;
            btn.onClick.AddListener(onClick);

            valText = CreateLabel(btnGo.transform, "ON", 20, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
        }

        private TMP_Text CreateLabel(Transform parent, string text, float fontSize, FontStyles style, Color color, TextAlignmentOptions align)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fontAsset != null) tmp.font = _fontAsset;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void TogglePanel()
        {
            if (_panelGo == null) return;
            bool next = !_panelGo.activeSelf;
            _panelGo.SetActive(next);
            if (next)
            {
                _panelGo.transform.SetAsLastSibling();
                RefreshToggleLabels();
            }
        }

        private void ClosePanel()
        {
            if (_panelGo != null) _panelGo.SetActive(false);
        }

        private void OnCycleGrassDensity()
        {
            int next = (LdoeVisualProfile.GrassDensityLevel + 1) % 4;
            LdoeVisualProfile.SetGrassDensityLevel(next);
            RefreshToggleLabels();
        }

        private void OnTogglePostFx()
        {
            LdoeVisualProfile.Toggle();
            RefreshToggleLabels();
        }

        private void OnToggleProceduralPlayer()
        {
            LdoeVisualProfile.SetProceduralPlayerEnabled(!LdoeVisualProfile.ProceduralPlayerEnabled);
            RefreshToggleLabels();
        }

        private void OnToggleCombatPhysics()
        {
            LdoeVisualProfile.SetCombatPhysicsEnabled(!LdoeVisualProfile.CombatPhysicsEnabled);
            RefreshToggleLabels();
        }

        private void RefreshToggleLabels()
        {
            bool ru = IsRussian();
            if (_grassValText != null && _grassBtnBg != null)
            {
                int lvl = LdoeVisualProfile.GrassDensityLevel;
                switch (lvl)
                {
                    case 0:
                        _grassValText.text = ru ? "ВЫКЛ" : "OFF";
                        _grassBtnBg.color = ColAccentOff;
                        break;
                    case 1:
                        _grassValText.text = ru ? "НИЗК" : "LOW";
                        _grassBtnBg.color = ColAccentMed;
                        break;
                    case 2:
                        _grassValText.text = ru ? "СРЕД" : "MED";
                        _grassBtnBg.color = ColAccentMed;
                        break;
                    default:
                        _grassValText.text = ru ? "ВЫС" : "HIGH";
                        _grassBtnBg.color = ColAccentOn;
                        break;
                }
            }

            SetBoolToggle(_postValText, _postBtnBg, LdoeVisualProfile.Enabled, ru);
            SetBoolToggle(_procValText, _procBtnBg, LdoeVisualProfile.ProceduralPlayerEnabled, ru);
            SetBoolToggle(_combatValText, _combatBtnBg, LdoeVisualProfile.CombatPhysicsEnabled, ru);
        }

        private static void SetBoolToggle(TMP_Text txt, Image bg, bool state, bool ru)
        {
            if (txt == null || bg == null) return;
            txt.text = state ? (ru ? "ВКЛ" : "ON") : (ru ? "ВЫКЛ" : "OFF");
            bg.color = state ? ColAccentOn : ColAccentOff;
        }
    }
}
