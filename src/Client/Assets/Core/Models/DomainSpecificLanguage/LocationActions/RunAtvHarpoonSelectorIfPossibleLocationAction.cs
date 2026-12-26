// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RunAtvHarpoonSelectorIfPossibleLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle.Location;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    internal class RunAtvHarpoonSelectorIfPossibleLocationAction : LocationActionBase<SimpleLocationActionDescription>, ITransportLocationAction, ILocationAction, global::Assets.Core.Models.SerializableModels.ISerializableObject
    {
        private readonly AtvDynamicParameters _dynamicParameters;

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x4599238
            get;
        }

        public HarpoonTargetSelector Selector
        {
            // PORTED_RVA: 0x4599240
            get;
            // PORTED_RVA: 0x4599248
            internal set;
        }

        // PORTED_RVA: 0x4599250
        public RunAtvHarpoonSelectorIfPossibleLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            TransportModel = GetTransport(target);
            _dynamicParameters = TransportModel.DynamicParameters as AtvDynamicParameters;
        }

        // PORTED_RVA: 0x45993f8
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45993fc
        protected override void OnStart()
        {
            if (Selector == null)
            {
                Complete();
                return;
            }

            Selector.TargetChanged += OnTargetChanged;
            Selector.Disabled += OnSelectorDisabled;
            TransportModel.Health.AmountChanged += OnHealthChanged;
            if (_dynamicParameters.HarpoonCurrentTarget != Selector.Target)
            {
                OnTargetChanged();
            }
        }

        // PORTED_RVA: 0x45996c0
        private void OnSelectorDisabled()
        {
            DisposeSelector();
            Complete();
        }

        // PORTED_RVA: 0x4599910
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4599638
        private void OnTargetChanged()
        {
            _dynamicParameters.HarpoonCurrentTarget = Selector.Target;
            TransportModel.Context.ModelView.GameEventsManager.TriggerEvent("harpoon_target_changed");
        }

        // PORTED_RVA: 0x4599914
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            if (TransportModel.IsBroken())
            {
                Selector.Suspend();
            }
            else
            {
                Selector.Resume();
            }
        }

        // PORTED_RVA: 0x4599340
        private TransportModel GetTransport(ILocationObject target)
        {
            if (target is TransportModel transportModel)
            {
                return transportModel;
            }

            if (target is TransportUsePointModel usePointModel)
            {
                return usePointModel.TransportModel;
            }

            return null;
        }

        // PORTED_RVA: 0x4599710
        private void DisposeSelector()
        {
            if (Selector == null)
            {
                return;
            }

            Selector.TargetChanged -= OnTargetChanged;
            Selector.Disabled -= OnSelectorDisabled;
            TransportModel.Health.AmountChanged -= OnHealthChanged;
            Selector = null;
        }

        // PORTED_RVA: 0x459995c
        protected override void Disposed()
        {
            DisposeSelector();
            _dynamicParameters.HarpoonCurrentTarget = null;
        }
    }
}
