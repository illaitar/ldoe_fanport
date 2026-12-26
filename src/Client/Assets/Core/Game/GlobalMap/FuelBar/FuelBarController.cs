// PORTED_CLASS: Assets.Core.Game.GlobalMap.FuelBar.FuelBarController
using Extensions;

namespace Assets.Core.Game.GlobalMap.FuelBar
{
    public class FuelBarController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.GlobalMap.FuelBar.FuelBarContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Transport.TransportModel _transport;
        private float _maxFuel;
        private float _fuelAmount;
        private float _currentAmount;
        private float _secondsPerFuel;
        private string _maxFuelStr;
        private double _lastFrameTS;

        // PORTED_RVA: 0x48596e8
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            SetupModel();
        }

        // PORTED_RVA: 0x4859704
        public void SetupModel()
        {
            DetachFuelChange();
            _transport = _manager.Player.Transport.GetGlobalMapTransport();
            Container.Root.SetSafeActive(_transport != null);
            if (_transport == null)
            {
                return;
            }
            _secondsPerFuel = (float)_transport.TransportDescription.SecondsPerFuel.Generate(_manager.Player, null);
            _maxFuel = _transport.Fuel.Maximum;
            _maxFuelStr = "/" + ((int)_maxFuel).ToString();
            AttachFuelChange();
            _fuelAmount = (float)_transport.Fuel.GetAmount();
            _currentAmount = _fuelAmount;
            SetupBar(_currentAmount);
            _lastFrameTS = _manager.TsNow.Now;
        }

        // PORTED_RVA: 0x4859b8c
        private void OnEnergyChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            _fuelAmount = (float)newvalue;
            _lastFrameTS = _manager.TsNow.Now;
        }

        // PORTED_RVA: 0x4859ae4
        private void SetupBar(float currentFuel)
        {
            Container.Bar.fillAmount = currentFuel / _maxFuel;
            Container.Text.text = ((int)currentFuel).ToString() + _maxFuelStr;
        }

        // PORTED_RVA: 0x4859c58
        private void Update()
        {
            if (global::UnityEngine.Mathf.Approximately(_currentAmount, _fuelAmount))
            {
                return;
            }
            float delta = (float)(_manager.TsNow.Now - _lastFrameTS) / _secondsPerFuel;
            _currentAmount = global::UnityEngine.Mathf.MoveTowards(_currentAmount, _fuelAmount, delta);
            SetupBar(_currentAmount);
            _lastFrameTS = _manager.TsNow.Now;
        }

        // PORTED_RVA: 0x4859984
        private void DetachFuelChange()
        {
            if (_transport != null)
            {
                _transport.Fuel.AmountChanged -= OnEnergyChanged;
            }
        }

        // PORTED_RVA: 0x4859a34
        private void AttachFuelChange()
        {
            if (_transport != null)
            {
                _transport.Fuel.AmountChanged += OnEnergyChanged;
            }
        }

        // PORTED_RVA: 0x4859e3c
        public override void Dispose()
        {
            DetachFuelChange();
        }

        // PORTED_RVA: 0x4859e40
        public FuelBarController()
        {
        }
    }
}
