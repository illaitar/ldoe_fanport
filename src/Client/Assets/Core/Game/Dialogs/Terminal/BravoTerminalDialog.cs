// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.BravoTerminalDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Terminal.Containers;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Terminal
{
    public class BravoTerminalDialog : DialogController, ISubmitHandler, IEventSystemHandler, ICancelHandler
    {
        [SerializeField]
        private BravoTerminalDialogContainer Container;
        private LocationModel _location;
        private BravoTerminalDialogViewDescription _viewDescription;

        // PORTED_RVA: 0x4dd28f0
        public override string DialogId => "bravo_terminal";

        // PORTED_RVA: 0x4dd3c78
        private bool CheckActiveRequirement => _viewDescription.ActiveBunkerRequirement.Check(Player);

        // PORTED_RVA: 0x4dd2930
        protected override void OnInit()
        {
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.ActivateButton.onClick.AddListener(ClickStartButton);
            _viewDescription = new BravoTerminalDialogViewDescription(DialogDescription.Params);
        }

        // PORTED_RVA: 0x4dd2fcc
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4dd2fe4
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _location = Manager.LocationsManager.Current;
            InitButtons(DialogDescription.Params);
            DrawCurrentState();
            Manager.ModelView.SecondsRate.OnTick += TickWaitRestart;
        }

        // PORTED_RVA: 0x4dd30d8
        private void InitButtons(IDictionary<string, object> paramsNode)
        {
            List<string> collectionResources = paramsNode.GetStringList("collection_resources");
            List<string> images = paramsNode.GetStringList("images");
            List<string> trapNameTerms = paramsNode.GetStringList("trap_name_terms");

            for (int i = 0; i < Container.ActivateButtons.Count; i++)
            {
                BravoTerminalDialogButtonController button = Container.ActivateButtons[i];
                button.Init(i, _location, Player.Resources[collectionResources[i]], _viewDescription.TriggerNames[i]);
                button.SetView(Manager.LoadManager.GetSprite(images[i]), trapNameTerms[i]);
                button.UpdateState();
                button.OnButtonClick += OnTrapActivateButtonClick;
            }
        }

        // PORTED_RVA: 0x4dd3418
        private void DrawCurrentState()
        {
            bool active = CheckActiveRequirement;
            Container.ButtonsCanvas.alpha = active ? 0.2f : 1f;
            Container.EnergyPalelState.State = active ? 0 : 1;
            Container.StartButtonText.text = LocalizationManager.GetTermTranslation(
                active ? _viewDescription.RestartButtonTextTerm : _viewDescription.StartButtonTextTerm);
            Container.ActivateButton.interactable = true;

            if (!active)
            {
                Container.ActivateButtonState.State = 0;
                Container.Desciption.text = LocalizationManager.GetTermTranslation(_viewDescription.StartDescriptionTerm);
                DrawUseEnergy();
                return;
            }

            bool canRestart = _viewDescription.RestartRequirement.Check(Player);
            if (canRestart)
            {
                Container.Desciption.text = LocalizationManager.GetTermTranslation(_viewDescription.RestartDescriptionTerm);
            }
            else
            {
                Container.ActivateButton.interactable = false;
                RefreshRestartTime();
            }
            Container.ActivateButtonState.State = canRestart ? 1 : 2;
        }

        // PORTED_RVA: 0x4dd3748
        protected override void OnHide()
        {
            Container.Root.SetActive(false);
            DisposeButtons();
            Manager.ModelView.SecondsRate.OnTick -= TickWaitRestart;
        }

        // PORTED_RVA: 0x4dd3804
        private void DisposeButtons()
        {
            for (int i = 0; i < Container.ActivateButtons.Count; i++)
            {
                BravoTerminalDialogButtonController button = Container.ActivateButtons[i];
                button.Dispose();
                button.OnButtonClick -= OnTrapActivateButtonClick;
            }
        }

        // PORTED_RVA: 0x4dd3d3c
        private void RefreshRestartTime()
        {
            double seconds = _viewDescription.RestartAmount.Generate(Player);
            Container.Desciption.text = LocalizationManager.GetTermTranslation(_viewDescription.WaitRestartDescriptionTerm)
                + "\n"
                + TextHelper.ParsTime((int)seconds + 1);
        }

        // PORTED_RVA: 0x4dd3f14
        private void DrawUseEnergy()
        {
            int used = CurrentUsedEnergy();
            int max = _viewDescription.MaxActivated;
            for (int i = 0; i < Container.UseEnergyIconStates.Count; i++)
            {
                Container.UseEnergyIconStates[i].State = i < max - used ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4dd4114
        private void TickWaitRestart()
        {
            if (!CheckActiveRequirement)
            {
                return;
            }
            if (_viewDescription.RestartRequirement.Check(Player))
            {
                DrawCurrentState();
            }
            else
            {
                RefreshRestartTime();
            }
        }

        // PORTED_RVA: 0x4dd420c
        private void OnTrapActivateButtonClick(int index)
        {
            if (CheckActiveRequirement)
            {
                return;
            }
            string trigger = _viewDescription.TriggerNames[index];
            bool isSet = _location.CheckTrigger(trigger);
            BravoTerminalDialogButtonController button = Container.ActivateButtons[index];
            if (!isSet && !CanEnableTrigger())
            {
                ShowMaxActivateNotify();
                return;
            }
            _location.SetTrigger(trigger, !isSet);
            DrawUseEnergy();
            button.UpdateState();
        }

        // PORTED_RVA: 0x4dd433c
        private bool CanEnableTrigger()
        {
            return CurrentUsedEnergy() < _viewDescription.MaxActivated;
        }

        // PORTED_RVA: 0x4dd4368
        private void ShowMaxActivateNotify()
        {
            Container.NotificationAnimation.Play();
        }

        // PORTED_RVA: 0x4dd4398
        private int CurrentUsedEnergy()
        {
            int count = 0;
            for (int i = 0; i < _viewDescription.TriggerNames.Count; i++)
            {
                if (_location.CheckTrigger(_viewDescription.TriggerNames[i]))
                {
                    count++;
                }
            }
            return count;
        }

        // PORTED_RVA: 0x4dd4450
        private void ClickStartButton()
        {
            bool active = CheckActiveRequirement;
            StartAction(Manager.References.Actions[active ? _viewDescription.RestartBunkerActionId : _viewDescription.StartBunkerActionId]);
            SendFloorAnalytics(active ? "restart" : "start");
            Manager.SoundManager.PlaySound("sounds_bunker_hard_mode_alarm");
            if (active)
            {
                DrawCurrentState();
                return;
            }
            Manager.SoundManager.PlaySound("sounds_interface_key_beep");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4dd45bc
        private void StartAction(IActionDescription action)
        {
            Arguments args = new Arguments();
            args.AddEntity("player", Player);
            args.AddEntity("location", _location);
            args.AddEntity("character", Player.Character);
            if (action.Check(Player, args))
            {
                action.Make(Player, args);
            }
        }

        // PORTED_RVA: 0x4dd47d8
        private void SendFloorAnalytics(string analyticsAction)
        {
            int value = 0;
            if (_location.CheckTrigger("radiation_stain_trigger")) value += 1;
            if (_location.CheckTrigger("bravo_water_trigger")) value += 10;
            if (_location.CheckTrigger("turret_deactivated")) value += 100;
            if (_location.CheckTrigger("ventilation_lock_trigger")) value += 1000;
            if (_location.CheckTrigger("bravo_patrol_door_trigger")) value += 10000;
            if (_location.CheckTrigger("bravo_loot_door_trigger")) value += 100000;
            Manager.AnalyticsManager.CustomTrack(true, true, "bunker_bravo", analyticsAction, _location.Id, value, string.Empty);
        }

        // PORTED_RVA: 0x4dd49f0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4dd49f8
        public void OnSubmit(BaseEventData eventData)
        {
        }

        // PORTED_RVA: 0x4dd49fc
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4dd4a04
        protected override void OnDispose()
        {
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.ActivateButton.onClick.RemoveListener(ClickStartButton);
            Manager.ModelView.SecondsRate.OnTick -= TickWaitRestart;
        }

        // PORTED_RVA: 0x4dd4b68
        public BravoTerminalDialog()
        {
        }
    }
}
