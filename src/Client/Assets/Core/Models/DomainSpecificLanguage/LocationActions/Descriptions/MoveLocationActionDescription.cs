// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.MoveLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class MoveLocationActionDescription : ContinuousLocationActionDescription
    {
        private readonly int _startMoveFrames;
        private readonly int _stopMoveFrames;
        public int StartMoveFrames
        {
            // PORTED_RVA: 0x45de968
            get
            {
                return _startMoveFrames;
            }
        }

        public int StopMoveFrames
        {
            // PORTED_RVA: 0x45de970
            get
            {
                return _stopMoveFrames;
            }
        }

        public override float Duration
        {
            // PORTED_RVA: 0x45de978
            get
            {
                return float.MaxValue;
            }
        }

        // PORTED_RVA: 0x45de8bc
        public MoveLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _startMoveFrames = descrNode.GetInt("start_move_frames", 2);
            _stopMoveFrames = descrNode.GetInt("stop_move_frames", 5);
        }
    }
}
