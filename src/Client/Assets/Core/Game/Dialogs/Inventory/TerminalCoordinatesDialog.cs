// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TerminalCoordinatesDialog
using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TerminalCoordinatesDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private TerminalCoordinatesContainer _container;
        private TerminalCoordinatesViewDescription _view;
        private IActionDescription _terminalAction;
        private BattleController _battleController;
        private Arguments _arguments;
        private IResource _coordsResourse;
        private InventoryButtonsHandler _buttonsHandler;

        public override string DialogId
        {
            // PORTED_RVA: 0x507da2c
            get => "terminal_coords";
        }

        // PORTED_RVA: 0x507da6c
        protected override void OnInit()
        {
            _view = new TerminalCoordinatesViewDescription(DialogDescription.Params);
            _terminalAction = Manager.References.Actions[_view.ActionId];
            _coordsResourse = Player.Resources[_view.CoordsResourseId];
        }

        // PORTED_RVA: 0x507dbd8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x507dbf0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<TerminalCoordinatesContainer>("terminal_coordinates");
            _container.StackDropController.Init(Manager, InventoryUiController, _view.PriceStackIds);
            _container.StackDropController.OnDropStack += OnStackDrop;
            _container.StackDropController.OnDragBegin += OnStackDragBegin;
            _container.StackDropController.OnDragEnd += OnStackDragEnd;
            _container.NCounterAnimation.Format = "0.00000";
            _container.ECounterAnimation.Format = "0.00000";
            _battleController = (BattleController)DialogsController.SceneController;
            _arguments = new Arguments();
            _arguments.AddEntity("location", _battleController.Location);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            if (_coordsResourse.GetAmount() == 0.0)
            {
                DefaultState();
            }
            else
            {
                ActiveState(false);
            }
            _container.ProgressAnimation.StopAndReset();
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            InventoryUiController.Container.Root.gameObject.SetActive(true);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
        }

        // PORTED_RVA: 0x507e148
        private void DefaultState()
        {
            _container.CellIcon.SetAlpha(0.5f);
            _container.CaptionLabel.text = LocalizationManager.GetTermTranslation(_view.NoDataText);
            _container.CaptionLabel.color = _container.ColorNoData;
            _container.StateLabel.text = LocalizationManager.GetTermTranslation(_view.ConnectDeviceText);
            _container.CoordsGo.SetSafeActive(false);
            if (_container.TimerGo.activeSelf)
            {
                _container.TimerGo.SetActive(false);
            }
        }

        // PORTED_RVA: 0x507e2ac
        private void ActiveState(bool animateCounters)
        {
            _container.CellIcon.SetAlpha(0.5f);
            TerminalCoordinateViewDescription coordView = _view.Coords[_coordsResourse.GetAmount().ToString()];
            if (animateCounters)
            {
                _container.NCounterAnimation.From = Random.Range(10f, 99f);
                _container.NCounterAnimation.To = coordView.N;
                _container.ECounterAnimation.From = Random.Range(10f, 99f);
                _container.ECounterAnimation.To = coordView.E;
                _container.ECounterAnimation.Play();
                _container.NCounterAnimation.Play();
            }
            else
            {
                _container.NCounterAnimation.From = coordView.N;
                _container.NCounterAnimation.StopAndReset();
                _container.ECounterAnimation.From = coordView.E;
                _container.ECounterAnimation.StopAndReset();
            }
            _container.CaptionLabel.text = LocalizationManager.GetTermTranslation(_view.HasDataText);
            _container.CaptionLabel.color = _container.ColorHasData;
            _container.StateLabel.text = LocalizationManager.GetTermTranslation(_view.CoordsText);
            _container.CoordsGo.SetSafeActive(true);
            _container.TimerGo.SetSafeActive(true);
            StartCoroutine(EventTimer());
        }

        // PORTED_RVA: 0x507e98c
        private IEnumerator EventTimer()
        {
            TerminalCoordinateViewDescription coordView = _view.Coords[_coordsResourse.GetAmount().ToString()];
            double eventTs = Manager.Player.GlobalMapMovement.Events[coordView.EventId].Ts;
            if (_coordsResourse.GetAmount() > 0.0 && Manager.TsNow.Now < eventTs)
            {
                double remaining = eventTs - Manager.TsNow.Now;
                while (remaining > 0.0)
                {
                    remaining = eventTs - Manager.TsNow.Now;
                    _container.TimerLabel.text = TextHelper.ParsTime(remaining + 1.0);
                    yield return new WaitForSeconds(1f);
                }
                DefaultState();
                yield break;
            }
            _container.TimerLabel.text = TextHelper.ParsTime((double)coordView.Time);
        }

        // PORTED_RVA: 0x507e9f8
        private void Animate(IInventoryStack inventoryStack)
        {
            _container.CellIcon.SetAlpha(1f);
            _container.CaptionLabel.text = LocalizationManager.GetTermTranslation(_view.NoDataText);
            _container.CaptionLabel.color = _container.ColorNoData;
            _container.CoordsGo.SetSafeActive(false);
            _container.TimerGo.SetSafeActive(false);
            _container.StateLabel.text = LocalizationManager.GetTermTranslation(_view.LoadingText);
            _container.ProgressAnimation.AddOnFinish(OnAnimate);
            _container.ProgressAnimation.Play();
        }

        // PORTED_RVA: 0x507ebe4
        private void OnAnimate(TweenAnimation tweenAnimation)
        {
            Manager.SoundManager.PlaySound("sounds/other/access_garanted");
            ActiveState(true);
        }

        // PORTED_RVA: 0x507ec74
        private void OnStackDrop(IInventoryCell cell)
        {
            if (!_terminalAction.Check(Manager.Player, _arguments))
            {
                return;
            }
            _terminalAction.Make(Manager.Player, _arguments);
            Animate(cell.Stack);
        }

        // PORTED_RVA: 0x507ee64
        private void OnStackDragBegin(IInventoryCell cell)
        {
            _container.CellHilight.gameObject.SetActive(_coordsResourse.GetAmount() == 0.0);
        }

        // PORTED_RVA: 0x507ef2c
        private void OnStackDragEnd()
        {
            _container.CellHilight.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x507e5f8
        protected override void OnHide()
        {
            StopAllCoroutines();
            InventoryUiController.Hide();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            InventoryUiController.Container.Root.gameObject.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            InnterDispose();
            _battleController = null;
            _arguments = null;
        }

        // PORTED_RVA: 0x507e750
        private void InnterDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            if (_container == null)
            {
                return;
            }
            _container.StackDropController.OnDropStack -= OnStackDrop;
            _container.StackDropController.OnDragBegin -= OnStackDragBegin;
            _container.StackDropController.OnDragEnd -= OnStackDragEnd;
            _container.StackDropController.Dispose();
            _container.NCounterAnimation.Stop();
            _container.ECounterAnimation.Stop();
            _container.ProgressAnimation.Stop();
            _container = null;
        }

        // PORTED_RVA: 0x507ef54
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x507ef5c
        protected override void OnDispose()
        {
            StopAllCoroutines();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            InnterDispose();
            _battleController = null;
            _arguments = null;
        }

        // PORTED_RVA: 0x507f05c
        public TerminalCoordinatesDialog()
        {
        }
    }
}
