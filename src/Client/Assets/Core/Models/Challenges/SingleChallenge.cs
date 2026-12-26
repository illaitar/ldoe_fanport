// PORTED_CLASS: Assets.Core.Models.Challenges.SingleChallenge
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Challenges.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Ratings;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Challenges
{
    public class SingleChallenge : global::Assets.Core.Models.Entity.Entity
    {
        private string _descriptionId;
        private IResource _resource;
        private SingleRating _singleRating;

        public event Action Complete;
        public event Action ProcessUpdate;
        public event Action<string> PlayerPlaceDown;

        public bool IsInitialized { get; private set; }
        public bool IsCompleted { get; private set; }
        public int PlayerPlace { get; private set; }
        public List<SingleChallengePlace> Places { get; private set; }

        public double EndTs
        {
            // PORTED_RVA: 0x5e5efe4
            get => _singleRating.EndTs;
        }

        public int PlayerPoints
        {
            // PORTED_RVA: 0x5e5effc
            get => (int)_resource.GetAmount();
        }

        public SingleChallengeDescription Description { get; private set; }
        public SingleChallengeQuestDescription Quest { get; private set; }

        // PORTED_RVA: 0x5e5f0dc
        public SingleChallenge(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            IsInitialized = initNode.GetBool("is_initialized", false);
            IsCompleted = initNode.GetBool("is_completed", false);
            _descriptionId = initNode.GetString("description_id", "");
            if (string.IsNullOrEmpty(_descriptionId))
            {
                return;
            }

            SetDescriptions();
            _singleRating = _context.Player.SingleRatings.Get<SingleRating>(Description.RatingId);
            if (_singleRating.Description != null)
            {
                InitPlaces();
            }
        }

        // PORTED_RVA: 0x5e5f418
        private void InitPlaces()
        {
            Places = new List<SingleChallengePlace>(_singleRating.Description.Percents.Count + 1);
            for (int i = 0; i <= _singleRating.Description.Percents.Count; i++)
            {
                Places.Add(new SingleChallengePlace());
            }

            UpdatePlaces();
        }

        // PORTED_RVA: 0x5e5f294
        private void SetDescriptions()
        {
            Description = _context.References.SingleChallenges.Challenges[_descriptionId];
            Quest = _context.References.SingleChallenges.Quests[Description.QuestId];
            _resource = _context.Player.Resources[Quest.ResourceId];
        }

        // PORTED_RVA: 0x5e5f668
        public void Init(string descriptionId)
        {
            _descriptionId = descriptionId;
            SetDescriptions();
            _singleRating = _context.Player.SingleRatings.Get<SingleRating>(Description.RatingId);
            Quest.StartReward.Award(_context.Player);
            IsInitialized = true;
            IsCompleted = false;
            MarkChanged();
        }

        // PORTED_RVA: 0x5e5f878
        public bool CheckPrepared()
        {
            return Quest.Requirement.Check(_context.Player);
        }

        // PORTED_RVA: 0x5e5f93c
        public void ResetQuest()
        {
            Quest.ResetReward.Award(_context.Player);
        }

        // PORTED_RVA: 0x5e5fa04
        public void Start()
        {
            Description.StartReward.Award(_context.Player);
            _singleRating.Start(_context.TsNow.Now + Description.Time);
            InitPlaces();
        }

        // PORTED_RVA: 0x5e5eab0
        public void Update()
        {
            UpdatePlaces();
            ProcessUpdate?.Invoke();
        }

        // PORTED_RVA: 0x5e5fb78
        public void FinalizeChallenge()
        {
            Update();
            IsCompleted = true;
            MarkChanged();
        }

        // PORTED_RVA: 0x5e5f5bc
        private void UpdatePlaces()
        {
            int place = CalculatePlaces(Places, _singleRating.GetProgress());
            if (PlayerPlace < place)
            {
                PlayerPlaceDown?.Invoke(Places[place - 1].Name);
            }

            PlayerPlace = place;
        }

        // PORTED_RVA: 0x5e5ff20
        public double GetRatingDownTs(out string name)
        {
            float progress = _singleRating.GetProgress();
            List<SingleChallengePlace> places = new List<SingleChallengePlace>(Places);
            while (true)
            {
                progress = Mathf.Clamp01(progress + 0.05f);
                int place = CalculatePlaces(places, progress);
                if (PlayerPlace < place)
                {
                    name = places[place - 1].Name;
                    return _singleRating.EndTs - Description.Time + progress * Description.Time;
                }

                if (progress >= 1f)
                {
                    name = string.Empty;
                    return 0.0;
                }
            }
        }

        // PORTED_RVA: 0x5e5fbac
        private int CalculatePlaces(List<SingleChallengePlace> places, float progress)
        {
            int count = _singleRating.Members.Items.Count;
            for (int i = 0; i < count; i++)
            {
                SingleRatingMember member = _singleRating.Members.Items[i];
                string curveId = _singleRating.Description.CurveIds[member.CurveIndex];
                AnimationCurve curve = _context.References.CurveReferences.GetByKey(curveId);
                int points = (int)(curve.Evaluate(progress) * (member.Percent / 100f) * Description.MaxPoints);
                places[i].IsPlayer = false;
                places[i].Name = member.Name;
                places[i].Points = points;
            }

            places[count].IsPlayer = true;
            places[count].Name = _context.Player.Name;
            places[count].Points = PlayerPoints;
            places.Sort((a, b) =>
            {
                if (a.Points == b.Points)
                {
                    if (a.IsPlayer)
                    {
                        return -1;
                    }

                    return b.IsPlayer ? 1 : 0;
                }

                return a.Points > b.Points ? -1 : 1;
            });

            for (int i = 0; i < places.Count; i++)
            {
                if (places[i].IsPlayer)
                {
                    return i;
                }
            }

            return PlayerPlace;
        }

        // PORTED_RVA: 0x5e600a8
        public void GetRewards()
        {
            UpdatePlaces();
            _context.AnalyticsManager.SendChallengeComplete(PlayerPlace, PlayerPoints, Description.Id, _singleRating.VariantId);
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddLong("place", PlayerPlace);
            Description.Reward.Award(_context.Player, arguments);
            IsInitialized = false;
            IsCompleted = false;
            Complete?.Invoke();
            MarkChanged();
        }

        // PORTED_RVA: 0x5e5f7b0
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e6023c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("description_id", _descriptionId);
            if (IsInitialized)
            {
                writer.NextValue();
                writer.WriteKeyValue("is_initialized", IsInitialized);
            }

            if (IsCompleted)
            {
                writer.NextValue();
                writer.WriteKeyValue("is_completed", IsCompleted);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
