// PORTED_CLASS: Assets.Core.Game.Dialogs.SettingsDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SettingsDialogDescription : Description
    {
        public string DiscordURL { get; }
        public string VkontakteURL { get; }
        public string FacebookURL { get; }
        public IRequirement ShowVkontakteButton { get; }
        public string DevBlogURL { get; }
        public bool KefirButtonHidden { get; }
        public IRequirement ShowKefirSocialButton { get; }

        // PORTED_RVA: 0x4d31950
        public SettingsDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DiscordURL = descrNode.GetString("discord_url", "");
            VkontakteURL = descrNode.GetString("vkontakte_url", "");
            FacebookURL = descrNode.GetString("facebook_url", "");
            ShowVkontakteButton = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_vkontakte_button", Consts.EmptyNode));
            DevBlogURL = descrNode.GetString("dev_blog_url", "");
            KefirButtonHidden = descrNode.GetBool("kefir_button_hidden");
            ShowKefirSocialButton = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_kefir_social_button"));
        }
    }
}
