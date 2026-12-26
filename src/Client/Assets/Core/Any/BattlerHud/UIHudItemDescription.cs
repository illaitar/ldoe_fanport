// PORTED_CLASS: Assets.Core.Any.BattlerHud.UIHudItemDescription
using System;
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;

namespace Assets.Core.Any.BattlerHud
{
    public class UIHudItemDescription : Description
    {
        // PORTED_RVA: 0x53494d8
        public string BoolFlagId { get; }

        // PORTED_RVA: 0x53494e0
        public ValueTuple<float, float> HideSettings { get; }

        // PORTED_RVA: 0x53494e8
        public ValueTuple<float, float> ShowSettings { get; }

        // PORTED_RVA: 0x53492f8
        public UIHudItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BoolFlagId = descrNode.GetString("bool_flag_id", "");

            IDictionary<string, object> hideNode = descrNode.TryGetNode("hide_settings");
            HideSettings = new ValueTuple<float, float>(
                hideNode.GetFloat("delay", 0f),
                hideNode.GetFloat("duration", 0f));

            IDictionary<string, object> showNode = descrNode.TryGetNode("show_settings");
            ShowSettings = new ValueTuple<float, float>(
                showNode.GetFloat("delay", 0f),
                showNode.GetFloat("duration", 0f));
        }
    }
}
