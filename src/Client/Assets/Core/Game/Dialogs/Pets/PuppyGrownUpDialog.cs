// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PuppyGrownUpDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.Pets.DogsAbilities;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PuppyGrownUpDialog : OkNotifyDialog
    {
        public Localize DialogCaptionLocalize;
        public CustomText DogNameLabel;
        public CustomText DogRankLabel;
        public Image GenderMaleImage;
        public Image GenderFemaleImage;

        [Space]
        public Transform PetRoot;
        public RawImageModelContainer ModelRenderer;
        public List<PetPerkViewController> PerkControllers;

        [Space]
        public Button SkipRouletteButton;
        public GameObject SkipRouletteButtonGO;

        [Space]
        public PetsSpecialOfferController SpecialOfferController;

        private PetInventoryStack _stack;
        private DogUiController _petUiController;
        private int _animationCounter;
        private IMainSceneController _sceneController;
        private ContentView _dialogContentView;
        private PetPerksViewDescription _perksViewDescription;
        private DogPerkRarityColorSetViewDescription _perksRarityColorSets;
        private bool _isPlayingAnimation;
        private IResource _health;

        // PORTED_RVA: 0x4eeb6dc
        protected override void OnInit()
        {
            _sceneController = (IMainSceneController)_manager.GameSceneManager.CurrentScene.SceneController;
        }

        // PORTED_RVA: 0x4eeb714
        public void SetPet(PetInventoryStack petStack)
        {
            _stack = petStack;
        }

        // PORTED_RVA: 0x4ee9544
        public void SetDialogCaption(string caption)
        {
            DialogCaptionLocalize.Term = caption;
        }

        // PORTED_RVA: 0x4eeb724
        protected override void OnShow()
        {
            base.OnShow();
            IsFastClose = false;
            ConfirmButton.interactable = true;
            _sceneController.UiController.UiLightController.Take();
            _sceneController.UiController.UiLightController.SetDark();
            _dialogContentView = _manager.References.ContentViews["puppy_grown_up_dialog"];
            DogNameLabel.text = _stack.Name;
            DogRankLabel.text = TextHelper.ArabicToRoman(_stack.Rank + 1);
            DialogCaptionLocalize.Term = _dialogContentView.ParamsNode.GetString("child_pet_dialog_caption", string.Empty);
            GenderMaleImage.gameObject.SetActive(_stack.Gender == 0);
            GenderFemaleImage.gameObject.SetActive(_stack.Gender == 1);
            _perksViewDescription = new PetPerksViewDescription(_manager.References.ContentViews["pet_perks"].ParamsNode);
            _perksRarityColorSets = new DogPerkRarityColorSetViewDescription(_manager.References.ContentViews["pet_perk_rarity_color_sets"].ParamsNode);

            int index = 0;
            foreach (string perkId in _stack.Perks)
            {
                PerkControllers[index].Init(_manager, _perksViewDescription.PerkDescriptions[perkId], _perksRarityColorSets, _stack, true, null);
                index++;
            }

            while (index < PerkControllers.Count)
            {
                PerkControllers[index].Init(_manager, null, _perksRarityColorSets, _stack, true, null);
                PerkControllers[index].SetEmpty();
                index++;
            }

            SkipRouletteButtonGO.SetSafeActive(true);
            SkipRouletteButton.onClick.AddListener(OnSkipButtonPressed);
            _petUiController = PetDrawHelper.GetPetUiController<DogUiController>(_manager, _stack, PetRoot, false);
            _petUiController.SetStandAnimation();
            ModelRenderer.StartRender(false);
            SpecialOfferController.gameObject.SetActive(false);
            _health = _manager.Player.Character.Stats["health"];
            _health.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4eec63c
        private void OnSkipButtonPressed()
        {
            foreach (PetPerkViewController perkController in PerkControllers)
            {
                perkController.OnAnimationFinished -= OnAnimated;
                perkController.Dispose();
            }

            int index = 0;
            foreach (string perkId in _stack.Perks)
            {
                PetPerkViewController perkController = PerkControllers[index];
                perkController.Init(_manager, _perksViewDescription.PerkDescriptions[perkId], _perksRarityColorSets, _stack, true, null);
                perkController.Group.blocksRaycasts = true;
                index++;
            }

            SkipRouletteButtonGO.SetSafeActive(false);
            ConfirmButton.interactable = true;
            _isPlayingAnimation = false;
            ShowSpecialOffer();
        }

        // PORTED_RVA: 0x4eed26c
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (newValue <= 0.0)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4ee7ff0
        public void ForceHide()
        {
            IsFastClose = true;
            Hide();
        }

        // PORTED_RVA: 0x4ee955c
        public void AnimationPerkAppearance()
        {
            _isPlayingAnimation = true;
            ConfirmButton.interactable = false;
            _animationCounter = 0;

            int index = 0;
            foreach (PetPerkViewController perkController in PerkControllers)
            {
                perkController.PrepareForAnimatedAppearance();
                if (index < _stack.PerksCount)
                {
                    perkController.OnAnimationFinished += OnAnimated;
                    perkController.Animate(perkController.StartAnimationDelay * index, _dialogContentView);
                }
                else
                {
                    perkController.Root.SetSafeActive(false);
                }

                index++;
            }
        }

        // PORTED_RVA: 0x4eed288
        private void OnAnimated(PetPerkViewController controller)
        {
            controller.OnAnimationFinished -= OnAnimated;
            _animationCounter++;
            if (_animationCounter < _stack.PerksCount)
            {
                return;
            }

            _isPlayingAnimation = false;
            ConfirmButton.interactable = true;
            SkipRouletteButtonGO.SetSafeActive(false);
            ShowSpecialOffer();
        }

        // PORTED_RVA: 0x4eed390
        public override void OnSubmit(BaseEventData eventData)
        {
            if (!_isPlayingAnimation)
            {
                base.OnSubmit(eventData);
            }
        }

        // PORTED_RVA: 0x4eed3a4
        protected override void OnBackgroundButtonClick()
        {
            if (!_isPlayingAnimation)
            {
                base.OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4eed3b8
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x4eecb74
        private void ShowSpecialOffer()
        {
            foreach (KeyValuePair<string, object> pair in _dialogContentView.ParamsNode.TryGetNode("dogs_special_offers"))
            {
                IDictionary<string, object> offerNode = (IDictionary<string, object>)pair.Value;
                IDictionary<string, object> requirementNode = offerNode.TryGetNode("requirement");
                IRequirement requirement = FactoryManager.Factory.Build<IRequirement>(
                    requirementNode.GetString("type", string.Empty),
                    new object[] { requirementNode });
                var arguments = new Arguments();
                arguments.AddDouble("rank", _stack.Rank);
                arguments.AddDouble("gender", _stack.Gender);
                arguments.AddString("breed", _stack.PetDescription.Breed);
                arguments.AddEntity("location", _manager.LocationsManager.Current);
                if (requirement.Check(_manager.Player, arguments))
                {
                    SpecialOfferController.gameObject.SetActive(true);
                    SpecialOfferController.Init(_manager, _stack, offerNode);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4eed3d4
        private void InnerDispose()
        {
            if (_health != null)
            {
                _health.AmountChanged -= OnHealthAmountChanged;
            }

            SkipRouletteButton.onClick.RemoveListener(OnSkipButtonPressed);
            _isPlayingAnimation = false;
            if (_petUiController != null)
            {
                _petUiController.Dispose();
            }

            ModelRenderer.InterruptRender();
            _sceneController.UiController.UiLightController.Release();
            _sceneController.UiController.UiLightController.SetBright();
            foreach (PetPerkViewController perkController in PerkControllers)
            {
                perkController.OnAnimationFinished -= OnAnimated;
                perkController.Dispose();
            }

            SpecialOfferController.Dispose();
        }

        // PORTED_RVA: 0x4eed8dc
        public override void Dispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }

            OnOkClick = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4eed904
        public PuppyGrownUpDialog()
        {
        }
    }
}
