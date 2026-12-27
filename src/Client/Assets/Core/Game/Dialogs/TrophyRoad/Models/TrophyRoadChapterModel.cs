// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadChapterModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Common.ReactCore;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public class TrophyRoadChapterModel : BaseCoreController, ITrophyRoadChapter, IModel, ISerializableObject, IController
    {
        private readonly EntityContext _context;
        private bool _migrated;
        private bool _migrateToComplete;

        // PORTED_RVA: 0x4df7578
        // PORTED_RVA: 0x4df7614
        public event Action Changed;

        // PORTED_RVA: 0x4df76b0
        // PORTED_RVA: 0x4df774c
        public event Action PremiumStateChanged;

        // PORTED_RVA: 0x4df77e8
        // PORTED_RVA: 0x4df7898
        public event Action<string> OnCompleted;

        // PORTED_RVA: 0x4df7948
        // PORTED_RVA: 0x4df79e4
        public event Action PartChanged;

        // PORTED_RVA: 0x4df7a80
        // PORTED_RVA: 0x4df7b1c
        public event Action PartCompleted;

        // PORTED_RVA: 0x4df7bb8
        public ChapterDescription Description { get; }

        // PORTED_RVA: 0x4df7bc0
        // PORTED_RVA: 0x4df7bc8
        public bool IsPremiumUnlocked { get; private set; }

        // PORTED_RVA: 0x4df7bd0
        public IDictionary<string, ITrophyRoadChapterPart> Parts { get; }

        // PORTED_RVA: 0x4df7bd8
        // PORTED_RVA: 0x4df7be0
        public bool Started { get; private set; }

        // PORTED_RVA: 0x4df7be8
        // PORTED_RVA: 0x4df7bf0
        public bool Completed { get; private set; }

        // PORTED_RVA: 0x4df7bf8
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4df7c00
        public bool InProgress => Started && !Completed;

        // PORTED_RVA: 0x4df7c20
        public TrophyRoadChapterModel(EntityContext context, ChapterDescription description, IDictionary<string, object> initNode)
        {
            Parts = new Descriptions<ITrophyRoadChapterPart>();
            _context = context;
            Description = description;
            Started = initNode.GetBool("started", false);
            Completed = initNode.GetBool("completed", false);
            IsPremiumUnlocked = initNode.GetBool("is_premium_unlocked", false);
            _migrated = initNode.GetBool("migrated", false);
            _migrateToComplete = initNode.GetBool("migrate_to_complete", false);
            IDictionary<string, object> partsNode = initNode.TryGetNode("parts");
            foreach (string partId in Description.Parts.Keys)
            {
                PartDescription partDescription = Description.Parts[partId];
                IDictionary<string, object> partNode = partsNode.TryGetNode(partId);
                Parts.Add(partId, new TrophyRoadChapterPartModel(_context, partDescription, this, partNode));
            }
        }

        // PORTED_RVA: 0x4df826c
        protected override void OnActivate()
        {
            if (!_migrated)
            {
                _migrated = true;
                _migrateToComplete = Description.OldPlayersCompleteRequirement.Check(_context.Player, _context.Arguments);
            }

            foreach (ITrophyRoadChapterPart part in Parts.Values)
            {
                part.Activate();
                part.Changed += OnPartModelChanged;
                part.PartCompleted += OnPartModelCompleted;
            }

            foreach (ITrophyRoadChapterPart part in Parts.Values)
            {
                part.SynchronizeChapterPartAndQuestState();
            }
        }

        // PORTED_RVA: 0x4df8b1c
        public void Start()
        {
            Started = true;
            Description.StartReward.Award(_context.Player, _context.Arguments);
            if (_migrateToComplete)
            {
                Complete();
            }
            else
            {
                StartNextPart();
                TryToCompleteChapter();
            }

            CallChanged();
        }

        // PORTED_RVA: 0x4df9678
        public float GetProgress()
        {
            return Parts.Values.Sum(part => part.GetProgress()) / Parts.Count;
        }

        // PORTED_RVA: 0x4df988c
        public void UnlockPremium()
        {
            IsPremiumUnlocked = true;
            CallPremiumStateChanged();
        }

        // PORTED_RVA: 0x4df9188
        private void StartNextPart()
        {
            if (Parts.Values.Any(chapter => chapter.InProgress))
            {
                return;
            }

            ITrophyRoadChapterPart part = Parts.Values.FirstOrDefault(chapter => !chapter.Completed);
            part?.Start();
        }

        // PORTED_RVA: 0x4df98cc
        private void OnPartModelCompleted()
        {
            if (!TryToCompleteChapter())
            {
                StartNextPart();
            }

            PartCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4df94b8
        private bool TryToCompleteChapter()
        {
            if (Completed || Parts.Values.Any(partModel => !partModel.Completed))
            {
                return false;
            }

            Complete();
            return true;
        }

        // PORTED_RVA: 0x4df8c58
        private void Complete()
        {
            if (Completed)
            {
                return;
            }

            Completed = true;
            foreach (ITrophyRoadChapterPart part in Parts.Values)
            {
                if (!part.Started)
                {
                    part.Start();
                }

                part.Complete();
            }

            Description.CompleteReward.Award(_context.Player, _context.Arguments);
            CallCompleted();
        }

        // PORTED_RVA: 0x4df9938
        private void OnPartModelChanged()
        {
            CallChanged();
            PartChanged?.Invoke();
        }

        // PORTED_RVA: 0x4df965c
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x4df98b0
        private void CallPremiumStateChanged()
        {
            PremiumStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4df9908
        private void CallCompleted()
        {
            OnCompleted?.Invoke(Description.Id);
        }

        // PORTED_RVA: 0x4df997c
        public IEnumerable<PartRewardsInfo> GetChapterRewardsInfo(GameManager manager, bool onlyUnclaimed = false)
        {
            return Parts.Values.Select(partModel => partModel.GetPartRewardsInfo(manager, onlyUnclaimed, false));
        }

        // PORTED_RVA: 0x4df9af0
        public IEnumerable<SingleRewardInfo> GetChapterShowcaseRewardsInfo(GameManager manager)
        {
            bool hasAnyPremium = _context.Player.Context.Player.TrophyRoad.ThereIsAnyPremium(this);
            bool isLocked = !Started;
            IEnumerable<SingleRewardInfo> freeRewards = FactoryManager.Factory
                .Build<IRewardInfo>(Description.ShowcaseReward.Type, manager, Description.ShowcaseReward)
                .GetInfo(false)
                .Select(rewardInfo =>
                {
                    rewardInfo.SetRewardLockType(isLocked ? RewardLockType.Common : RewardLockType.Unlock);
                    return rewardInfo;
                });
            IEnumerable<SingleRewardInfo> premiumRewards = FactoryManager.Factory
                .Build<IRewardInfo>(Description.ShowcasePremiumReward.Type, manager, Description.ShowcasePremiumReward)
                .GetInfo(false)
                .Select(rewardInfo =>
                {
                    rewardInfo.SetRewardType(RewardType.Premium);
                    rewardInfo.SetRewardLockType(hasAnyPremium ? (isLocked ? RewardLockType.Common : RewardLockType.Unlock) : RewardLockType.Premium);
                    return rewardInfo;
                });
            return freeRewards.Concat(premiumRewards);
        }

        // PORTED_RVA: 0x4df9ff4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("started", Started);
            writer.NextValue();
            writer.WriteKeyValue("migrated", _migrated);
            writer.NextValue();
            writer.WriteKeyValue("migrate_to_complete", _migrateToComplete);
            writer.NextValue();
            writer.WriteKeyValue("completed", Completed);
            writer.NextValue();
            writer.WriteKeyValue("is_premium_unlocked", IsPremiumUnlocked);
            writer.NextValue();
            writer.WriteKey("parts");
            writer.WriteDictionaryStart();
            bool hasValue = false;
            foreach (KeyValuePair<string, ITrophyRoadChapterPart> pair in Parts)
            {
                if (!pair.Value.IsSerializable)
                {
                    continue;
                }

                if (hasValue)
                {
                    writer.NextValue();
                }

                writer.WriteKey(pair.Key);
                writer.WriteValue(pair.Value);
                hasValue = true;
            }

            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x4dfaad8
        protected override void OnDeactivate()
        {
            foreach (ITrophyRoadChapterPart part in Parts.Values)
            {
                part.Changed -= OnPartModelChanged;
                part.PartCompleted -= OnPartModelCompleted;
                part.Deactivate();
            }
        }
    }
}
