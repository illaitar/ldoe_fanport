// PORTED_CLASS: Assets.Core.Models.Video.VideoViewDescription
using System.Collections.Generic;
using Extensions;
using Framework.Legacy.Core.Identified;

namespace Assets.Core.Models.Video
{
    public class VideoViewDescription : IIdentified
    {
        // PORTED_RVA: 0x5b7bb98
        public string Id { get; }

        // PORTED_RVA: 0x5b7bba0
        public string AddressableClipName { get; }

        // PORTED_RVA: 0x5b7bba8
        public string RemoteUrl { get; }

        // PORTED_RVA: 0x5b7bbb0
        public bool Loop { get; }

        // PORTED_RVA: 0x5b7bbb8
        public bool IsRemote { get; }

        // PORTED_RVA: 0x5b7bbc0
        public bool PlayOnLoad { get; }

        // PORTED_RVA: 0x5b7bbc8
        public bool EnablePlaybackControls { get; }

        // PORTED_RVA: 0x5b7bbd0
        public string Icon { get; }

        // PORTED_RVA: 0x5b7bbd8
        public VideoViewDescription(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            IsRemote = descrNode.GetBool("remote", false);
            Loop = descrNode.GetBool("loop", false);
            AddressableClipName = descrNode.GetString("addressable_clip_name", string.Empty);
            RemoteUrl = descrNode.GetString("remote_url", string.Empty);
            PlayOnLoad = descrNode.GetBool("play_on_load", false);
            EnablePlaybackControls = descrNode.GetBool("enable_playback_controls", true);
            Icon = descrNode.GetString("icon", string.Empty);
        }
    }
}
