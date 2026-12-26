// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SharePartyTargetTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SharePartyTargetTreeNode : BehaviourTreeNode<SharePartyTargetTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a0478
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            foreach (string party in behaviourOwner.Parties)
            {
                if (_description.Parties.Count > 0 && !_description.Parties.Contains(party))
                {
                    continue;
                }

                foreach (CharacterModel member in location.GetParty(party))
                {
                    if (member != behaviourOwner)
                    {
                        if (behaviourOwner.TargetPlayer)
                        {
                            member.SetPlayerTarget();
                        }
                        else
                        {
                            member.SetTarget(behaviourOwner.TargetIndex);
                        }
                    }
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a0910
        public SharePartyTargetTreeNode()
        {
        }
    }
}
