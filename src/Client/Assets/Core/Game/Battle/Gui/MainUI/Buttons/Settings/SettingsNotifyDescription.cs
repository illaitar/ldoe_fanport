// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings.SettingsNotifyDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings
{
    public class SettingsNotifyDescription : Description
    {
        public IAmount ColorOfNotify;
        public ILabel SpriteOfNotifyId;
        public IRequirement NeedShowLoginNotify;

        // PORTED_RVA: 0x4d14468
        public SettingsNotifyDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ColorOfNotify = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue<object>("color_of_notify") });
            SpriteOfNotifyId = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("sprite_of_notify_id") });
            NeedShowLoginNotify = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("need_show_login_notify"));
        }
    }
}
