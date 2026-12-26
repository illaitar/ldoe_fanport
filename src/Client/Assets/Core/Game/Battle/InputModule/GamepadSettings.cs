// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    [global::UnityEngine.CreateAssetMenuAttribute(menuName = "LDOE/Input/Gamepad Settings")]
    public sealed class GamepadSettings : global::UnityEngine.ScriptableObject
    {
        [global::System.Serializable]
        public sealed class LocalizedText
        {
            [global::UnityEngine.TooltipAttribute("Optional I2 term. When set, its translation is used instead of the literal texts.")]
            public string Term;
            public string English;
            public string Russian;

            // PORTED_RVA: 0x4aa22dc
            public LocalizedText(string english, string russian)
            {
                English = english;
                Russian = russian;
            }

            // PORTED_RVA: 0x4aa1794
            public string Resolve()
            {
                if (!string.IsNullOrWhiteSpace(Term))
                {
                    return global::I2.Loc.LocalizationManager.GetTranslation(Term) ?? string.Empty;
                }

                string code = global::I2.Loc.LocalizationManager.CurrentLanguageCode;
                if (code != null && code.StartsWith("ru", global::System.StringComparison.OrdinalIgnoreCase))
                {
                    return Russian ?? string.Empty;
                }

                return English ?? string.Empty;
            }
        }

        [global::System.Serializable]
        public sealed class ButtonLabel
        {
            public string Control;
            public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText Xbox;
            public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText PlayStation;

            // PORTED_RVA: 0x4aa2320
            public ButtonLabel(string control, string xbox, string playStation)
            {
                Control = control;
                Xbox = new LocalizedText(xbox, xbox);
                PlayStation = new LocalizedText(playStation, playStation);
            }
        }

        [global::UnityEngine.HeaderAttribute("Virtual cursor")]
        [global::UnityEngine.TooltipAttribute("Screen short sides per second.")]
        public float CursorSpeed = 1f;
        public float ScrollSpeed = 2000f;
        public global::UnityEngine.Sprite CursorIcon;
        public global::UnityEngine.Vector2 CursorSize = new global::UnityEngine.Vector2(50f, 50f);
        [global::UnityEngine.RangeAttribute(0.1f, 1f)]
        public float CursorPressedScale = 0.6f;
        [global::UnityEngine.TooltipAttribute("Click point within the icon: (0, 0) bottom-left, (1, 1) top-right.")]
        public global::UnityEngine.Vector2 CursorHotspot = new global::UnityEngine.Vector2(0.5f, 0.5f);
        public global::UnityEngine.Color CursorColor = new global::UnityEngine.Color32(255, 255, 255, 180);
        public global::UnityEngine.Color CursorOutlineColor = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
        public global::UnityEngine.Vector2 CursorOutlineDistance = new global::UnityEngine.Vector2(1f, -1f);
        public int CursorSortingOrder = 32760;
        [global::UnityEngine.HeaderAttribute("Global map")]
        public float MapPanSpeed = 2.5f;
        public float MapZoomSpeed = 4f;
        [global::UnityEngine.HeaderAttribute("Shortcut glyphs")]
        public global::UnityEngine.Vector2 ShortcutSize = new global::UnityEngine.Vector2(32f, 32f);
        public int ShortcutMinFontSize = 8;
        public int ShortcutFontSize = 17;
        public global::UnityEngine.Color ShortcutForeground = new global::UnityEngine.Color32(240, 244, 247, 255);
        public global::UnityEngine.Color ShortcutBackground = new global::UnityEngine.Color32(24, 30, 34, 245);
        public global::UnityEngine.Color ShortcutInactiveDirection = new global::UnityEngine.Color32(78, 88, 95, 255);
        public global::UnityEngine.Color ShortcutLabelColor = global::UnityEngine.Color.white;
        public float ShortcutBorderWidth = 1.5f;
        public float ShortcutSymbolWidth = 2f;
        [global::UnityEngine.HeaderAttribute("HUD cursor help")]
        public global::UnityEngine.Color HudHintBackground = new global::UnityEngine.Color(0.06f, 0.08f, 0.09f, 0.85f);
        public global::UnityEngine.Color HudHintTextColor = global::UnityEngine.Color.white;
        public float HudHintFontScreenRatio = 0.018f;
        public int HudHintMinFontSize = 16;
        public int HudHintMaxFontSize = 24;
        public global::UnityEngine.Vector2 HudHintPadding = new global::UnityEngine.Vector2(24f, 14f);
        public float HudHintBottomScreenRatio = 0.15f;
        [global::UnityEngine.HeaderAttribute("HUD text (I2 term takes priority over RU/EN)")]
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText XboxEnableCursor = new LocalizedText("View: enable cursor", "View: включить курсор");
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText PlayStationEnableCursor = new LocalizedText("Share: enable cursor", "Share: включить курсор");
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText XboxCursorHelp = new LocalizedText("Left stick: cursor   A: select   B / View: exit", "Левый стик: курсор   A: выбрать   B / View: выход");
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText PlayStationCursorHelp = new LocalizedText("Left stick: cursor   ×: select   ○ / Share: exit", "Левый стик: курсор   ×: выбрать   ○ / Share: выход");
        [global::UnityEngine.HeaderAttribute("Button labels")]
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.ButtonLabel[] ButtonLabels = new ButtonLabel[]
        {
            new ButtonLabel("buttonSouth", "A", string.Empty),
            new ButtonLabel("buttonEast", "B", string.Empty),
            new ButtonLabel("buttonWest", "X", string.Empty),
            new ButtonLabel("buttonNorth", "Y", string.Empty),
            new ButtonLabel("leftTrigger", "LT", "L2"),
            new ButtonLabel("rightTrigger", "RT", "R2"),
            new ButtonLabel("leftShoulder", "LB", "L1"),
            new ButtonLabel("rightShoulder", "RB", "R1"),
            new ButtonLabel("leftStickPress", "LS", "L3"),
            new ButtonLabel("rightStickPress", "RS", "R3"),
            new ButtonLabel("leftStick/left", "LS←", "LS←"),
            new ButtonLabel("leftStick/right", "LS→", "LS→"),
            new ButtonLabel("select", "VIEW", "SH"),
            new ButtonLabel("start", "MENU", "OPT"),
        };
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings.LocalizedText UnknownButton = new LocalizedText("?", "?");

        // PORTED_RVA: 0x4aa10a0
        public string GetHudHint(bool playStation, bool cursorMode)
        {
            LocalizedText text = cursorMode
                ? (playStation ? PlayStationCursorHelp : XboxCursorHelp)
                : (playStation ? PlayStationEnableCursor : XboxEnableCursor);
            return text?.Resolve() ?? string.Empty;
        }

        // PORTED_RVA: 0x4aa189c
        public string GetButtonLabel(string control, bool playStation)
        {
            if (ButtonLabels != null)
            {
                for (int i = 0; i < ButtonLabels.Length; i++)
                {
                    var label = ButtonLabels[i];
                    if (label != null && label.Control == control)
                    {
                        var text = playStation ? label.PlayStation : label.Xbox;
                        return text?.Resolve() ?? string.Empty;
                    }
                }
            }

            if (control != null && control.StartsWith("dpad/", global::System.StringComparison.Ordinal))
            {
                return string.Empty;
            }

            return UnknownButton?.Resolve() ?? string.Empty;
        }

        // PORTED_RVA: 0x4aa19a8
        public GamepadSettings()
        {
        }
    }
}
