// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseSequenceTreeNode
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseSequenceTreeNode : BehaviourTreeNode<PhraseSequenceTreeNodeDescription>
    {
        private Timer _untilNextPhraseTimer;
        private int _currentPhraseIndex;

        // PORTED_RVA: 0x4699d00
        private bool IsCurrentPhraseLast => _currentPhraseIndex == _description.Phrases.Count - 1;

        // PORTED_RVA: 0x4699dbc
        private PhraseSequenceItemDescription CurrentPhraseDescription => _description.Phrases[_currentPhraseIndex];

        // PORTED_RVA: 0x4699e6c
        protected override void OnInit()
        {
            _untilNextPhraseTimer = new Timer(0.0);
            _currentPhraseIndex = -1;
        }

        // PORTED_RVA: 0x4699edc
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_untilNextPhraseTimer.IsCompleted)
            {
                if (IsCurrentPhraseLast)
                {
                    return EBehaviourTreeNodeResult.SUCCESS;
                }

                _currentPhraseIndex++;
                CallCurrentPhrase(player, behaviourOwner);
                RestartTimerForCurrentPhrase();
            }

            _untilNextPhraseTimer.Update((float)_behaviourContext.DeltaTime);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x4699ffc
        private void CallCurrentPhrase(Player player, CharacterModel behaviourOwner)
        {
            PhraseSequenceItemDescription phraseDescr = CurrentPhraseDescription;
            string label = phraseDescr.Phrase.GetLabel(player, player.Context.Arguments);
            behaviourOwner.CallPhrase(label, phraseDescr.OverrideHud, phraseDescr.OverrideDuration, !(phraseDescr.Phrase is FormatLabel));
        }

        // PORTED_RVA: 0x469a180
        private void RestartTimerForCurrentPhrase()
        {
            float duration = IsCurrentPhraseLast
                ? CurrentPhraseDescription.OverrideDuration
                : CurrentPhraseDescription.OverrideDuration + CurrentPhraseDescription.OverrideDelay;
            _untilNextPhraseTimer.Reset(duration);
        }

        // PORTED_RVA: 0x469a1f0
        public PhraseSequenceTreeNode()
        {
        }
    }
}
