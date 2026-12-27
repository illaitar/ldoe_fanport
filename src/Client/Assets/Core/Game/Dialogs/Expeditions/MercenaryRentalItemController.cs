// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using I2.Loc;
using Models.Model.Battler.Transport.BattlerTransportSlot;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenaryRentalItemController : ControllerBase
    {
        [SerializeField]
        private MercenaryRentalItemContainer _container;
        private GameManager _manager;
        private NewMercenaryDescription _currentNewMercenaryDescription;
        private Action<NewMercenaryDescription> _actionSetNewMercenaryDescription;
        private Expedition _currentExpedition;
        private BattlerTransportSlotType _battlerTransportSlotType;

        // PORTED_RVA: 0x5193790
        public void Init(GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _container.FractionController.Init(_manager);
            _container.RoleController.Init(_manager);
            _container.DeleteButton.onClick.AddListener(OnDeleteButtonClick);
            _container.RentalButton.onClick.AddListener(OnHireButtonClick);
            _container.InfoButton.onClick.AddListener(OnInfoButtonClick);
        }

        // PORTED_RVA: 0x5193cd4
        public void Show(
            NewMercenaryDescription mercenaryDescription,
            Expedition currentExpedition,
            BattlerTransportSlotType battlerTransportSlotType,
            Action<NewMercenaryDescription> actionSetNewMercenaryDescription)
        {
            _battlerTransportSlotType = battlerTransportSlotType;
            _currentExpedition = currentExpedition;
            _currentNewMercenaryDescription = mercenaryDescription;
            _actionSetNewMercenaryDescription = actionSetNewMercenaryDescription;
            _container.SetActive(true);
            _container.SetIcon(_manager.LoadManager.GetSprite(_currentNewMercenaryDescription.Icon));
            _container.SetLabel(LocalizationManager.GetTermTranslation(_currentNewMercenaryDescription.Name, true));
            _container.SetRarityState(_currentNewMercenaryDescription.Rarity);
            UpdateState();
            UpdateGsValue(_currentNewMercenaryDescription.Id);
            SetFractionsView(_currentNewMercenaryDescription);
            SetRoleView(_currentNewMercenaryDescription);
            _currentExpedition.MercenaryInSlotChanged += OnSlotChanged;
        }

        // PORTED_RVA: 0x51954fc
        private void OnSlotChanged()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x5194d34
        private void UpdateState()
        {
            int state = _currentExpedition.GetCurrentMercenariesIdList().Contains(_currentNewMercenaryDescription.Id) ? 1 : 0;
            if (_battlerTransportSlotType == BattlerTransportSlotType.Loader)
            {
                HashSet<Fraction> fractions = new HashSet<Fraction>();
                IEither<IValue, IMercenary> mercenaryEither = _manager.Player.NewMercenaries.GetMercenary(_currentNewMercenaryDescription.Id);
                if (mercenaryEither.IsRight)
                {
                    fractions.UnionWith(mercenaryEither.AsRight.Description.Fractions);
                }

                if (!fractions.Contains(_currentExpedition.CurrentMission.Description.LoaderSlotFaction))
                {
                    state = 2;
                }
            }

            _container.SetState(state);
        }

        // PORTED_RVA: 0x51950e4
        private void UpdateGsValue(string mercenaryId)
        {
            float gs = 0f;
            string text = string.Empty;
            IEither<IValue, IMercenary> mercenaryEither = _manager.Player.NewMercenaries.GetMercenary(mercenaryId);
            if (mercenaryEither.IsRight)
            {
                IMercenary mercenary = mercenaryEither.AsRight;
                gs = mercenary.Description.Gs.GetGearScore(mercenary.ExperienceResource.CurrentLevel);
                text = gs.ToString();
            }

            _container.SetGs(text);
        }

        // PORTED_RVA: 0x5195360
        private void SetFractionsView(NewMercenaryDescription mercenaryDescription)
        {
            _container.FractionController.Clear();
            if (mercenaryDescription.Fractions.Length == 0)
            {
                return;
            }

            NewMercenaryFractionDescription fractionDesc = _manager.References.NewMercenariesDescription.Fractions.Get<NewMercenaryFractionDescription>(mercenaryDescription.Fractions.First());
            _container.FractionController.SetFaction(fractionDesc);
        }

        // PORTED_RVA: 0x519544c
        private void SetRoleView(NewMercenaryDescription mercenaryDescription)
        {
            _container.RoleController.Clear();
            NewMercenaryRoleDescription roleDesc = _manager.References.NewMercenariesDescription.Roles.Get<NewMercenaryRoleDescription>(mercenaryDescription.Role);
            _container.RoleController.SetRole(roleDesc);
        }

        // PORTED_RVA: 0x5195574
        private void OnDeleteButtonClick()
        {
            if (_currentNewMercenaryDescription == null || _currentExpedition == null)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _currentExpedition.UnsetSetMercenaryInSlot(_currentNewMercenaryDescription.Id);
        }

        // PORTED_RVA: 0x5195608
        private void OnHireButtonClick()
        {
            if (_currentNewMercenaryDescription == null || _actionSetNewMercenaryDescription == null)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _actionSetNewMercenaryDescription(_currentNewMercenaryDescription);
        }

        // PORTED_RVA: 0x519569c
        private void OnInfoButtonClick()
        {
            _manager.ModelView.TooltipModelView.ShowMercenaryPreview(_currentNewMercenaryDescription.Id);
        }

        // PORTED_RVA: 0x5193ee8
        public void Hide()
        {
            if (_currentExpedition != null)
            {
                _currentExpedition.MercenaryInSlotChanged -= OnSlotChanged;
            }

            _currentExpedition = null;
            _container.SetActive(false);
        }

        // PORTED_RVA: 0x51956d4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            if (_currentExpedition != null)
            {
                _currentExpedition.MercenaryInSlotChanged -= OnSlotChanged;
            }

            _container.DeleteButton.onClick.RemoveListener(OnDeleteButtonClick);
            _container.RentalButton.onClick.RemoveListener(OnHireButtonClick);
            _container.InfoButton.onClick.RemoveListener(OnInfoButtonClick);
            _container.FractionController.Dispose();
            _container.RoleController.Dispose();
        }

        // PORTED_RVA: 0x519591c
        public MercenaryRentalItemController()
        {
        }
    }
}
