// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioStateMessageViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class RadioStateMessageViewDescription
    {
        // PORTED_RVA: 0x4ed54b8
        public RadioStateMessageType Type { get; }

        // PORTED_RVA: 0x4ed54c0
        // PORTED_RVA: 0x4ed54c8
        public string Caption { get; private set; }

        // PORTED_RVA: 0x4ed54d0
        // PORTED_RVA: 0x4ed54d8
        public ILabel Description { get; private set; }

        // PORTED_RVA: 0x4ed54e0
        public RadioStateMessageViewDescription(IDictionary<string, object> descrNode)
        {
            Caption = descrNode.GetString("caption", string.Empty);
            Description = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("description"));
            Type = descrNode.GetString("type", string.Empty) == "player_response"
                ? RadioStateMessageType.PlayerResponse
                : RadioStateMessageType.Simple;
        }
    }
}
