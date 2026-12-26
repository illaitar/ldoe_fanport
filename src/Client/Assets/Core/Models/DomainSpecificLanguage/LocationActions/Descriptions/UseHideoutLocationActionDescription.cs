// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.UseHideoutLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class UseHideoutLocationActionDescription : LocationActionDescriptionBase
    {
        public bool AutoExit
        {
            // PORTED_RVA: 0x45e6e90
            get;
        }

        public string UseAction
        {
            // PORTED_RVA: 0x45e6e98
            get;
        }

        public double EnterTime
        {
            // PORTED_RVA: 0x45e6ea0
            get;
        }

        public double WaitTime
        {
            // PORTED_RVA: 0x45e6ea8
            get;
        }

        public double ExitTime
        {
            // PORTED_RVA: 0x45e6eb0
            get;
        }

        public double EndTime
        {
            // PORTED_RVA: 0x45e6eb8
            get;
        }

        // PORTED_RVA: 0x45e6ec0
        public UseHideoutLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AutoExit = descrNode.GetBool("auto_exit", true);
            UseAction = descrNode.GetString("use_action");
            EnterTime = descrNode.GetDouble("enter_time");
            WaitTime = descrNode.GetDouble("wait_time");
            ExitTime = descrNode.GetDouble("exit_time");
            EndTime = descrNode.GetDouble("end_time");
        }
    }
}
