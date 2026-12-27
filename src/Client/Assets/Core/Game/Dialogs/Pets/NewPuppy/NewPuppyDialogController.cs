// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.NewPuppy.NewPuppyDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Pets.NewPuppy
{
    public class NewPuppyDialogController : ModalDialogController
    {
        [Space]
        public PickColorPanelController PickColorPanelController;
        public RandomColorSelectorController RandomColorSelectorController;

        [Space]
        public Button RandomNicknameButton;
        public CustomText Nickname;
        public Button RenameButton;
        public Image GenderImage;

        [Space]
        public Transform DogPlacer;
        public RawImageModelContainer ModelRenderer;
        public CustomText RankText;

        private IMainSceneController _sceneController;
        private IResource _health;
        private ContentView _referencesContentView;
        private ChildPetInventoryStack _stack;
        private PuppyUiController _petUiController;
        private List<string> _parentColors;

        // PORTED_RVA: 0x4eee078
        protected override void OnInit()
        {
            _sceneController = (IMainSceneController)_manager.GameSceneManager.CurrentScene.SceneController;
            _health = _manager.Player.Character.Stats["health"];
            _referencesContentView = _manager.References.ContentViews["new_puppy_dialog"];
            PickColorPanelController.Container.Root.SetSafeActive(false);
            if (RandomColorSelectorController.Container.Root.activeSelf)
            {
                RandomColorSelectorController.Container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4eee228
        private void OnRenameButtonClicked()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RenameDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<RenameDialogController>("rename");
            dialog.SetName(_stack.Name);
            dialog.AddOnConfirm(OnRenamingConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4eee36c
        private void OnRenamingConfirmed(string name)
        {
            _stack.SetName(name);
            Nickname.text = name;
        }

        // PORTED_RVA: 0x4eee3d8
        public void SetNewPuppy(ChildPetInventoryStack stack)
        {
            _stack = stack;
            RenameButton.onClick.AddListener(OnRenameButtonClicked);
            RandomNicknameButton.onClick.AddListener(OnRandomNameButtonClicked);
            _parentColors = new List<string>(_stack.ParentColors);
            if (_parentColors.Count < 2 || _parentColors[0] == _parentColors[1])
            {
                RandomColorSelectorController.Init(_manager, _stack);
            }
            else
            {
                PickColorPanelController.Init(_manager, _stack);
            }

            string genderKey = _stack.Gender == 0 ? "male_gender_icon_id" : "female_gender_icon_id";
            GenderImage.sprite = _manager.LoadManager.GetSprite(_referencesContentView.ParamsNode.GetString(genderKey, string.Empty));
            RankText.text = TextHelper.ArabicToRoman(_stack.Rank + 1);
            SetRandomName();
            _petUiController = PetDrawHelper.GetPetUiController<PuppyUiController>(_manager, _stack, DogPlacer, false);
        }

        // PORTED_RVA: 0x4eef0d4
        protected override void OnShow()
        {
            base.OnShow();
            _health.AmountChanged += OnHealthAmountChanged;
            ModelRenderer.StartRender(false);
            _sceneController.UiController.UiLightController.Take();
            _sceneController.UiController.UiLightController.Light.intensity = 0.3f;
        }

        // PORTED_RVA: 0x4eef3b8
        protected override void OnHide()
        {
            base.OnHide();
            _health.AmountChanged -= OnHealthAmountChanged;
            ModelRenderer.InterruptRender();
            _sceneController.UiController.UiLightController.Release();
            _sceneController.UiController.UiLightController.SetBright();
            if (_parentColors.Count < 2)
            {
                RandomColorSelectorController.Dispose();
            }
            else
            {
                PickColorPanelController.Dispose();
                string rewardId = _referencesContentView.ParamsNode.GetString("pick_color_hide_reward_id", "null");
                Arguments args = new Arguments();
                args.AddEntity("player", _manager.Player);
                args.AddEntity("location", _manager.LocationsManager.Current);
                args.AddString("color", _stack.Color);
                _manager.References.Rewards[rewardId].Reward.Award(_manager.Player, args);
            }
            RenameButton.onClick.RemoveListener(OnRenameButtonClicked);
            RandomNicknameButton.onClick.RemoveListener(OnRandomNameButtonClicked);
            _petUiController.Dispose();
        }

        // PORTED_RVA: 0x4eefa18
        private void OnRandomNameButtonClicked()
        {
            SetRandomName();
        }

        // PORTED_RVA: 0x4eeef58
        private void SetRandomName()
        {
            List<string> names = _stack.Gender == 0
                ? _manager.References.PetNamesView.MaleNames
                : _manager.References.PetNamesView.FemaleNames;
            string translated = LocalizationManager.GetTermTranslation(names[Random.Range(0, names.Count)], true);
            Nickname.text = translated;
            _stack.SetName(Nickname.text);
        }

        // PORTED_RVA: 0x4eefa1c
        public override void Dispose()
        {
            base.Dispose();
            _stack = null;
        }

        // PORTED_RVA: 0x4eefa40
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                _petUiController.Dispose();
                Hide();
            }
        }

        // PORTED_RVA: 0x4eefb18
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4eefb1c
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4eefb20
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4eefbb4
        public NewPuppyDialogController()
        {
        }
    }
}
