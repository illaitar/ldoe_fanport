// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Durability.RadiationAmountController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.TsNow;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Durability
{
    public class RadiationAmountController : ControllerBase
    {
        private const float DURATION = 1f;
        public RadiationAmountContainer RadiationAmountContainer;
        private GameManager _manager;
        private CharacterModel _characterModel;
        private IState _radiationState;
        private IState _radiationStain;
        private IResource _antiradModifier;
        private IResource _radiationProtectBonus;
        private Arguments _arguments;
        private double _lastTs;
        private IAmount _amount;
        private int _lastAmount;
        private bool _active;
        private string _measureTranslation;
        private float _timer;
        private bool _needToCheckRadProtect;
        private double _radiationProtectEndTS;
        private ITsNow _tsNow;

        // PORTED_RVA: 0x4ce48c0
        public void Init(GameManager manager)
        {
            _manager = manager;
            _tsNow = _manager.TsNow;
            _characterModel = _manager.Player.Character;
            _radiationState = _characterModel.States["radiation"];
            _radiationStain = _characterModel.States["radiation_stain"];
            _antiradModifier = _characterModel.Stats["antirad_modifier"];
            _radiationProtectBonus = _manager.Player.Get<IResourceCollection>("resources").Get<StaticResource>("radiation_protect_bonus");
            _amount = _manager.Player.References.Amounts["radiation_getting_speed"].Amount;
            _active = RadiationAmountContainer.RootGo.activeInHierarchy;
            UpdateLocalization();
            UpdateRadiationAmount();
            _radiationState.Changed += OnRadiationStateChanged;
            _radiationStain.Changed += OnRadiationStainChanged;
            _antiradModifier.AmountChanged += OnAntiradModifierChanged;
            _radiationProtectBonus.AmountChanged += OnRadiationProtectBonusChanged;
            LocalizationManager.OnLocalizeEvent += OnLocalize;
            _radiationProtectEndTS = _radiationProtectBonus.GetAmount();
            _needToCheckRadProtect = GetNeedToCheckRadProtect();
        }

        // PORTED_RVA: 0x4ce52a4
        private bool GetNeedToCheckRadProtect()
        {
            return _tsNow.Now < _radiationProtectEndTS;
        }

        // PORTED_RVA: 0x4ce5354
        private void Update()
        {
            if (!_needToCheckRadProtect)
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0f)
            {
                return;
            }

            _timer = DURATION;
            _needToCheckRadProtect = GetNeedToCheckRadProtect();
            TryUpdateRadiationAmount();
        }

        // PORTED_RVA: 0x4ce53bc
        private void TryUpdateRadiationAmount()
        {
            if (!_needToCheckRadProtect)
            {
                UpdateRadiationAmount();
            }
        }

        // PORTED_RVA: 0x4ce53cc
        private void OnRadiationStateChanged(IState state)
        {
            UpdateRadiationAmount();
        }

        // PORTED_RVA: 0x4ce53d0
        private void OnRadiationStainChanged(IState state)
        {
            UpdateRadiationAmount();
        }

        // PORTED_RVA: 0x4ce53d4
        private void OnAntiradModifierChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateRadiationAmount();
        }

        // PORTED_RVA: 0x4ce53d8
        private void OnRadiationProtectBonusChanged(IResource resource, double oldvalue, double newvalue)
        {
            _radiationProtectEndTS = newvalue;
            _needToCheckRadProtect = GetNeedToCheckRadProtect();
            UpdateRadiationAmount();
        }

        // PORTED_RVA: 0x4ce51a4
        private void UpdateRadiationAmount()
        {
            int amount = (int)_amount.Generate(_manager.Player);
            SwitchRadiationUi(amount);
            if (_active)
            {
                RecalculateRadiationGettingSpeed(amount);
            }
        }

        // PORTED_RVA: 0x4ce5400
        private void SwitchRadiationUi(int radiationAmount)
        {
            if (CheckSwitchCondition(radiationAmount))
            {
                RadiationAmountContainer.RootGo.SetSafeActive(_active);
            }
        }

        // PORTED_RVA: 0x4ce54f8
        private bool CheckSwitchCondition(int radiationAmount)
        {
            bool prevActive = _active;
            _active = (_radiationState.Activated || _radiationStain.Activated) && radiationAmount > 0;
            return _active != prevActive;
        }

        // PORTED_RVA: 0x4ce5438
        private void RecalculateRadiationGettingSpeed(int amount)
        {
            if (_lastAmount == amount)
            {
                return;
            }

            _lastAmount = amount;
            RadiationAmountContainer.RadiationAmount.SetText("+" + amount.ToString() + " " + _measureTranslation);
        }

        // PORTED_RVA: 0x4ce5104
        private void UpdateLocalization()
        {
            _measureTranslation = LocalizationManager.GetTermTranslation("sync_ui_radiation_in_sec");
        }

        // PORTED_RVA: 0x4ce5640
        private void OnLocalize()
        {
            UpdateLocalization();
            int amount = (int)_amount.Generate(_manager.Player);
            SwitchRadiationUi(amount);
            if (_active)
            {
                _lastAmount = amount;
                RadiationAmountContainer.RadiationAmount.SetText("+" + _lastAmount.ToString() + " " + _measureTranslation);
            }
        }

        // PORTED_RVA: 0x4ce57bc
        public override void Dispose()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
            _radiationState.Changed -= OnRadiationStateChanged;
            _radiationStain.Changed -= OnRadiationStainChanged;
            _antiradModifier.AmountChanged -= OnAntiradModifierChanged;
            _radiationProtectBonus.AmountChanged -= OnRadiationProtectBonusChanged;
        }

        // PORTED_RVA: 0x4ce5b1c
        public RadiationAmountController()
        {
            _timer = DURATION;
        }
    }
}
