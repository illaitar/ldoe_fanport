// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.StatsPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class StatsPanelController : ControllerBase
    {
        public StatsPanelContainer Container;
        private TransportStatsViewDescription _transportStatsViewDescription;
        private TransportModel _transportModel;
        private Player _player;

        // PORTED_RVA: 0x52713ec
        public void Init(TransportStatsViewDescription viewDescription, Player player, TransportModel model)
        {
            _player = player;
            _transportModel = model;
            _transportStatsViewDescription = viewDescription;
            IExperienceResource experience = _transportModel.Resources.Get<IExperienceResource>("experience");
            Container.LevelNumberLabel.text = (experience.CurrentLevelIndex + 1).ToString();
            Container.Caption.Term = _transportStatsViewDescription.CaptionTerm;
            int index = 0;
            foreach (TransportStatViewDescription statViewDescription in _transportStatsViewDescription.TransportStatViewDescriptions.Values)
            {
                Container.StatPanelControllers[index].Init(statViewDescription, _transportModel);
                index++;
            }
        }

        // PORTED_RVA: 0x527524c
        public override void Dispose()
        {
            foreach (StatPanelController statPanelController in Container.StatPanelControllers)
            {
                if (statPanelController.TransportModel != null)
                {
                    statPanelController.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x5275390
        public StatsPanelController()
        {
        }
    }
}
