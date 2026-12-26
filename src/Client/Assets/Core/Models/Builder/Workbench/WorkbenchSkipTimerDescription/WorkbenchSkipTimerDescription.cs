// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription.WorkbenchSkipTimerDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription
{
    public class WorkbenchSkipTimerDescription : Description.Description, IWorkbenchSkipTimerDescription, IDescription, IIdentified
    {
        private readonly float _seconds;
        private readonly float _freeSeconds;

        // PORTED_RVA: 0x5ea9780
        // PORTED_RVA: 0x5ea9788
        public string Resource { get; private set; }

        // PORTED_RVA: 0x5ea9790
        public WorkbenchSkipTimerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
            _seconds = descrNode.GetFloat("seconds", 0f);
            _freeSeconds = descrNode.GetFloat("free_seconds", 0f);
        }

        // PORTED_RVA: 0x5ea9894
        public double Generate(double from)
        {
            if (from > _freeSeconds)
            {
                return (int)(from / _seconds);
            }

            return 0.0;
        }
    }
}
