// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ProcessLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ProcessLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466cb24
        public float BarScale { get; }

        // PORTED_RVA: 0x466cb2c
        public Vector3 BarOffset { get; }

        // PORTED_RVA: 0x466cb38
        public List<string> BarSounds { get; }

        // PORTED_RVA: 0x466cb40
        public string AnimationId { get; }

        // PORTED_RVA: 0x466cb48
        public bool StopActionStance { get; }

        // PORTED_RVA: 0x466cb50
        public string AnimatedToolId { get; }

        // PORTED_RVA: 0x466cb58
        public OffsetDescription ToolOffset { get; }

        // PORTED_RVA: 0x466cb60
        public string ToolWorkSfxOnComplete { get; }

        // PORTED_RVA: 0x466b4e4
        public ProcessLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BarScale = descrNode.GetFloat("bar_scale", 1f);
            BarOffset = descrNode.GetVector3("bar_offset", Vector3.zero);
            BarSounds = descrNode.GetStringList("bar_sounds");
            AnimationId = descrNode.GetString("animation_id", string.Empty);
            StopActionStance = descrNode.GetBool("stop_action_stance", true);
            AnimatedToolId = descrNode.GetString("animated_tool_id", string.Empty);
            if (descrNode.ContainsKey("tool_offset"))
            {
                ToolOffset = new OffsetDescription(descrNode.GetNode("tool_offset"));
            }
            ToolWorkSfxOnComplete = descrNode.GetString("tool_work_sfx_on_complete", string.Empty);
        }
    }
}
