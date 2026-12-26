// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.BravoTerminalDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Terminal
{
    public class BravoTerminalDialogViewDescription
    {
        // PORTED_RVA: 0x4dd4ba0
        public int MaxActivated { get; }
        // PORTED_RVA: 0x4dd4ba8
        public List<string> TriggerNames { get; }
        // PORTED_RVA: 0x4dd4bb0
        public IRequirement ActiveBunkerRequirement { get; }
        // PORTED_RVA: 0x4dd4bb8
        public string StartBunkerActionId { get; }
        // PORTED_RVA: 0x4dd4bc0
        public string RestartBunkerActionId { get; }
        // PORTED_RVA: 0x4dd4bc8
        public string StartButtonTextTerm { get; }
        // PORTED_RVA: 0x4dd4bd0
        public string RestartButtonTextTerm { get; }
        // PORTED_RVA: 0x4dd4bd8
        public string StartDescriptionTerm { get; }
        // PORTED_RVA: 0x4dd4be0
        public string RestartDescriptionTerm { get; }
        // PORTED_RVA: 0x4dd4be8
        public string WaitRestartDescriptionTerm { get; }
        // PORTED_RVA: 0x4dd4bf0
        public IRequirement RestartRequirement { get; }
        // PORTED_RVA: 0x4dd4bf8
        public IAmount RestartAmount { get; }

        // PORTED_RVA: 0x4dd2a6c
        public BravoTerminalDialogViewDescription(IDictionary<string, object> node)
        {
            TriggerNames = node.GetStringList("triggers");
            MaxActivated = node.GetInt("max_activated");
            ActiveBunkerRequirement = FactoryManager.Factory.Build<IRequirement>(node.GetNode("active_requirement"));
            RestartRequirement = FactoryManager.Factory.Build<IRequirement>(node.GetNode("restart_requirement"));
            RestartAmount = FactoryManager.Factory.Build<IAmount>(node.GetNode("restart_amount"));
            StartBunkerActionId = node.GetString("start_action_id", string.Empty);
            RestartBunkerActionId = node.GetString("restart_action_id", string.Empty);
            StartButtonTextTerm = node.GetString("start_button_text_term", string.Empty);
            RestartButtonTextTerm = node.GetString("restart_button_text_term", string.Empty);
            StartDescriptionTerm = node.GetString("start_description_term", string.Empty);
            RestartDescriptionTerm = node.GetString("restart_description_term", string.Empty);
            WaitRestartDescriptionTerm = node.GetString("wait_restart_description_term", string.Empty);
        }
    }
}
