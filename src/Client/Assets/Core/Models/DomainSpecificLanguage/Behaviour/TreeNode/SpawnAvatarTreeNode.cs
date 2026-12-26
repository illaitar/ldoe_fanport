// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SpawnAvatarTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SpawnAvatarTreeNode : BehaviourTreeNode<SpawnAvatarTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a292c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            for (int i = 0; i < _description.Amount; i++)
            {
                global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
                Vector3 position = _description.Point.Generate(player, location, behaviourOwner);
                CharacterModel spawned = characters.AddAvatar(_description.Avatar, position, location, player, _description.Rotation, string.Empty);

                foreach (string party in _description.Parties)
                {
                    location.AddToParty(party, spawned);
                }

                if (_description.Reward != null)
                {
                    _description.Reward.Award(spawned);
                }

                if (!string.IsNullOrEmpty(_description.Behaviour))
                {
                    spawned.SetBehaviour(_description.Behaviour);
                }

                spawned.InitPosition();
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a2ca8
        public SpawnAvatarTreeNode()
        {
        }
    }
}
