// PORTED_CLASS: Assets.Core.Game.Dialogs.Customization.CustomizationDialog
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Customization
{
    public class CustomizationDialog : DialogController
    {
        public CustomizationDialogContainer Container;
        private CustomizationViewDescription _view;
        private IResource _gender;
        private int _genderStart;
        private int _genderCurrent;
        private bool _isFirstTime;
        private bool _levelLoaded;
        private bool _statChanged;
        private CharacterContainer _uiCharacterContainer;
        private GameObject _uiCharacterGo;
        private IServerCommandModel _commandModel;
        private CharacterGenerationData _currentUiView;

        // PORTED_RVA: 0x520bfac
        public override string DialogId => "customization";

        // PORTED_RVA: 0x520bfec
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x520c004
        protected override void OnInit()
        {
            _view = new CustomizationViewDescription(DialogDescription.Params);
            _commandModel = Manager.Player.ServerCommandModel;
        }

        // PORTED_RVA: 0x520c0a0
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _statChanged = false;
            _isFirstTime = GetParam("isFirstTime", false);
            Container.Canvas.overrideSorting = _isFirstTime;
            _gender = Manager.Player.Character.Stats[_view.StatGender];
            _genderStart = (int)_gender.GetAmount();
            _genderCurrent = _genderStart;
            Container.SkinColor.Init(Manager, _view.Stats["skin_color"]);
            Container.HairColor.Init(Manager, _view.Stats["hair_color"]);
            Container.HairStyle.Init(Manager, _view.Stats[_genderStart == 0 ? "hair_man" : "hair_woman"]);
            Container.BeardStyle.Init(Manager, _view.Stats["beard"]);
            Attach();
            if (_isFirstTime && Container.CharacterGeneration != null)
            {
                Container.CharacterGeneration.Init(Manager, false);
            }

            Container.CancelButtonGo.SetSafeActive(!_isFirstTime);
            Container.BeardStyle.SetActive(_genderStart == 0);
            Container.MaleGenderSelectionImage.enabled = _genderStart == 0;
            Container.FemaleGenderSelectionImage.enabled = _genderStart != 0;
            OnSetPlayerName(Manager.Player.Name);
            ChangeHairStyleByGender(_genderStart == 0);
            UpdateCharacterUi(true);
            Container.CharacterRenderer.StartRender(false);
            UpdateConfirmButton();
            if (!string.IsNullOrEmpty(Manager.Player.Uid))
            {
                Manager.AnalyticsManager.OpenCustomizationDialogWindow();
            }
        }

        // PORTED_RVA: 0x520d1c0
        protected override void OnHide()
        {
            Container.CharacterRenderer.InterruptRender();
            Container.Root.SetActive(false);
            Detach();
            InnerDispose();
            if (_uiCharacterGo != null)
            {
                Object.Destroy(_uiCharacterGo);
            }
        }

        // PORTED_RVA: 0x520d96c
        private bool CheckChanged()
        {
            return Container.SkinColor.IsChanged
                || Container.HairColor.IsChanged
                || Container.HairStyle.IsChanged
                || (Container.BeardStyle.IsChanged && _genderCurrent == 0)
                || _genderStart != _genderCurrent;
        }

        // PORTED_RVA: 0x520da0c
        private void OnStatChanged()
        {
            UpdateCharacterUi(false);
            _statChanged = CheckChanged();
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x520d0e4
        private void UpdateConfirmButton()
        {
            Container.ConfirmButton.interactable = (_isFirstTime || _statChanged) && _commandModel.IsEmpty;
        }

        // PORTED_RVA: 0x520da3c
        private void LoadCharacterUi(bool man)
        {
            string prefabName = man ? "prefab_character_man_ui" : "prefab_character_woman_ui";
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>(prefabName);
            _uiCharacterGo = Object.Instantiate(prefab, Container.CharacterRoot, false);
            Container.CharacterRoot.parent.gameObject.ChangeLayers(GetLayer(_isFirstTime));
            Container.CharacterRenderer.enabled = true;
            Container.CharacterRenderer.Camera.cullingMask = 1 << _uiCharacterGo.layer;
            _uiCharacterContainer = _uiCharacterGo.GetComponent<CharacterContainer>();
            _uiCharacterContainer.AnimatorController.Init(Manager.Player.Character, man ? CharacterGender.Male : CharacterGender.Female);
        }

        // PORTED_RVA: 0x520dc68
        private static string GetLayer(bool isFirstTime)
        {
            return isFirstTime ? "AttackTarget" : "UIRenderTexture";
        }

        // PORTED_RVA: 0x520d8dc
        private void UnloadCharacterUi()
        {
            if (_uiCharacterGo != null)
            {
                Object.Destroy(_uiCharacterGo);
            }
        }

        // PORTED_RVA: 0x520cd1c
        private void UpdateCharacterUi(bool reloadGender)
        {
            if (reloadGender)
            {
                UnloadCharacterUi();
                LoadCharacterUi(_genderCurrent == 0);
            }

            CharacterSkins skins = Manager.Player.Character.Skins;
            int legs = skins.GetCurrentSkinByCategory(BodyPartTypes.LEGS, SkinCategories.PANTS).ViewDescription.GetBodyPartPreview(_genderCurrent, BodyPartTypes.LEGS, 0, true);
            int chest = skins.GetCurrentSkinByCategory(BodyPartTypes.CHEST, SkinCategories.PANTS).ViewDescription.GetBodyPartPreview(_genderCurrent, BodyPartTypes.CHEST, 0, true);
            CharacterGenerationData view = new CharacterGenerationData(
                _view,
                _genderCurrent,
                Container.SkinColor.CurrentValue,
                Container.HairColor.CurrentValue,
                Container.HairStyle.CurrentValue,
                Container.BeardStyle.CurrentValue,
                -1,
                -1,
                chest,
                legs,
                0,
                -1,
                true);
            view.SetCacheVariant(2);
            ReleaseBody(_currentUiView);
            _currentUiView = view;
            GetCharacterGenerator().GenerateBody(_uiCharacterContainer.MeshRenderer, _currentUiView, true);
        }

        // PORTED_RVA: 0x520dcd0
        private void ReleaseBody(CharacterGenerationData data)
        {
            CharacterGenerationController generator = GetCharacterGenerator();
            if (data.MashesModificationsData != null)
            {
                generator.ReleaseBody(data, false);
            }
        }

        // PORTED_RVA: 0x520dd24
        private CharacterGenerationController GetCharacterGenerator()
        {
            return SceneController == null ? Container.CharacterGeneration : SceneController.CharacterGeneration;
        }

        // PORTED_RVA: 0x520ddfc
        private void OnMaleGenderButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            SetGender(0);
        }

        // PORTED_RVA: 0x520df2c
        private void OnFemaleGenderButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            SetGender(1);
        }

        // PORTED_RVA: 0x520de64
        private void SetGender(int genderValue)
        {
            Container.MaleGenderSelectionImage.enabled = genderValue == 0;
            Container.FemaleGenderSelectionImage.enabled = genderValue != 0;
            Container.BeardStyle.SetActive(genderValue == 0);
            int prevGender = _genderCurrent;
            _genderCurrent = genderValue;
            if (prevGender != genderValue)
            {
                ChangeHairStyleByGender(genderValue == 0);
            }

            UpdateCharacterUi(prevGender != genderValue);
            _statChanged = CheckChanged();
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x520df94
        private void OnRenameButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            var showMessageNotifyDialog = Manager.ModalDialogsManager.ShowMessageNotifyDialog;
            long cooldownEnd = Manager.SyncGameManager.Models.UserEntities.UserEntity.TagTs.Value;
            double remainingMs = cooldownEnd - Manager.SyncGameManager.UserNow.Get;
            if (remainingMs > 0.0)
            {
                string messageTemplate = LocalizationManager.GetTermTranslation("sync_change_nickname_cooldown_message");
                string formattedMessage = string.Format(messageTemplate, TextHelper.ParsTime(remainingMs / 1000.0));
                string caption = LocalizationManager.GetTermTranslation("sync_change_nickname_cooldown_caption");
                showMessageNotifyDialog.SetText(caption, formattedMessage);
                showMessageNotifyDialog.Show();
                return;
            }

            if (Manager.SyncGameManager.Models.UserEntities.UserEntity.Party.InParty)
            {
                string caption = LocalizationManager.GetTermTranslation("sync_change_nickname_cooldown_caption");
                string message = LocalizationManager.GetTermTranslation("sync_change_nickname_in_party_error");
                showMessageNotifyDialog.SetText(caption, message);
                showMessageNotifyDialog.Show();
                return;
            }

            if (Manager.SyncGameManager.Models.UserEntities.UserTempEntity.IncomingPendingInvite.HasPendingInvite())
            {
                string caption = LocalizationManager.GetTermTranslation("sync_change_nickname_cooldown_caption");
                string message = LocalizationManager.GetTermTranslation("sync_change_nickname_pending_invite_error");
                showMessageNotifyDialog.SetText(caption, message);
                showMessageNotifyDialog.Show();
                return;
            }

            Manager.ModalDialogsManager.SyncRenameDialog.Show();
        }

        // PORTED_RVA: 0x520e6cc
        private void OnConfirmButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_levelLoaded)
            {
                return;
            }

            if (_isFirstTime || Manager.References.Requirements[_view.FreeRequirementId].Requirement.Check(Player))
            {
                SetCharacterStats();
                ChangeCharacterView();
                Close();
                return;
            }

            ConfirmDonateDialog confirmDialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            if (confirmDialog.IsShow)
            {
                return;
            }

            double amount = Manager.References.Amounts[_view.PriceAmountId].Amount.Generate(Player);
            confirmDialog.SetText(_view.ConfirmDialogContentId, amount.ToString(CultureInfo.InvariantCulture));
            confirmDialog.AddOnConfirm(OnBuyConfirm);
            confirmDialog.Show();
        }

        // PORTED_RVA: 0x520eb14
        private void SetCharacterStats()
        {
            _gender.SetAmount(_genderCurrent);
            Container.SkinColor.SetStat();
            Container.HairColor.SetStat();
            Container.HairStyle.SetStat();
            Container.BeardStyle.SetStat();
        }

        // PORTED_RVA: 0x520f074
        private void OnBuyConfirm(bool result)
        {
            if (!result)
            {
                return;
            }

            var syncPrice = Manager.References.SyncPrices[_view.PriceId];
            if (!syncPrice.Check(Manager.Player))
            {
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object> { { "category", "money" } });
                return;
            }

            if (!_commandModel.IsEmpty)
            {
                return;
            }

            var command = new CustomizationCommand(
                "customization",
                Manager.Player,
                _genderCurrent,
                Container.SkinColor.CurrentValue,
                Container.HairColor.CurrentValue,
                Container.HairStyle.CurrentValue,
                Container.BeardStyle.CurrentValue,
                syncPrice.GetAmount(Manager.Player),
                syncPrice.ResourceId);
            Manager.SoundManager.PlaySound("sounds_other_coin");
            _commandModel.AddAction(command);
        }

        // PORTED_RVA: 0x520f598
        private void OnClear()
        {
            _commandModel.OnActionClear -= OnClear;
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x520f694
        private void OnAdded(IClientCommand command)
        {
            _commandModel.OnActionAdded -= OnAdded;
            UpdateConfirmButton();
        }

        // PORTED_RVA: 0x520f790
        private void OnExecute()
        {
            _commandModel.OnExecuted -= OnExecute;
            UpdateConfirmButton();
            ChangeCharacterView();
            Close();
        }

        // PORTED_RVA: 0x520ec2c
        private void ChangeCharacterView()
        {
            if (SceneController == null)
            {
                return;
            }

            BattleController battleController = SceneController as BattleController;
            if (_genderStart != _genderCurrent && battleController != null)
            {
                _levelLoaded = true;
                var movement = Manager.Player.GlobalMapMovement;
                movement.SetLocation(movement.GlobalMapLocationDescription, movement.CurrentLevel, movement.EntranceSlot);
                battleController.Location.StopOnLeave();
            }
            else
            {
                CharacterGenerationData data = new CharacterGenerationData(Manager, SceneController.CharacterModelView, false, true, true);
                GetCharacterGenerator().GenerateBody(SceneController.GetEquipRenderers(), data, true, true, true);
            }

            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x520f89c
        private void OnCloseClick()
        {
            Close();
        }

        // PORTED_RVA: 0x520eefc
        private void Close()
        {
            _commandModel.OnExecuted -= OnExecute;
            if (!_commandModel.IsEmpty)
            {
                return;
            }

            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x520f8a0
        protected override void OnNativeReturn()
        {
            if (SceneController != null)
            {
                Close();
            }
        }

        // PORTED_RVA: 0x520cb8c
        private void ChangeHairStyleByGender(bool isMan)
        {
            Container.HairStyle.OnChanged -= OnStatChanged;
            Container.HairStyle.Dispose();
            Container.HairStyle.Init(Manager, _view.Stats[isMan ? "hair_man" : "hair_woman"]);
            Container.HairStyle.OnChanged += OnStatChanged;
        }

        // PORTED_RVA: 0x520c5ec
        private void Attach()
        {
            Manager.Player.OnSetPlayerName += OnSetPlayerName;
            Container.MaleGenderButton.onClick.AddListener(OnMaleGenderButtonClick);
            Container.FemaleGenderButton.onClick.AddListener(OnFemaleGenderButtonClick);
            Container.RemameButton.onClick.AddListener(OnRenameButtonClick);
            Container.ConfirmButton.onClick.AddListener(OnConfirmButtonClick);
            Container.CancelButton.onClick.AddListener(OnCloseClick);
            Container.SkinColor.OnChanged += OnStatChanged;
            Container.HairColor.OnChanged += OnStatChanged;
            Container.HairStyle.OnChanged += OnStatChanged;
            Container.BeardStyle.OnChanged += OnStatChanged;
            _commandModel.OnExecuted += OnExecute;
            _commandModel.OnActionAdded += OnAdded;
            _commandModel.OnActionClear += OnClear;
        }

        // PORTED_RVA: 0x520cb68
        private void OnSetPlayerName(string newName)
        {
            Container.NameLabel.text = newName;
        }

        // PORTED_RVA: 0x520d21c
        private void Detach()
        {
            Manager.Player.OnSetPlayerName -= OnSetPlayerName;
            Container.MaleGenderButton.onClick.RemoveListener(OnMaleGenderButtonClick);
            Container.FemaleGenderButton.onClick.RemoveListener(OnFemaleGenderButtonClick);
            Container.RemameButton.onClick.RemoveListener(OnRenameButtonClick);
            Container.ConfirmButton.onClick.RemoveListener(OnConfirmButtonClick);
            Container.CancelButton.onClick.RemoveListener(OnCloseClick);
            Container.SkinColor.OnChanged -= OnStatChanged;
            Container.HairColor.OnChanged -= OnStatChanged;
            Container.HairStyle.OnChanged -= OnStatChanged;
            Container.BeardStyle.OnChanged -= OnStatChanged;
            _commandModel.OnActionClear -= OnClear;
            _commandModel.OnActionAdded -= OnAdded;
            _commandModel.OnExecuted -= OnExecute;
        }

        // PORTED_RVA: 0x520d79c
        private void InnerDispose()
        {
            Detach();
            Container.SkinColor.Dispose();
            Container.HairColor.Dispose();
            Container.HairStyle.Dispose();
            Container.BeardStyle.Dispose();
            if (SceneController != null || Container.CharacterGeneration != null)
            {
                ReleaseBody(_currentUiView);
            }

            _currentUiView = default;
        }

        // PORTED_RVA: 0x520f8c8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x520f8cc
        public CustomizationDialog()
        {
        }
    }
}
