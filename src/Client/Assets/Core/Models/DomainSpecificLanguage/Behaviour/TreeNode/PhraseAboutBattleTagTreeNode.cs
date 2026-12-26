// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseAboutBattleTagTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseAboutBattleTagTreeNode : BehaviourTreeNode<PhraseAboutBattleTagTreeNodeDescription>
    {
        // PORTED_RVA: 0x4699754
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            string format = LocalizationManager.GetTermTranslation(_description.Phrase);
            string tagName = context.SyncContext.SyncGameManager.Models.UserModel.TagName;
            string phrase = string.Format(format, tagName);
            behaviourOwner.CallPhrase(phrase, _description.Hud, _description.Duration, false);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46999a4
        public PhraseAboutBattleTagTreeNode()
        {
        }
    }
}
