// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StaticTransportIncomingLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class StaticTransportIncomingLocationAction : DelayLocationAction<StaticTransportLocationActionDescription>
    {
        private bool _isSceneLoaded;

        // PORTED_RVA: 0x45b0ad4
        // PORTED_RVA: 0x45b0b70
        public event Action SceneLoaded;

        // PORTED_RVA: 0x45b0c0c
        public StaticTransportIncomingLocationAction(StaticTransportLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b0c84
        protected override void OnInit()
        {
            base.OnInit();
            _character.States.Activate(Description.IncomingState);
            _context.ManagerModelView.ViewContext.GameSceneManager.OnSceneLoaded += OnSceneLoaded;
        }

        // PORTED_RVA: 0x45b0e5c
        protected override void OnStart()
        {
            base.OnStart();
            _character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x45b0eb8
        public override void Update(double deltaTime)
        {
            if (!_isSceneLoaded)
            {
                return;
            }

            base.Update(deltaTime);
        }

        // PORTED_RVA: 0x45b0f28
        private void OnSceneLoaded()
        {
            _isSceneLoaded = true;
            SceneLoaded?.Invoke();
        }

        // PORTED_RVA: 0x45b0f4c
        protected override void Completed()
        {
            base.Completed();
            _character.States.Deactivate(Description.IncomingState);
        }

        // PORTED_RVA: 0x45b1034
        protected override void Disposed()
        {
            base.Disposed();
            _context.ManagerModelView.ViewContext.GameSceneManager.OnSceneLoaded -= OnSceneLoaded;
        }
    }
}
