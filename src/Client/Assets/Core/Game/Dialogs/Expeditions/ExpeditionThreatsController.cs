// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionThreatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public sealed class ExpeditionThreatsController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Dialogs.Expeditions.Expedition _currentExpedition;
        private readonly global::Assets.Core.Game.Dialogs.Expeditions.MercenariesPanelContainer _container;
        // PORTED_RVA: 0x518c550
        public ExpeditionThreatsController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Expeditions.MercenariesPanelContainer container, global::Assets.Core.Game.Dialogs.Expeditions.Expedition currentExpedition)
        {
            _container = container;
            _manager = manager;
            _currentExpedition = currentExpedition;
        }

        // PORTED_RVA: 0x518c5b0
        protected override void OnActivate()
        {
            global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription missionDesc =
                _manager.References.BattlerMissions[_currentExpedition.CurrentMission.Description.Id];
            _container.SetThreatPanelActive(missionDesc.Threats.Count > 0);
            int i = 0;
            while (i < _container.ThreatItems.Count && i < missionDesc.Threats.Count)
            {
                global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.IItemTooltipDescription threatDesc =
                    _manager.References.NewMercenariesDescription.ThreatDescriptions[missionDesc.Threats[i]];
                _container.ThreatItems[i].Init(_manager, threatDesc);
                i += 2;
            }

            while (i < _container.ThreatItems.Count)
            {
                _container.ThreatItems[i].Dispose();
                i++;
            }
        }

        // PORTED_RVA: 0x518c9e8
        protected override void OnDeactivate()
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ItemTooltipDrawer item in _container.ThreatItems)
            {
                item.Dispose();
            }
        }
    }
}
