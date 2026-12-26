// PORTED_CLASS: Client.Models.Bestiary.BestiaryModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.Users.EventModel;
using Extensions;

namespace Client.Models.Bestiary
{
    public sealed class BestiaryModel : IEventModel, IModel, ISerializableObject, IIdentified
    {
        private readonly IDictionary<string, IBestiaryPageModel> _pages = new Dictionary<string, IBestiaryPageModel>();
        private const string AnalyticsPinLabel = "task_button";
        private const string AnalyticsUnpinLabel = "task_button";

        // PORTED_RVA: 0x4d86f14
        // PORTED_RVA: 0x4d86fb0
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x4d8704c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4d87054
        public string Id => Description.Id;

        // PORTED_RVA: 0x4d8706c
        public bool Available => Context.AvailabilityObserver.Check();

        // PORTED_RVA: 0x4d87118
        public bool HasLeftoverState => false;

        // PORTED_RVA: 0x4d87120
        public EventModelContext Context { get; }

        // PORTED_RVA: 0x4d87128
        public BestiaryDescription Description { get; }

        // PORTED_RVA: 0x4d85fe4
        public BestiaryModel(EventModelContext context, IDictionary<string, object> initNode, BestiaryDescription description)
        {
            Context = context;
            Description = description;
            foreach (IBestiaryPageModel page in CreatePageModels(initNode))
            {
                _pages.Add(page.Description.Id, page);
            }
        }

        // PORTED_RVA: 0x4d871cc
        void IEventModel.Reset()
        {
            _pages.Clear();
            foreach (IBestiaryPageModel page in CreatePageModels(EmptyRaw.Default))
            {
                _pages.Add(page.Description.Id, page);
            }
        }

        // PORTED_RVA: 0x4d8766c
        void IEventModel.Init()
        {
            foreach (IBestiaryPageModel page in _pages.Values)
            {
                page.Init();
            }
            AttachPages();
        }

        // PORTED_RVA: 0x4d87de4
        void IEventModel.Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4d87de8
        void IEventModel.Dispose()
        {
            foreach (IBestiaryPageModel page in _pages.Values)
            {
                page.Deactivate();
            }
            DetachPages();
            foreach (IBestiaryPageModel page in _pages.Values)
            {
                page.Dispose();
            }
        }

        // PORTED_RVA: 0x4d87a04
        private void AttachPages()
        {
            foreach (IBestiaryPageModel page in _pages.Values)
            {
                page.PageChanged += OnPageChanged;
            }
        }

        // PORTED_RVA: 0x4d88440
        private void DetachPages()
        {
            foreach (IBestiaryPageModel page in _pages.Values)
            {
                page.PageChanged -= OnPageChanged;
            }
        }

        // PORTED_RVA: 0x4d88824
        private void OnPageChanged()
        {
            Changed();
        }

        // PORTED_RVA: 0x4d88864
        public IBestiaryPageModel GetPageModel(string id)
        {
            return _pages[id];
        }

        // PORTED_RVA: 0x4d8890c
        public IBestiaryPageModel GetActivePageModel()
        {
            foreach (IBestiaryPageModel page in _pages.Values)
            {
                if (page.IsAvailable() && (!page.IsCompleted() || page.GetNotificationsCount() > 0))
                {
                    return page;
                }
            }
            return _pages.Values.LastOrDefault(page => page.IsCompleted()) ?? _pages.Values.First();
        }

        // PORTED_RVA: 0x4d88f64
        public int GetNotificationsCount()
        {
            return _pages.Values.Sum(pageModel => pageModel.GetNotificationsCount());
        }

        // PORTED_RVA: 0x4d890e4
        public int GeRewardsCount()
        {
            return _pages.Values.Sum(pageModel => pageModel.GetRewardsCount());
        }

        // PORTED_RVA: 0x4d89264
        private void PinQuest(string questId)
        {
            var quests = Context.Player.QuestsCollection;
            if (quests == null)
            {
                return;
            }
            var questInfo = quests.GetQuestInfo(questId);
            if (questInfo == null)
            {
                return;
            }
            bool isCompleted = questInfo.IsCompleted;
            foreach (string id in _pages.Values.SelectMany(page => page.Description.SimpleQuests))
            {
                if (quests.UnpinQuest(id))
                {
                    Context.Player.Context.AnalyticsManager.CustomTrack(true, true, Description.AnalyticsCategory, Description.AnalyticsAction, AnalyticsUnpinLabel, 0, id);
                }
            }
            if (!isCompleted)
            {
                quests.PinQuest(questId);
                Context.Player.Context.AnalyticsManager.CustomTrack(true, true, Description.AnalyticsCategory, Description.AnalyticsAction, AnalyticsPinLabel, 1, questId);
            }
        }

        // PORTED_RVA: 0x4d87130
        private IEnumerable<IBestiaryPageModel> CreatePageModels(IDictionary<string, object> initNode)
        {
            IBestiaryPageModel prev = new CompletedBestiaryPageModel(Description.BestiaryPages[0]);
            foreach (BestiaryPageDescription pageDescr in Description.BestiaryPages)
            {
                BestiaryPageModel page = new BestiaryPageModel(Context.Player, pageDescr, prev, Description, PinQuest, initNode.TryGetNode(pageDescr.Id));
                prev = page;
                yield return page;
            }
        }

        // PORTED_RVA: 0x4d88844
        public void CallChanged()
        {
            Changed();
        }

        // PORTED_RVA: 0x4d8984c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IBestiaryPageModel> kvp in _pages)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
