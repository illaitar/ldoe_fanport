// PORTED_CLASS: Assets.Core.Game.Dialogs.BikeControlsSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Either;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    public class BikeControlsSettingsController : ControllerBase
    {
        public GameObject Root;
        public List<BikeControlsButtonController> Buttons;
        public BikeSettingsParamsContainer ParamsContainer;

        private Selection<BikeControlsButtonController> _selection;
        private GameManager _gameManager;
        private bool _hasTransport;
        private IMainSceneController _mainSceneController;

        // PORTED_RVA: 0x4d220bc
        public void Init(GameManager manager, IMainSceneController sceneController)
        {
            _mainSceneController = sceneController;
            _gameManager = manager;
            _hasTransport = _gameManager.References.Requirements["show_bike_control_settings"].Requirement.Check(_gameManager.Player);
            Root.SetSafeActive(_hasTransport);

            if (_hasTransport)
            {
                _selection = new Selection<BikeControlsButtonController>();
                foreach (BikeControlsButtonController button in Buttons)
                {
                    button.Init(_selection, ParamsContainer);
                }

                int savedId = LdoePlayerPrefs.GetInt("bike_controls", 0);
                foreach (BikeControlsButtonController button in Buttons)
                {
                    if (button.Id == savedId)
                    {
                        _selection.Item = button;
                        break;
                    }
                }

                AttachSelection();
            }

            CallInited();
        }

        // PORTED_RVA: 0x4d22544
        private void AttachSelection()
        {
            _selection.Selected += OnSelectionChanged;
        }

        // PORTED_RVA: 0x4d225e8
        private void DetachSelection()
        {
            _selection.Selected -= OnSelectionChanged;
        }

        // PORTED_RVA: 0x4d2268c
        private void OnSelectionChanged(Selection<BikeControlsButtonController> self, BikeControlsButtonController olditem, BikeControlsButtonController newitem)
        {
            BattleController battleController = _mainSceneController as BattleController;
            if (battleController == null)
            {
                return;
            }

            IEither<bool, TransportControlButtonsController> either = battleController.BattleUiController.Container.MainUiController.TryGetUiItem<TransportControlButtonsController>("transport_buttons_controller");
            if (either.IsRight)
            {
                either.AsRight.Container.State.State = newitem.Id;
            }
        }

        // PORTED_RVA: 0x4d2288c
        public override void Dispose()
        {
            if (InitedController)
            {
                if (_hasTransport)
                {
                    DetachSelection();
                    foreach (BikeControlsButtonController button in Buttons)
                    {
                        button.Dispose();
                    }
                }

                _mainSceneController = null;
                CallDisposed();
            }
        }

        // PORTED_RVA: 0x4d229fc
        public BikeControlsSettingsController()
        {
        }
    }
}
