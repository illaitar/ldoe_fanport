// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PlayGuitarLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PlayGuitarLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466c280
        public List<string> SoundList { get; }

        // PORTED_RVA: 0x466c288
        public Dictionary<string, int> SoundDict { get; }

        // PORTED_RVA: 0x466c290
        public string Animation { get; }

        // PORTED_RVA: 0x466c298
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x466c2a0
        public string ToolId { get; }

        // PORTED_RVA: 0x466c2a8
        public float FadeOut { get; }

        // PORTED_RVA: 0x466c2b0
        public float FadeIn { get; }

        // PORTED_RVA: 0x466c2b8
        public float PauseTime { get; }

        // PORTED_RVA: 0x466c2c0
        public PlayGuitarLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> soundDictNode = descrNode.GetNode("sound_list");
            SoundDict = new Dictionary<string, int>();
            foreach (KeyValuePair<string, object> item in soundDictNode)
            {
                SoundDict[item.Key] = Convert.ToInt32(item.Value);
            }
            SoundList = new List<string>(SoundDict.Keys);
            Animation = descrNode.GetString("animation", string.Empty);
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            ToolId = descrNode.GetString("tool_id", string.Empty);
            FadeIn = descrNode.GetFloat("fade_in");
            FadeOut = descrNode.GetFloat("fade_out");
            PauseTime = descrNode.GetFloat("pause_time");
        }
    }
}
