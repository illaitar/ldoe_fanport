// PORTED_CLASS: Assets.Core.Game.Battle.Transport.BikeSetupDebuggerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public class BikeSetupDebuggerController
    {
        private readonly global::Assets.Core.Models.Transport.TransportModel _model;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.BikeSetup> _rideSettings;

        // PORTED_RVA: 0x4a4f700
        public BikeSetupDebuggerController(global::Assets.Core.Models.Transport.TransportModel model, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.BikeSetup> rideSettings)
        {
            _model = model;
            _rideSettings = rideSettings;
        }

        // PORTED_RVA: 0x4a4f744
        public void Init()
        {
            DebugAttach();
        }

        // PORTED_RVA: 0x4a4fbe4
        public void Update()
        {
            UpdateDebugRideSettings();
        }

        // PORTED_RVA: 0x4a4ff38
        public void Dispose()
        {
            DebugDetach();
        }

        // PORTED_RVA: 0x4a4ff3c
        private void DebugDetach()
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.Resources.IResource> kvp in _model.Resources)
            {
                kvp.Value.AmountChanged -= OnRideSetupChanged;
            }
        }

        // PORTED_RVA: 0x4a4f748
        private void DebugAttach()
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.Resources.IResource> kvp in _model.Resources)
            {
                _rideSettings.Add(new global::Assets.Core.Game.Battle.Transport.BikeSetup
                {
                    Name = kvp.Key,
                    Parameter = kvp.Value.GetAmount(),
                });
                kvp.Value.AmountChanged += OnRideSetupChanged;
            }
        }

        // PORTED_RVA: 0x4a4fbe8
        private void UpdateDebugRideSettings()
        {
            foreach (global::Assets.Core.Game.Battle.Transport.BikeSetup setup in _rideSettings)
            {
                global::Assets.Core.Models.Resources.IResource resource = _model.Resources[setup.Name];
                if (resource.GetAmount() != setup.Parameter)
                {
                    resource.SetAmount(setup.Parameter);
                }
            }
        }

        // PORTED_RVA: 0x4a502bc
        private void OnRideSetupChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            for (int i = 0; i < _rideSettings.Count; i++)
            {
                global::Assets.Core.Game.Battle.Transport.BikeSetup setup = _rideSettings[i];
                setup.Parameter = _model.Resources[setup.Name].GetAmount();
                _rideSettings[i] = setup;
            }
        }
    }
}
