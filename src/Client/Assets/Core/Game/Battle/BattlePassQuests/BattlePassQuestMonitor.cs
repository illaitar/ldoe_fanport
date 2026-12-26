// PORTED_CLASS: Assets.Core.Game.Battle.BattlePassQuests.BattlePassQuestMonitor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Quests;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using I2.Loc;

namespace Assets.Core.Game.Battle.BattlePassQuests
{
    public class BattlePassQuestMonitor
    {
        private readonly BattleUiController _battleUiController;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4c7cf1c
        public BattlePassQuestMonitor(GameManager manager, BattleUiController battleUiController)
        {
            _manager = manager;
            _battleUiController = battleUiController;
            Attach();
        }

        // PORTED_RVA: 0x4c7cf68
        private void Attach()
        {
            var questsDescriptions = _manager.References.QuestsCharacterUiViewDescription.QuestsDescriptions;
            for (int i = 0; i < questsDescriptions.Count; i++)
            {
                _manager.Player.Resources[questsDescriptions[i].ResourceId].AmountChanged += QuestStapDoneOnAmountChanged;
            }
        }

        // PORTED_RVA: 0x4c7d180
        private void QuestStapDoneOnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue > oldvalue)
            {
                var questDescription = GetQuestDescriptionByResource(resource.Id);
                _battleUiController.FollowNotify(LocalizationManager.GetTermTranslation(questDescription.Notification), NotifyHudType.Good);
                _manager.SoundManager.PlaySound(questDescription.Sound);
            }
        }

        // PORTED_RVA: 0x4c7d304
        private QuestCharacterUIViewDescription GetQuestDescriptionByResource(string resourceId)
        {
            var questsDescriptions = _manager.References.QuestsCharacterUiViewDescription.QuestsDescriptions;
            for (int i = 0; i < questsDescriptions.Count; i++)
            {
                if (resourceId == questsDescriptions[i].ResourceId)
                {
                    return questsDescriptions[i];
                }
            }
            return null;
        }

        // PORTED_RVA: 0x4c7d3ec
        public void Dispose()
        {
            var questsDescriptions = _manager.References.QuestsCharacterUiViewDescription.QuestsDescriptions;
            for (int i = 0; i < questsDescriptions.Count; i++)
            {
                _manager.Player.Resources[questsDescriptions[i].ResourceId].AmountChanged -= QuestStapDoneOnAmountChanged;
            }
        }
    }
}
