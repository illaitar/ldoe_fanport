// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.RaidersShareViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Raids
{
    public class RaidersShareViewDescription
    {
        // PORTED_RVA: 0x4ec8fe8
        // PORTED_RVA: 0x4ec8ff0
        public string RaiderDefaultMessage { get; private set; }
        // PORTED_RVA: 0x4ec8ff8
        // PORTED_RVA: 0x4ec9000
        public string RaiderMessage0 { get; private set; }
        // PORTED_RVA: 0x4ec9008
        // PORTED_RVA: 0x4ec9010
        public string RaiderMessage1 { get; private set; }
        // PORTED_RVA: 0x4ec9018
        // PORTED_RVA: 0x4ec9020
        public string RaiderMessage2 { get; private set; }
        // PORTED_RVA: 0x4ec9028
        // PORTED_RVA: 0x4ec9030
        public string RaiderMessage3 { get; private set; }
        // PORTED_RVA: 0x4ec9038
        // PORTED_RVA: 0x4ec9040
        public string RaiderMessage4 { get; private set; }
        // PORTED_RVA: 0x4ec9048
        // PORTED_RVA: 0x4ec9050
        public string ShareButtonNothingText { get; private set; }
        // PORTED_RVA: 0x4ec9058
        // PORTED_RVA: 0x4ec9060
        public string ShareButtonTest { get; private set; }
        // PORTED_RVA: 0x4ec9068
        // PORTED_RVA: 0x4ec9070
        public string Requirement0 { get; private set; }
        // PORTED_RVA: 0x4ec9078
        // PORTED_RVA: 0x4ec9080
        public string Requirement1 { get; private set; }
        // PORTED_RVA: 0x4ec9088
        // PORTED_RVA: 0x4ec9090
        public string Requirement2 { get; private set; }
        // PORTED_RVA: 0x4ec9098
        // PORTED_RVA: 0x4ec90a0
        public string Requirement3 { get; private set; }
        // PORTED_RVA: 0x4ec90a8
        // PORTED_RVA: 0x4ec90b0
        public string Requirement4 { get; private set; }
        // PORTED_RVA: 0x4ec90b8
        // PORTED_RVA: 0x4ec90c0
        public string ResourceId { get; private set; }
        // PORTED_RVA: 0x4ec90c8
        // PORTED_RVA: 0x4ec90d0
        public string ActionId { get; private set; }
        // PORTED_RVA: 0x4ec90d8
        // PORTED_RVA: 0x4ec90e0
        public string RaiderMessage5 { get; private set; }

        // PORTED_RVA: 0x4ec90e8
        public RaidersShareViewDescription(IDictionary<string, object> descrNode)
        {
            RaiderDefaultMessage = descrNode.GetString("raider_default_message", string.Empty);
            RaiderMessage0 = descrNode.GetString("raider_message_0", string.Empty);
            RaiderMessage1 = descrNode.GetString("raider_message_1", string.Empty);
            RaiderMessage2 = descrNode.GetString("raider_message_2", string.Empty);
            RaiderMessage3 = descrNode.GetString("raider_message_3", string.Empty);
            RaiderMessage4 = descrNode.GetString("raider_message_4", string.Empty);
            RaiderMessage5 = descrNode.GetString("raider_message_5", string.Empty);
            ShareButtonNothingText = descrNode.GetString("share_button_nothing_text", string.Empty);
            ShareButtonTest = descrNode.GetString("share_button_test", string.Empty);
            Requirement0 = descrNode.GetString("requirement_0", string.Empty);
            Requirement1 = descrNode.GetString("requirement_1", string.Empty);
            Requirement2 = descrNode.GetString("requirement_2", string.Empty);
            Requirement3 = descrNode.GetString("requirement_3", string.Empty);
            Requirement4 = descrNode.GetString("requirement_4", string.Empty);
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            ActionId = descrNode.GetString("action_id", string.Empty);
        }
    }
}
