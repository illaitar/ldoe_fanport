// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.WardrobeDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.NPC.UI.Claim;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using I2.Loc;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class WardrobeDialog : DialogController
    {
        [SerializeField]
        private WardrobeDialogContainer Container;
        [SerializeField]
        private CharacterSkinPreviewerContainer _characterSkinPreviewerContainer;
        [SerializeField]
        private RawImageModelContainer _characterRenderer;
        private CharacterContainer _uiCharacterContainer;
        private List<SkinnedMeshRenderer> _rendererList;
        private Selector<SkinButtonController> _skinSelector;
        private Selector<BodypartButtonController> _bodypartSelector;
        private readonly List<SkinButtonController> _skinControllers;
        private int _beard;
        private int _skinColor;
        private int _hairColor;
        private int _hair;
        private string _backpackText;
        private string _pantsText;
        private CharacterSkins _skins;
        private CharacterModel _characterModel;
        private WardrobeDialogViewDescription _viewDescription;
        private CharacterSkinViewerController _characterViewer;
        private readonly Dictionary<string, CharacterSkin> _preSavedSkins;
        private PerkViewController _perkViewController;

        // PORTED_RVA: 0x4f0945c
        public override string DialogId => "wardrobe";

        // PORTED_RVA: 0x4f0949c
        protected override void OnInit()
        {
            _viewDescription = new WardrobeDialogViewDescription(DialogDescription.Params);
            _characterModel = Manager.Player.Character;
            _skins = _characterModel.Skins;
            List<BodypartButtonController> bodypartButtons = new List<BodypartButtonController>
            {
                Container.BackpackButton,
                Container.UnderwearButton,
                Container.ClothesButton
            };
            _bodypartSelector = new Selector<BodypartButtonController>(bodypartButtons);
            _bodypartSelector.Init();
            _skinSelector = new Selector<SkinButtonController>(_skinControllers);
            _skinSelector.Init();
            Container.BackpackButton.Init();
            Container.UnderwearButton.Init();
            Container.ClothesButton.Init();
            _characterViewer = new CharacterSkinViewerController(Manager);
            _characterViewer.Init(SceneController, _characterSkinPreviewerContainer);
            _perkViewController = new PerkViewController(Manager, Container.PerkViewContainer);
            _perkViewController.Activate();

            int maxCount = Math.Max(
                _skins.GetSkinsByCategory(SkinCategories.BACKPACK).Count(),
                _skins.GetSkinsByCategory(SkinCategories.PANTS).Count());
            maxCount = Math.Max(maxCount, _skins.GetSkinsByCategory(SkinCategories.SUIT).Count());
            CreateSkinControllers(maxCount);
            AttachSkinSelector(_skinControllers);
        }

        // PORTED_RVA: 0x4f09bb0
        private void AttachSkinSelector(List<SkinButtonController> skinControllers)
        {
            _skinSelector.AddItems(skinControllers);
            _skinSelector.AddItems(Container.FamilySkinButtonControllers);
            _skinSelector.SelectionChanged += OnSkinSelected;
        }

        // PORTED_RVA: 0x4f09c9c
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4f09cb4
        protected override void OnShow()
        {
            Container.Root.SetSafeActive(true);
            _characterRenderer.StartRender(false);
            _characterViewer.UpdateStats();
            PreSaveCurrentCharacterSkins();
            _bodypartSelector.ClearSelected();
            _bodypartSelector.SelectionChanged += SelectTab;
            _bodypartSelector.Select(0);
            Container.CloseButton.onClick.AddListener(OnCloseClick);
            Container.ConfirmButton.onClick.AddListener(OnConfirmClick);
        }

        // PORTED_RVA: 0x4f09eac
        private void PreSaveCurrentCharacterSkins()
        {
            _preSavedSkins.Clear();
            PreSaveSkin(GetCurrentSkin(SkinCategories.BACKPACK));
            PreSaveSkin(GetCurrentSkin(SkinCategories.PANTS));
            PreSaveSkin(GetCurrentSkin(SkinCategories.SUIT));
        }

        // PORTED_RVA: 0x4f0a100
        private void UpdateSkins(string category)
        {
            DisposeSkinControllers();
            List<CharacterSkin> skins = _skins.GetSkinsByCategory(category)
                .OrderBy(skin => !skin.IsAvailable)
                .ThenBy(skin => skin.ViewDescription.RareNumber)
                .ToList();
            InitSkinControllers(skins, out int availableCount);
            Container.SkinsCount.SetText(string.Format("{0}/{1}", availableCount, skins.Count));
            SelectCurrentSkin(category);
        }

        // PORTED_RVA: 0x4f0a78c
        private void DetachSkinSelector()
        {
            _skinSelector.SelectionChanged -= OnSkinSelected;
            _skinSelector.ClearItems();
        }

        // PORTED_RVA: 0x4f09a88
        private void CreateSkinControllers(int count)
        {
            _skinControllers.Clear();
            for (int i = 0; i < count; i++)
            {
                SkinButtonController controller = InstantiateSkinController();
                controller.CachedGo.SetSafeActive(false);
                _skinControllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x4f0a520
        private void InitSkinControllers(List<CharacterSkin> skins, out int availableCount)
        {
            availableCount = 0;
            for (int i = 0; i < skins.Count; i++)
            {
                CharacterSkin skin = skins[i];
                _skinControllers[i].Init(Manager, skin, true);
                if (skin.IsAvailable)
                {
                    availableCount++;
                }
            }
        }

        // PORTED_RVA: 0x4f0a854
        private SkinButtonController InstantiateSkinController()
        {
            SkinButtonController controller = Object.Instantiate(Container.SkinPrefab);
            Transform t = controller.CachedTransform;
            t.SetParent(Container.SkinsParent, false);
            t.localScale = Vector3.one;
            t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, 0f);
            return controller;
        }

        // PORTED_RVA: 0x4f0a624
        private void SelectCurrentSkin(string category)
        {
            CharacterSkin currentSkin = GetCurrentSkin(category);
            foreach (SkinButtonController controller in _skinControllers)
            {
                if (controller.Skin == currentSkin)
                {
                    controller.Select();
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4f09f80
        private CharacterSkin GetCurrentSkin(string category)
        {
            if (!_preSavedSkins.TryGetValue(category, out CharacterSkin currentSkin))
            {
                currentSkin = _skins.GetCurrentSkinByCategory(category);
            }

            return currentSkin;
        }

        // PORTED_RVA: 0x4f0a984
        private void OnSkinSelected()
        {
            CharacterSkin skin = _skinSelector.Current.Skin;
            PreSaveSkin(skin);
            Container.ConfirmButton.interactable = CheckChanged(skin);
            DrawCurrentSkin(skin);
        }

        // PORTED_RVA: 0x4f0aa30
        private bool CheckChanged(CharacterSkin currentSkin)
        {
            if (!currentSkin.IsAvailable)
            {
                return false;
            }

            foreach (string key in _preSavedSkins.Keys)
            {
                if (_preSavedSkins[key].Description.Id != _skins.GetCurrentSkinByCategory(key).Description.Id)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4f0a00c
        private void PreSaveSkin(CharacterSkin currentSkin)
        {
            if (currentSkin.IsAvailable)
            {
                _preSavedSkins[currentSkin.ViewDescription.SkinCategory] = currentSkin;
            }
        }

        // PORTED_RVA: 0x4f0ac5c
        private void DrawCurrentSkin(CharacterSkin currentSkin)
        {
            _characterViewer.DrawCharacter(currentSkin, currentSkin.IsAvailable, _preSavedSkins);
            ICharacterSkinViewDescription viewDescription = currentSkin.ViewDescription;
            Container.CurrentSkinIcon.sprite = Manager.LoadManager.GetSprite(viewDescription.Icon);
            _characterSkinPreviewerContainer.CurrentSkinName.SetText(LocalizationManager.GetTermTranslation(viewDescription.NameTerm));
            Container.CurrentSkinDescription.SetText(LocalizationManager.GetTermTranslation(viewDescription.DescriptionTerm));
            int rareNumber = viewDescription.RareNumber;
            Container.CurrentSkinRarityLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.GetRareTerm(rareNumber));
            Container.CurrentSkinRarityLabelColorState.State = rareNumber;
            DrawFamilySkinsButton(currentSkin);
            DrawPerk(viewDescription.PerkId);
        }

        // PORTED_RVA: 0x4f0b104
        private void DrawFamilySkinsButton(CharacterSkin currentSkin)
        {
            foreach (SkinButtonController buttonController in Container.FamilySkinButtonControllers)
            {
                buttonController.Dispose();
            }

            Container.FamilyRoot.SetSafeActive(currentSkin.ViewDescription.IsPartOfFamily);
            if (!currentSkin.ViewDescription.IsPartOfFamily)
            {
                return;
            }

            for (int i = 0; i < Container.FamilySkinButtonControllers.Length; i++)
            {
                if (i >= currentSkin.ViewDescription.Family.Count)
                {
                    return;
                }

                CharacterSkin familySkin = _skins.GetSkin(currentSkin.ViewDescription.Family[i]);
                Container.FamilySkinButtonControllers[i].Init(Manager, familySkin, false);
            }
        }

        // PORTED_RVA: 0x4f0b4dc
        private void DrawPerk(string perkId)
        {
            Manager.References.Perks.TryGetValue(perkId, out PerkDescription perk);
            _perkViewController.Draw(perk);
        }

        // PORTED_RVA: 0x4f0b56c
        private void ShowTier(CharacterSkin tierSkin)
        {
            _characterViewer.DrawCharacter(tierSkin, tierSkin.IsAvailable, _preSavedSkins);
        }

        // PORTED_RVA: 0x4f0b5b4
        private void SelectTab()
        {
            string category;
            if (_bodypartSelector.Current == Container.BackpackButton)
            {
                category = SkinCategories.BACKPACK;
            }
            else if (_bodypartSelector.Current == Container.UnderwearButton)
            {
                category = SkinCategories.PANTS;
            }
            else
            {
                category = SkinCategories.SUIT;
            }

            UpdateSkins(category);
            DrawCategory(category);
            Manager.SoundManager.PlaySound("sounds_interface_turn_tab_click");
        }

        // PORTED_RVA: 0x4f0b768
        private void DrawCategory(string category)
        {
            string categoryTerm = _viewDescription.CategoryNames[category];
            Container.CurrentSkinRarityLabel.text = LocalizationManager.GetTermTranslation(categoryTerm);
        }

        // PORTED_RVA: 0x4f0b890
        private void OnCloseClick()
        {
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x4f0b8c4
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4f0b8cc
        private void OnConfirmClick()
        {
            ApplyChosenSkins();
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x4f0ba94
        protected override void OnHide()
        {
            _bodypartSelector.SelectionChanged -= SelectTab;
            Container.ConfirmButton.onClick.RemoveListener(OnConfirmClick);
            Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            DisposeSkinControllers();
            Manager.ModelView.TooltipModelView.HideTooltip();
            _characterRenderer.InterruptRender();
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4f0b908
        private void ApplyChosenSkins()
        {
            foreach (CharacterSkin skin in _preSavedSkins.Values)
            {
                _characterModel.Skins.SetSkinWithPerks(skin.Description.Id);
            }
        }

        // PORTED_RVA: 0x4f0a3d4
        private void DisposeSkinControllers()
        {
            foreach (SkinButtonController controller in _skinControllers)
            {
                controller.Dispose();
                controller.CachedGo.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4f0bc4c
        protected override void OnDispose()
        {
            if (IsShow)
            {
                OnHide();
            }

            DetachSkinSelector();
            _characterViewer.Dispose();
            _characterViewer = null;
            _characterModel = null;
            _skinSelector.Dispose();
            _bodypartSelector.SelectionChanged -= OnSkinSelected;
            _bodypartSelector.Dispose();
            _perkViewController.Deactivate();
            Container.BackpackButton.Dispose();
            Container.UnderwearButton.Dispose();
            Container.ClothesButton.Dispose();
            foreach (SkinButtonController buttonController in Container.FamilySkinButtonControllers)
            {
                buttonController.Dispose();
            }
        }

        // PORTED_RVA: 0x4f0be48
        public WardrobeDialog()
        {
            _skinControllers = new List<SkinButtonController>();
            _preSavedSkins = new Dictionary<string, CharacterSkin>();
        }
    }
}
