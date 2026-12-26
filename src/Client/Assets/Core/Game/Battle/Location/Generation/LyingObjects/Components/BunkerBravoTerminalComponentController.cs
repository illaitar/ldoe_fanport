// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.BunkerBravoTerminalComponentController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class BunkerBravoTerminalComponentController : LocationObjectModelComponentController<BunkerBravoTerminalComponentDescription>
    {
        private readonly BunkerBravoTerminalContainer _container;
        private List<IResource> _bulbResources;

        // PORTED_RVA: 0x4b06bf4
        public BunkerBravoTerminalComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, BunkerBravoTerminalComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (BunkerBravoTerminalContainer)container;
        }

        // PORTED_RVA: 0x4b06cf0
        protected override void OnInit()
        {
            _context.LocationModel.TriggerChanged += TriggerChanged;
            _bulbResources = new List<IResource>();
            for (int i = 0; i < ComponentDescription.LightBulbs.Count; i++)
            {
                IResource resource = _context.Player.Resources[ComponentDescription.LightBulbs[i].Resource];
                _bulbResources.Add(resource);
                resource.AmountChanged += ResourceChanged;
            }

            UpdateBulbs();
        }

        // PORTED_RVA: 0x4b07060
        private void ResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            for (int i = 0; i < _bulbResources.Count; i++)
            {
                if (_bulbResources[i] == resource)
                {
                    UpdateBulb(i);
                }
            }
        }

        // PORTED_RVA: 0x4b07270
        private void TriggerChanged(string triggerid, bool value)
        {
            for (int i = 0; i < ComponentDescription.LightBulbs.Count; i++)
            {
                if (ComponentDescription.LightBulbs[i].Trigger == triggerid)
                {
                    _container.SetState(i, value ? 1 : 2);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x4b07014
        private void UpdateBulbs()
        {
            for (int i = 0; i < ComponentDescription.BulbCount; i++)
            {
                UpdateBulb(i);
            }
        }

        // PORTED_RVA: 0x4b0710c
        private void UpdateBulb(int index)
        {
            if (_bulbResources[index].GetAmount() <= 0.0)
            {
                _container.SetState(index, 0);
                return;
            }

            bool triggerActive = _context.LocationModel.CheckTrigger(ComponentDescription.LightBulbs[index].Trigger);
            _container.SetState(index, triggerActive ? 1 : 2);
        }

        // PORTED_RVA: 0x4b0734c
        protected override void OnDispose()
        {
            _context.LocationModel.TriggerChanged -= TriggerChanged;
            for (int i = 0; i < _bulbResources.Count; i++)
            {
                _bulbResources[i].AmountChanged -= ResourceChanged;
            }

            _bulbResources = null;
        }
    }
}
