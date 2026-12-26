// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.GraveDialogController
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class GraveDialogController : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private GraveDialogContainer _container;
        private IResource _rsource;
        private Arguments _arguments;
        private LocationObjectModel _locationObject;
        private InventoryButtonsHandler _buttonsHandler;
        private GraveDialogViewDescription _view;
        private LocationSbyteObjectComponentDescription _skin;
        private LocationModel _currentLocation;
        private const string AmountStr = "{0}/100";

        // PORTED_RVA: 0x50c98e4
        public override string DialogId => "grave";

        // PORTED_RVA: 0x50c9924
        protected override void OnInit()
        {
            _view = Manager.References.GraveDialogViewDescription;
        }

        // PORTED_RVA: 0x50c9958
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50c9970
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<GraveDialogContainer>("grave_dialog");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            InventoryUiController.Container.CloseButton.onClick.AddListener(OnCloseClick);

            _currentLocation = Manager.LocationsManager.Current;
            _arguments = new Arguments();
            _arguments.AddEntity("location", _currentLocation);
            _rsource = _currentLocation.Resources[_view.GraveResourceId];
            _locationObject = GetParam<LocationObjectModel>("grave");
            _skin = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>("location_sbyte");
            UpdateView();
            _container.StackDropController.Init(Manager, InventoryUiController, _view.PriceStackIds);
            _container.StackDropController.OnDropStack += OnDropStack;
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            ResetAnimation();
        }

        // PORTED_RVA: 0x50ca0b4
        private void PlayAnimation()
        {
            Animation animation = _container.Animation;
            animation[animation.clip.name].speed = 1f;
            animation[animation.clip.name].time = 0f;
            animation.Play();
        }

        // PORTED_RVA: 0x50ca01c
        private void ResetAnimation()
        {
            Animation animation = _container.Animation;
            animation[animation.clip.name].speed = -1f;
            animation[animation.clip.name].time = 0f;
            animation.Play();
        }

        // PORTED_RVA: 0x50c9df8
        private void UpdateView()
        {
            int skinIndex = _skin.GetAmount(_currentLocation, _locationObject);
            GraveSkinViewDescription skinDesc = _view.Skins[skinIndex.ToString()];
            _container.AmountLabel.text = string.Format("{0}/100", skinDesc.Amount);
            if (!string.IsNullOrEmpty(skinDesc.StackId))
            {
                string spriteName = Manager.References.InventoryStackViews[skinDesc.StackId].Sprite;
                _container.CellIcon.sprite = Manager.LoadManager.GetSprite(spriteName);
                _container.CellIcon.SetPreparedColor(new Color(1f, 1f, 1f, 1f));
            }
            else
            {
                _container.CellIcon.sprite = _container.DefaultSprite;
                _container.CellIcon.SetPreparedColor(new Color(1f, 1f, 1f, 0.78431374f));
            }

            _container.CellIcon.SetNativeSize();
        }

        // PORTED_RVA: 0x50ca14c
        private void OnDropStack(IInventoryCell cell)
        {
            int oldLevel = _skin.GetAmount(_currentLocation, _locationObject);
            GraveSkinViewDescription targetSkin = _view.GetSkin(cell.Stack.Id);
            if (targetSkin == null)
            {
                return;
            }

            int newLevel = int.Parse(targetSkin.Id);
            if (newLevel <= oldLevel)
            {
                return;
            }

            GraveSkinViewDescription oldSkin = _view.Skins[oldLevel.ToString()];
            _rsource.SetAmount(_rsource.GetAmount() + (targetSkin.Amount - oldSkin.Amount));
            cell.Stack.ChangeAmount(-1);
            _skin.SetAmount(_currentLocation, _locationObject, (sbyte)newLevel);
            GraveSkinViewDescription newSkin = _view.Skins[newLevel.ToString()];
            if (oldLevel < 2)
            {
                Manager.References.Rewards[newSkin.OnceGraveRewardId].Reward.Award(Player, _arguments);
            }

            Manager.References.Rewards[newSkin.GraveRewardId].Reward.Award(Player, _arguments);
            UpdateView();
            PlayAnimation();
            Manager.SoundManager.PlaySound("sounds_mexican_event_grave");
        }

        // PORTED_RVA: 0x50ca8dc
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50cab44
        public void OnCancel(BaseEventData eventData)
        {
            OnCloseClick();
        }

        // PORTED_RVA: 0x50cab7c
        protected override void OnNativeReturn()
        {
            OnCloseClick();
        }

        // PORTED_RVA: 0x50ca974
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }

            _buttonsHandler = null;
            if (_container != null)
            {
                _container.StackDropController.OnDropStack -= OnDropStack;
                _container.StackDropController.Dispose();
                _container = null;
            }

            _skin = null;
            _arguments = null;
            _currentLocation = null;
        }

        // PORTED_RVA: 0x50cab48
        private void OnCloseClick()
        {
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x50cab80
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50cab84
        public GraveDialogController()
        {
        }
    }
}
