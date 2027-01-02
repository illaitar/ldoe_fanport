using System;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using I2.Loc;
using Ldoe.Runtime.Rendering;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ldoe.Runtime.UI
{
    /// <summary>
    /// Integrates native original-style LDoE graphics/physics toggles directly into the freed
    /// right column of MainSettingsPanel (zero separate popup drawer). Clones the real
    /// GraphicsPanel (4-step selector) and FpsPanel (ON/OFF pill toggle) so sprites, borders,
    /// fonts, and layout match the original game 1:1 and fit cleanly on one screen.
    /// </summary>
    public sealed class LdoeSettingsUiExtension : MonoBehaviour
    {
        private static LdoeSettingsUiExtension _instance;

        private SettingsDialogContainer _boundContainer;
        private GameObject _rightColRoot;
        private float _nextScanTime;
        private string _lastLanguage;
        private bool _wasRootActive;

        // Cloned 4-step Grass selector (identical visual style to native ToggleGraphics)
        private CustomText _grassHeaderLabel;
        private RectTransform _grassKnob;
        private CustomText _grassValueLabel;
        private Image _grassFillBg;
        private Vector3[] _grassPositions;
        private Sprite[] _grassSprites;
        private Color[] _grassColors;

        // Cloned native ON/OFF pill switches (identical visual style to native ToggleFps)
        private sealed class NativeBoolToggle
        {
            public CustomText TitleLabel;
            public RectTransform Knob;
            public Vector3 OnPos;
            public Vector3 OffPos;
            public Func<bool> Getter;
        }

        private NativeBoolToggle _postToggle;
        private NativeBoolToggle _procToggle;
        private NativeBoolToggle _combatToggle;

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
                _rightColRoot = null;
                return;
            }

            bool active = _boundContainer.Root.activeInHierarchy;
            string curLang = LocalizationManager.CurrentLanguage;
            if ((active && !_wasRootActive) || (active && curLang != _lastLanguage))
            {
                _lastLanguage = curLang;
                RefreshAllVisuals();
            }
            _wasRootActive = active;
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

            Transform graphicsPanel = container.QualityToggle != null ? container.QualityToggle.transform.parent : null;
            Transform mainPanel = graphicsPanel != null ? graphicsPanel.parent : null;
            if (mainPanel == null || container.FpsButtonGo == null || container.FpsToggle == null)
            {
                Debug.LogWarning("[LdoeSettingsUiExtension] Missing MainSettingsPanel or FpsPanel templates.");
                return;
            }

            // Avoid duplicate injection if re-attached
            Transform existing = mainPanel.Find("LdoeNativeGraphicsColumn");
            if (existing != null) Destroy(existing.gameObject);

            // Clean container sitting in the freed right column of MainSettingsPanel (x=+210, width=400)
            _rightColRoot = new GameObject("LdoeNativeGraphicsColumn", typeof(RectTransform));
            _rightColRoot.transform.SetParent(mainPanel, false);
            RectTransform colRt = _rightColRoot.GetComponent<RectTransform>();
            colRt.anchorMin = new Vector2(0.5f, 0.5f);
            colRt.anchorMax = new Vector2(0.5f, 0.5f);
            colRt.pivot = new Vector2(0.5f, 0.5f);
            colRt.anchoredPosition = new Vector2(210f, 0f);
            colRt.sizeDelta = new Vector2(400f, 292f);

            // Row 1 (top flush with LanguagePanel at y=+146): 4-step 3D Grass density selector cloned from GraphicsPanel
            BuildClonedGrassSelector(graphicsPanel.gameObject, container.QualityToggle, _rightColRoot.transform, new Vector2(0f, 111f));

            // Rows 2-4 (uniform 60px rhythm, aligned with GraphicsPanel bar and Sound/Music buttons): Native ON/OFF pill toggles
            _postToggle = BuildClonedBoolRow(
                container.FpsButtonGo,
                container.FpsToggle,
                _rightColRoot.transform,
                "Row_PostFx",
                new Vector2(0f, 37f),
                () => LdoeVisualProfile.Enabled,
                () =>
                {
                    LdoeVisualProfile.Toggle();
                    PlayClickFeedback();
                    RefreshAllVisuals();
                });

            _procToggle = BuildClonedBoolRow(
                container.FpsButtonGo,
                container.FpsToggle,
                _rightColRoot.transform,
                "Row_ProcAnim",
                new Vector2(0f, -23f),
                () => LdoeVisualProfile.ProceduralPlayerEnabled,
                () =>
                {
                    LdoeVisualProfile.SetProceduralPlayerEnabled(!LdoeVisualProfile.ProceduralPlayerEnabled);
                    PlayClickFeedback();
                    RefreshAllVisuals();
                });

            _combatToggle = BuildClonedBoolRow(
                container.FpsButtonGo,
                container.FpsToggle,
                _rightColRoot.transform,
                "Row_CombatPhys",
                new Vector2(0f, -83f),
                () => LdoeVisualProfile.CombatPhysicsEnabled,
                () =>
                {
                    LdoeVisualProfile.SetCombatPhysicsEnabled(!LdoeVisualProfile.CombatPhysicsEnabled);
                    PlayClickFeedback();
                    RefreshAllVisuals();
                });

            // Fix prefab pivot mismatch on native ToggleKeyboard (pivot was (0, 0.5) while MinPos=-36.4 assumes center pivot)
            if (container.KeyboardSettingsDoubleToggle != null)
            {
                RectTransform krt = container.KeyboardSettingsDoubleToggle.GetComponent<RectTransform>();
                if (krt != null && Mathf.Abs(krt.pivot.x - 0.5f) > 0.01f)
                {
                    float dx = (0.5f - krt.pivot.x) * krt.sizeDelta.x;
                    krt.pivot = new Vector2(0.5f, 0.5f);
                    krt.anchoredPosition = new Vector2(krt.anchoredPosition.x + dx, krt.anchoredPosition.y);
                    container.KeyboardSettingsDoubleToggle.SetCurrentState(container.KeyboardSettingsDoubleToggle.CurrentState);
                }
            }

            // Keep LanguagePanel as last sibling so its open dropdown list always draws on top
            Transform langPanel = mainPanel.Find("LanguagePanel");
            if (langPanel != null)
            {
                langPanel.SetAsLastSibling();
            }

            _lastLanguage = LocalizationManager.CurrentLanguage;
            RefreshAllVisuals();
        }

        private void BuildClonedGrassSelector(GameObject graphicsPanelTemplate, GraphicStateToggleController srcCtrl, Transform parent, Vector2 anchoredPos)
        {
            GameObject clone = Instantiate(graphicsPanelTemplate, parent, false);
            clone.name = "LdoeGrassDensityPanel";
            clone.SetActive(true);

            RectTransform rt = clone.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(400f, 70f);

            // Cache exact native positions, sprites, and colors from cloned controller before removing it
            GraphicStateToggleController clonedCtrl = clone.GetComponentInChildren<GraphicStateToggleController>(true);
            _grassPositions = new[]
            {
                srcCtrl.UltraMinPos,
                srcCtrl.MinPos,
                srcCtrl.MidPos,
                srcCtrl.MaxPos
            };
            _grassSprites = new[]
            {
                srcCtrl.UltraMinBack,
                srcCtrl.MinBack,
                srcCtrl.MidBack,
                srcCtrl.MaxBack
            };
            _grassColors = new[]
            {
                srcCtrl.UltraMinColor,
                srcCtrl.MinColor,
                srcCtrl.MidColor,
                srcCtrl.MaxColor
            };

            if (clonedCtrl != null)
            {
                _grassKnob = clonedCtrl.ToggletTransform;
                _grassValueLabel = clonedCtrl.ToggleLabel;
                _grassFillBg = clonedCtrl.ToggleBackground;

                GameObject toggleGo = clonedCtrl.gameObject;
                StripLocalizers(clone);
                Destroy(clonedCtrl);

                // Click anywhere along the 4-step bar to pick that level directly (or cycle if tapping current)
                GrassBarClickHandler handler = toggleGo.AddComponent<GrassBarClickHandler>();
                handler.OnClickLevel = OnGrassLevelClicked;
                handler.BarRect = toggleGo.GetComponent<RectTransform>();
            }
            else
            {
                StripLocalizers(clone);
            }

            Transform hdr = clone.transform.Find("LabelGraphics");
            if (hdr != null)
            {
                _grassHeaderLabel = hdr.GetComponent<CustomText>();
            }
        }

        private NativeBoolToggle BuildClonedBoolRow(
            GameObject fpsPanelTemplate,
            DoubleStateToggleController srcToggle,
            Transform parent,
            string rowName,
            Vector2 anchoredPos,
            Func<bool> getter,
            Action onToggle)
        {
            GameObject clone = Instantiate(fpsPanelTemplate, parent, false);
            clone.name = rowName;
            clone.SetActive(true);

            // Remove any LayoutElement that could fight manual positioning inside our column
            LayoutElement le = clone.GetComponent<LayoutElement>();
            if (le != null) Destroy(le);

            RectTransform rt = clone.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(400f, 44f);

            // Position native ON/OFF pill cleanly on left of row, label cleanly on right
            Transform toggleTr = clone.transform.Find("ToggleFps");
            Transform labelTr = clone.transform.Find("Label");

            RectTransform knobRt = null;
            if (toggleTr != null)
            {
                DoubleStateToggleController clonedCtrl = toggleTr.GetComponent<DoubleStateToggleController>();
                if (clonedCtrl != null)
                {
                    knobRt = clonedCtrl.ToggleTransform;
                    Destroy(clonedCtrl);
                }
                if (knobRt == null)
                {
                    Transform k = toggleTr.Find("Toggle");
                    if (k != null) knobRt = k.GetComponent<RectTransform>();
                }

                RectTransform trt = toggleTr.GetComponent<RectTransform>();
                trt.anchorMin = new Vector2(0f, 0.5f);
                trt.anchorMax = new Vector2(0f, 0.5f);
                // Keep center pivot (0.5, 0.5) so native MinPos/MaxPos (±36.4) stay centered inside the 148px pill
                trt.pivot = new Vector2(0.5f, 0.5f);
                trt.anchoredPosition = new Vector2(74f, 0f);
                trt.sizeDelta = new Vector2(148f, 42f);

                // Make entire toggle pill clickable
                Button btn = toggleTr.GetComponent<Button>();
                if (btn == null) btn = toggleTr.gameObject.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => onToggle());

                // Ensure raycast hits the pill background
                Image hitImg = toggleTr.GetComponent<Image>();
                if (hitImg == null)
                {
                    hitImg = toggleTr.gameObject.AddComponent<Image>();
                    hitImg.color = new Color(1f, 1f, 1f, 0f);
                }
                hitImg.raycastTarget = true;
            }

            CustomText titleText = null;
            if (labelTr != null)
            {
                StripLocalizers(labelTr.gameObject);
                RectTransform lrt = labelTr.GetComponent<RectTransform>();
                lrt.anchorMin = new Vector2(0f, 0.5f);
                lrt.anchorMax = new Vector2(1f, 0.5f);
                lrt.pivot = new Vector2(0f, 0.5f);
                lrt.offsetMin = new Vector2(162f, -21f);
                lrt.offsetMax = new Vector2(0f, 21f);

                titleText = labelTr.GetComponent<CustomText>();
                if (titleText != null)
                {
                    titleText.alignment = TextAlignmentOptions.MidlineLeft;
                    titleText.enableAutoSizing = true;
                    titleText.fontSizeMin = 15f;
                    titleText.fontSizeMax = 21f;
                    titleText.enableWordWrapping = false;
                    titleText.overflowMode = TextOverflowModes.Ellipsis;
                }

                // Tapping the label also toggles the row for comfortable mobile thumb UX
                Button lblBtn = labelTr.gameObject.GetComponent<Button>();
                if (lblBtn == null) lblBtn = labelTr.gameObject.AddComponent<Button>();
                lblBtn.transition = Selectable.Transition.None;
                lblBtn.onClick.AddListener(() => onToggle());
                Image lblHit = labelTr.gameObject.GetComponent<Image>();
                if (lblHit == null)
                {
                    lblHit = labelTr.gameObject.AddComponent<Image>();
                    lblHit.color = new Color(1f, 1f, 1f, 0f);
                }
                lblHit.raycastTarget = true;
            }

            return new NativeBoolToggle
            {
                TitleLabel = titleText,
                Knob = knobRt,
                OnPos = srcToggle.MinPos,
                OffPos = srcToggle.MaxPos,
                Getter = getter
            };
        }

        private static void StripLocalizers(GameObject root)
        {
            Localize[] locs = root.GetComponentsInChildren<Localize>(true);
            for (int i = 0; i < locs.Length; i++)
            {
                if (locs[i] != null) Destroy(locs[i]);
            }
        }

        private void OnGrassLevelClicked(int level)
        {
            int cur = LdoeVisualProfile.GrassDensityLevel;
            int next = (level == cur) ? ((cur + 1) % 4) : Mathf.Clamp(level, 0, 3);
            LdoeVisualProfile.SetGrassDensityLevel(next);
            PlayClickFeedback();
            RefreshAllVisuals();
        }

        private void PlayClickFeedback()
        {
            try
            {
                GameManager gm = GameManager.Instance;
                if (gm != null && gm.SoundManager != null)
                {
                    gm.SoundManager.PlaySound("sounds_interface_main_click");
                }
                if (_boundContainer != null && _boundContainer.StatesLabel != null)
                {
                    _boundContainer.StatesLabel.text = LocalizationManager.GetTermTranslation("ui_settings_changed");
                    if (_boundContainer.AlphaAnimation != null)
                    {
                        _boundContainer.AlphaAnimation.StopAndReset();
                        _boundContainer.AlphaAnimation.Play();
                    }
                }
            }
            catch
            {
            }
        }

        private void RefreshAllVisuals()
        {
            bool ru = IsRussian();

            // 1. 3D Grass 4-step selector
            if (_grassHeaderLabel != null)
            {
                _grassHeaderLabel.text = ru ? "3D трава" : "3D Grass";
            }
            int lvl = Mathf.Clamp(LdoeVisualProfile.GrassDensityLevel, 0, 3);
            if (_grassKnob != null && _grassPositions != null && lvl < _grassPositions.Length)
            {
                _grassKnob.anchoredPosition = _grassPositions[lvl];
            }
            if (_grassFillBg != null && _grassSprites != null && lvl < _grassSprites.Length && _grassSprites[lvl] != null)
            {
                _grassFillBg.sprite = _grassSprites[lvl];
            }
            if (_grassValueLabel != null)
            {
                if (_grassColors != null && lvl < _grassColors.Length)
                {
                    _grassValueLabel.color = _grassColors[lvl];
                }
                switch (lvl)
                {
                    case 0: _grassValueLabel.text = ru ? "ВЫКЛ" : "OFF"; break;
                    case 1: _grassValueLabel.text = ru ? "НИЗК" : "LOW"; break;
                    case 2: _grassValueLabel.text = ru ? "СРЕД" : "MED"; break;
                    default: _grassValueLabel.text = ru ? "ВЫС" : "HIGH"; break;
                }
            }

            // 2. Native ON/OFF pills
            UpdateBoolRow(_postToggle, ru ? "Тени, AO и ACES" : "Shadows, AO & ACES");
            UpdateBoolRow(_procToggle, ru ? "Анимация и Foot IK" : "Procedural Anim & IK");
            UpdateBoolRow(_combatToggle, ru ? "Физика боя и зомби" : "Combat & Zombie Physics");
        }

        private static void UpdateBoolRow(NativeBoolToggle row, string title)
        {
            if (row == null) return;
            if (row.TitleLabel != null) row.TitleLabel.text = title;
            if (row.Knob != null && row.Getter != null)
            {
                // Native DoubleStateToggleController convention: MinPos = ON (state 0), MaxPos = OFF (state 1)
                row.Knob.anchoredPosition = row.Getter() ? (Vector2)row.OnPos : (Vector2)row.OffPos;
            }
        }

        private sealed class GrassBarClickHandler : MonoBehaviour, IPointerClickHandler
        {
            public RectTransform BarRect;
            public Action<int> OnClickLevel;

            public void OnPointerClick(PointerEventData eventData)
            {
                if (BarRect == null || OnClickLevel == null) return;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(BarRect, eventData.position, eventData.pressEventCamera, out Vector2 local))
                {
                    Rect r = BarRect.rect;
                    float t = Mathf.InverseLerp(r.xMin, r.xMax, local.x);
                    int idx = Mathf.Clamp(Mathf.FloorToInt(t * 4f), 0, 3);
                    OnClickLevel.Invoke(idx);
                }
                else
                {
                    OnClickLevel.Invoke((LdoeVisualProfile.GrassDensityLevel + 1) % 4);
                }
            }
        }
    }
}
