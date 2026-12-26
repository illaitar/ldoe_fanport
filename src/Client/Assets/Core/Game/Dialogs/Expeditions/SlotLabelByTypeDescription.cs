// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.SlotLabelByTypeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using Models.Model.Battler.Transport.BattlerTransportSlot;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class SlotLabelByTypeDescription : Description
    {
        public BattlerTransportSlotType Type { get; }
        public string Label { get; }

        // PORTED_RVA: 0x519944c
        public SlotLabelByTypeDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Enum.TryParse(descrNode.GetString("type", ""), out BattlerTransportSlotType type);
            Type = type;
            Label = descrNode.GetString("label", "");
        }
    }
}
