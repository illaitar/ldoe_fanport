// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog.ProcessingPanelModelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog
{
    internal sealed class ProcessingPanelModelController
    {
        private const string CurrentThreats = "current_threats";
        private const string CurrentThreatsCombinationId = "current_threats_combinatoin_id";
        private const string CurrentSelectedThreatId = "current_selected_threat";
        private readonly ProcessingPanelDescription _viewDescription;
        private readonly PlayerStorageModel _storageModel;
        private string _currentSelectedReward;
        private readonly GameManager _manager;
        private readonly ProcessingPanelContainer _container;

        // PORTED_RVA: 0x4f7c000
        public ProcessingPanelModelController(
            GameManager manager,
            PlayerStorageModel storageModel,
            ProcessingPanelDescription viewDescription,
            ProcessingPanelContainer container)
        {
            _storageModel = storageModel;
            _viewDescription = viewDescription;
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x4f7cb98
        public void SetupDialog()
        {
            List<string> threats = _storageModel.PropertiesNode.GetStringList(CurrentThreats);
            if (threats.Count == 0)
            {
                ResetModel();
            }

            threats = _storageModel.PropertiesNode.GetStringList(CurrentThreats);
            for (int i = 0; i < _container.ItemThreats.Count && i < threats.Count; i++)
            {
                _container.ItemThreats[i].Dispose();
                _container.ItemThreats[i].Init(_manager, threats[i], _viewDescription.Threats[threats[i]], i);
            }
        }

        // PORTED_RVA: 0x4f7d11c
        public (string, int) GetCurrentSelectedThreat()
        {
            string threatId = _storageModel.PropertiesNode.GetString(CurrentSelectedThreatId, string.Empty);
            List<string> threats = _storageModel.PropertiesNode.GetStringList(CurrentThreats);
            if (string.IsNullOrEmpty(threatId))
            {
                threatId = threats[0];
            }

            if (!_viewDescription.Threats[threatId].Requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                threatId = threats[0];
            }

            return (threatId, threats.IndexOf(threatId));
        }

        // PORTED_RVA: 0x4f7e134
        public void ProceedStart()
        {
            List<string> threats = _storageModel.PropertiesNode.GetStringList(CurrentThreats);
            (_, int index) = GetCurrentSelectedThreat();
            for (int i = 0; i <= index; i++)
            {
                _viewDescription.Threats[threats[i]].Reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }
        }

        // PORTED_RVA: 0x4f7e50c
        public void ResetModel()
        {
            string prevCombinationId = _storageModel.PropertiesNode.GetString(CurrentThreatsCombinationId, string.Empty);
            (_, IList<string> threats) = _viewDescription.GetRandomThreatCombination(_manager.Player, prevCombinationId);
            _storageModel.PropertiesNode[CurrentThreats] = threats;
        }

        // PORTED_RVA: 0x4f7e8ac
        public void SelectThreat(string threatId)
        {
            _storageModel.PropertiesNode[CurrentSelectedThreatId] = threatId;
            List<string> threats = _storageModel.PropertiesNode.GetStringList(CurrentThreats);
            int index = threats.IndexOf(threatId);
            _viewDescription.SiegeDifficultiesRewards[index].Award(_manager.Player, _manager.EntityContext.Arguments);
        }
    }
}
