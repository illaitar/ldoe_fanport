// PORTED_CLASS: Client.UI.Common.QuestView.BestiaryQuestViewControllers
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Client.Models.Bestiary;
using Client.UI.Common.StringFormatter;
using UnityEngine;

namespace Client.UI.Common.QuestView
{
    public class BestiaryQuestViewControllers : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly RectTransform _root;
        private readonly GameObject _questTemplate;
        private readonly IDictionary<GameObject, BestiaryQuestViewController> _quests =
            new Dictionary<GameObject, BestiaryQuestViewController>();
        private readonly string _takeRewardSound;
        private IEnumerable<BestiaryQuestInfo> _questsInfo;
        private IBestiaryPageModel _model;

        // PORTED_RVA: 0x4a168a4
        public BestiaryQuestViewControllers(
            GameManager manager,
            GameObject questTemplate,
            RectTransform root,
            IEnumerable<BestiaryQuestInfo> questsInfo,
            IBestiaryPageModel model,
            string takeRewardSound)
        {
            _manager = manager;
            _root = root;
            _questTemplate = questTemplate;
            _questsInfo = questsInfo;
            _model = model;
            _takeRewardSound = takeRewardSound;
        }

        // PORTED_RVA: 0x4a169bc
        protected override void OnActivate()
        {
            CreateQuestViews(_root, _questTemplate, _questsInfo, _model, _takeRewardSound);
        }

        // PORTED_RVA: 0x4a169cc
        private void CreateQuestViews(
            RectTransform root,
            GameObject questTemplate,
            IEnumerable<BestiaryQuestInfo> quests,
            IBestiaryPageModel model,
            string takeRewardSound)
        {
            foreach (BestiaryQuestInfo quest in SortQuests(quests))
            {
                GameObject instance = Object.Instantiate(questTemplate, root, false);
                BestiaryQuestViewController controller = new BestiaryQuestViewController(
                    _manager,
                    instance.GetComponent<BestiaryQuestView>(),
                    quest.QuestInfo,
                    new NonFormatter(),
                    quest.RewardInfo,
                    model,
                    takeRewardSound);
                controller.Activate();
                _quests[instance] = controller;
            }
        }

        // PORTED_RVA: 0x4a16e40
        public IEnumerable<BestiaryQuestInfo> SortQuests(IEnumerable<BestiaryQuestInfo> quests)
        {
            return quests
                .OrderBy(quest => quest.QuestInfo.IsCompleted && quest.IsAwarded)
                .ThenBy(quest => !quest.QuestInfo.IsCompleted)
                .ThenBy(quest => quest.QuestInfo.IsCompleted && !quest.IsAwarded);
        }

        // PORTED_RVA: 0x4a1708c
        protected override void OnDeactivate()
        {
            foreach (KeyValuePair<GameObject, BestiaryQuestViewController> pair in _quests)
            {
                pair.Value.Deactivate();
                Object.Destroy(pair.Key);
            }
        }
    }
}
