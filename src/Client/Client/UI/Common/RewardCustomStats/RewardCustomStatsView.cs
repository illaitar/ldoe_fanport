using System.Collections.Generic;
using Assets.Core.UI.Common;
using UnityEngine;

namespace Client.UI.Common.RewardCustomStats
{
    public class RewardCustomStatsView : ViewBase
    {
        [field: SerializeField]
        public List<RewardCustomStatView> StatList { get; private set; }

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }
    }
}
