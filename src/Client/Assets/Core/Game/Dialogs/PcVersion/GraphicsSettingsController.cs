// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.GraphicsSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.PcVersion.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class GraphicsSettingsController : PcSettingsModuleBase
    {
        private readonly GraphicsSettingsContainer _container;
        private readonly PcViewGraphicsSettingsDescription _description;
        private readonly PcGraphicsSettings _graphicsSettingsModel;
        private readonly Vector2Int[] _supportedResolutions;
        private readonly List<string> _supportedResolutionsStrings;
        private readonly GraphicsQualityView[] _graphicsQualityViews;

        // PORTED_RVA: 0x4efe888
        // PORTED_RVA: 0x4efea50
        // PORTED_RVA: 0x4effa98
        public GraphicsSettingsController(
            GameManager manager,
            PcGraphicsSettings graphicsSettings,
            GraphicsSettingsContainer container,
            PcViewGraphicsSettingsDescription description)
            : base(manager)
        {
            _container = container;
            _description = description;
            _graphicsSettingsModel = graphicsSettings;
            _supportedResolutions = manager.References.PcSettingsConfigDescription.GraphicsSettingsDescription.SupportedResolutions;
            _supportedResolutionsStrings = _supportedResolutions
                .Select(resolution => resolution.x.ToString() + description.ResolutionsWidthAndHeightSeparator.ToString() + resolution.y.ToString())
                .ToList();
            _graphicsQualityViews = description.QualityPresets;
        }

        // PORTED_RVA: 0x4efea58
        protected override void OnInit()
        {
            InitResolutionsDropdown(_supportedResolutionsStrings, _graphicsSettingsModel.CurrentResolution, _container.ResolutionsDropdown);
            InitFullScreenModesDropdown(_description.FullScreenModes, _container.FullScreenModesDropdown);
            InitQualityDropdown(_description.QualityPresets, _container.QualityDropdown);
            InitShortcutsDropdown(_description.ShortcutsDescriptions, _container.ShortcutsEnabledDropdown);
        }

        // PORTED_RVA: 0x4efeaec
        private void InitResolutionsDropdown(
            List<string> resolutionStrings,
            Vector2Int currentResolution,
            ScrollableLocalizableDropdownController resolutionsDropdown)
        {
            resolutionsDropdown.Dropdown.AddOptions(resolutionStrings);
            AdjustResolutionDropdownValue(currentResolution, resolutionsDropdown, resolutionStrings);
            resolutionsDropdown.Dropdown.onValueChanged.AddListener(OnResolutionsDropdownValueChanged);
            resolutionsDropdown.Init();
        }

        // PORTED_RVA: 0x4eff11c
        // PORTED_RVA: 0x4eff230
        // PORTED_RVA: 0x4effabc
        private void AdjustResolutionDropdownValue(
            Vector2Int currentResolution,
            ScrollableLocalizableDropdownController resolutionsDropdown,
            List<string> resolutionStrings)
        {
            int index = resolutionStrings.IndexOf(str =>
                str.Contains(currentResolution.x.ToString("0")) &&
                str.Contains(currentResolution.y.ToString("0")));
            resolutionsDropdown.Dropdown.value = index;
        }

        // PORTED_RVA: 0x4efebdc
        // PORTED_RVA: 0x4effa10
        // PORTED_RVA: 0x4effa78
        // PORTED_RVA: 0x4effa80
        private void InitFullScreenModesDropdown(
            FullScreenModeView[] fullScreenModeViews,
            ScrollableLocalizableDropdownController modesDropdown)
        {
            modesDropdown.AddLocalizableTerms(fullScreenModeViews.Select(mode => mode.ModeDescription).ToList());
            modesDropdown.UpdateLocalization();
            AdjustFullscreenModesDropdownValue(modesDropdown, fullScreenModeViews);
            modesDropdown.Init();
        }

        // PORTED_RVA: 0x4eff2b4
        // PORTED_RVA: 0x4eff940
        private void AdjustFullscreenModesDropdownValue(
            ScrollableLocalizableDropdownController modesDropdown,
            FullScreenModeView[] fullScreenModeViews)
        {
            int index = fullScreenModeViews.IndexOf(modeView => modeView.Mode == _graphicsSettingsModel.CurrentFullScreenMode);
            modesDropdown.Dropdown.value = index;
            modesDropdown.Dropdown.onValueChanged.AddListener(OnFullScreenModesDropdownChanged);
        }

        // PORTED_RVA: 0x4efed4c
        // PORTED_RVA: 0x4effa88
        private void InitQualityDropdown(
            GraphicsQualityView[] graphicsPresets,
            ScrollableLocalizableDropdownController qualityDropdown)
        {
            qualityDropdown.AddLocalizableTerms(graphicsPresets.Select(preset => preset.QualityDescription).ToList());
            qualityDropdown.UpdateLocalization();
            AdjustQualityDropdownValue(graphicsPresets, qualityDropdown);
            qualityDropdown.Dropdown.onValueChanged.AddListener(OnGraphicsQualityDropdownChanged);
            qualityDropdown.Init();
        }

        // PORTED_RVA: 0x4eff3f4
        // PORTED_RVA: 0x4eff960
        private void AdjustQualityDropdownValue(
            GraphicsQualityView[] graphicsPresets,
            ScrollableLocalizableDropdownController qualityDropdown)
        {
            int index = graphicsPresets.IndexOf(view => _manager.QualityChanged.Item == view.Quality);
            qualityDropdown.Dropdown.value = index;
        }

        // PORTED_RVA: 0x4efef34
        // PORTED_RVA: 0x4effa90
        private void InitShortcutsDropdown(
            ShortcutsDescriptionView[] descriptionViews,
            ScrollableLocalizableDropdownController shortcutsDropdown)
        {
            shortcutsDropdown.AddLocalizableTerms(descriptionViews.Select(view => view.IsEnabledDescription).ToList());
            shortcutsDropdown.UpdateLocalization();
            AdjustShortcutsDropdownValue(descriptionViews, shortcutsDropdown);
            shortcutsDropdown.Dropdown.onValueChanged.AddListener(OnShortcutsDropdownChanged);
            shortcutsDropdown.Init();
        }

        // PORTED_RVA: 0x4eff4bc
        // PORTED_RVA: 0x4eff9c0
        private void AdjustShortcutsDropdownValue(
            ShortcutsDescriptionView[] descriptionViews,
            ScrollableLocalizableDropdownController shortcutsDropdown)
        {
            int index = descriptionViews.IndexOf(view => view.IsEnabled == _manager.Player.PcSettingsModels.ShortcutSettings.IsShortcutsEnabled);
            shortcutsDropdown.Dropdown.value = index;
        }

        // PORTED_RVA: 0x4eff584
        private void OnGraphicsQualityDropdownChanged(int selectedOption)
        {
            _graphicsSettingsModel.SetQuality(_graphicsQualityViews[selectedOption].Quality);
            CallChanged();
        }

        // PORTED_RVA: 0x4eff5e4
        private void OnResolutionsDropdownValueChanged(int selectedOption)
        {
            Vector2Int resolution = _supportedResolutions[selectedOption];
            _graphicsSettingsModel.SetResolution(resolution.x, resolution.y);
            CallChanged();
        }

        // PORTED_RVA: 0x4eff644
        private void OnFullScreenModesDropdownChanged(int selectedOption)
        {
            _graphicsSettingsModel.SetFullScreenMode(_description.FullScreenModes[selectedOption].Mode);
            CallChanged();
        }

        // PORTED_RVA: 0x4eff6ac
        private void OnShortcutsDropdownChanged(int selectedOption)
        {
            _manager.Player.PcSettingsModels.ShortcutSettings.SetShortcutsEnabled(_description.ShortcutsDescriptions[selectedOption].IsEnabled);
            CallChanged();
        }

        // PORTED_RVA: 0x4eff740
        protected override void OnResetToDefaults()
        {
            _graphicsSettingsModel.ResetToDefaults();
            _manager.Player.PcSettingsModels.ShortcutSettings.ResetToDefaults();
            AdjustResolutionDropdownValue(_graphicsSettingsModel.CurrentResolution, _container.ResolutionsDropdown, _supportedResolutionsStrings);
            AdjustFullscreenModesDropdownValue(_container.FullScreenModesDropdown, _description.FullScreenModes);
            AdjustQualityDropdownValue(_description.QualityPresets, _container.QualityDropdown);
            AdjustShortcutsDropdownValue(_description.ShortcutsDescriptions, _container.ShortcutsEnabledDropdown);
        }

        // PORTED_RVA: 0x4eff80c
        protected override void OnDispose()
        {
            _container.ResolutionsDropdown.Dispose();
            _container.FullScreenModesDropdown.Dispose();
            _container.QualityDropdown.Dispose();
            _container.ShortcutsEnabledDropdown.Dispose();
        }
    }
}
