// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcViewMainSettingsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public class PcViewMainSettingsDescription : Description
    {
        public PcViewGraphicsSettingsDescription ViewGraphicsSettingsDescription { get; }
        public PcViewAudioSettingsDescription AudioSettingsDescription { get; }

        // PORTED_RVA: 0x4f02eb8
        public PcViewMainSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ViewGraphicsSettingsDescription = new PcViewGraphicsSettingsDescription("graphics_settings", descrNode.GetNode("graphics_settings"));
            AudioSettingsDescription = new PcViewAudioSettingsDescription("audio_settings", descrNode.GetNode("audio_settings"));
        }
    }
}
