// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ToiletUseLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ToiletUseLocationActionDescription : LocationActionDescriptionBase
    {
        public string UseAction
        {
            // PORTED_RVA: 0x45e66ac
            get;
        }

        public double EnterTime
        {
            // PORTED_RVA: 0x45e66b4
            get;
        }

        public double WaitTime
        {
            // PORTED_RVA: 0x45e66bc
            get;
        }

        public double ExitTime
        {
            // PORTED_RVA: 0x45e66c4
            get;
        }

        public double EndTime
        {
            // PORTED_RVA: 0x45e66cc
            get;
        }

        // PORTED_RVA: 0x45e66d4
        public ToiletUseLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseAction = descrNode.GetString("use_action");
            EnterTime = descrNode.GetDouble("enter_time");
            WaitTime = descrNode.GetDouble("wait_time");
            ExitTime = descrNode.GetDouble("exit_time");
            EndTime = descrNode.GetDouble("end_time");
        }
    }
}
