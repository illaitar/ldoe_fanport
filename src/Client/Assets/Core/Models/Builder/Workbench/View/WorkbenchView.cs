// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.View.WorkbenchView
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench.View
{
    public class WorkbenchView : Description.Description, IWorkbenchView, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5ea9c68
        public bool IsSimple { get; }

        // PORTED_RVA: 0x5ea9c70
        public string FurnitureId { get; }

        // PORTED_RVA: 0x5ea9c78
        public string FailNotificationTerm { get; }

        // PORTED_RVA: 0x5ea9c80
        public string IconDefaultSprite { get; }

        // PORTED_RVA: 0x5ea9a60
        public WorkbenchView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsSimple = descrNode.GetBool("is_simple", true);
            FurnitureId = descrNode.GetString("furniture_id", id);
            IconDefaultSprite = descrNode.GetString("icon_default_sprite", string.Empty);
            FailNotificationTerm = descrNode.GetString("fail_notification_term", "sync_error_reload_description");
        }
    }
}
