// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PlaySoundTreeNode
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PlaySoundTreeNode : BehaviourTreeNode<PlaySoundTreeNodeDescription>
    {
        private double _startTime;
        private bool _isPlayed;

        // PORTED_RVA: 0x469a7a0
        protected override void OnInit()
        {
            base.OnInit();
            _isPlayed = false;
            _startTime = GameManager.Instance.TsNow.Now + _description.Delay;
        }

        // PORTED_RVA: 0x469a8c0
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (GameManager.Instance.TsNow.Now < _startTime)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (!_isPlayed)
            {
                _isPlayed = true;
                behaviourOwner.CallPlaySound(_description.Sound);
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469a9f0
        public PlaySoundTreeNode()
        {
        }
    }
}
