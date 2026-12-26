// PORTED_CLASS: LdoeClient.Models.Tournaments.TournamentMemberModelController
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Property;
using LdoeClient.Controllers;
using Model.Ratings;
using Models.Model.Ratings;
using Models.Model.Ratings.Description;
using Models.Utils.Collections;

namespace LdoeClient.Models.Tournaments
{
    public class TournamentMemberModelController : IController
    {
#pragma warning disable 0649
        private Action Updated;
#pragma warning restore 0649
        private readonly IDictionary<string, ISharedTournamentRule> _rules;

        // PORTED_RVA: 0x895728c
        // PORTED_RVA: 0x8957568
        public event Action RatingTableUpdated;

        // PORTED_RVA: 0x89571dc
        // PORTED_RVA: 0x89574b8
        public event UpdatedHandler<int> OwnRatingUpdated;

        // PORTED_RVA: 0x8959184
        public TournamentMember Member { get; }

        // PORTED_RVA: 0x895918c
        // PORTED_RVA: 0x8959194
        public int MemberIndex { get; private set; }

        // PORTED_RVA: 0x895919c
        public CustomSortedSet<TournamentScore> SortedRatingTable { get; } = new CustomSortedSet<TournamentScore>(30, new TournamentScoreComparer());

        // PORTED_RVA: 0x89591a4
        public ISharedTournamentRule Rule { get; }

        // PORTED_RVA: 0x8957ac8
        public TournamentMemberModelController(IDictionary<string, ISharedTournamentRule> rules, TournamentMember member)
        {
            _rules = rules;
            Member = member;
            Rule = _rules[Member.RuleId];
        }

        // PORTED_RVA: 0x8957c58
        public void Activate()
        {
            FillSortedCollection();
            UpdateMemberIndex();
            Member.Changed += OnChanged;
            Member.Updated += OnUpdated;
            Member.RatingTable.PropertyAdded += OnScoreAdded;
            Member.RatingTable.PropertyRemoved += OnScoreRemoved;
            Member.RatingTable.Updated += OnRatingTableUpdated;
            Member.OwnRatingUpdated += OnOwnRatingUpdated;
        }

        // PORTED_RVA: 0x89588dc
        public void Deactivate()
        {
            Member.Changed -= OnChanged;
            Member.Updated -= OnUpdated;
            Member.RatingTable.PropertyAdded -= OnScoreAdded;
            Member.RatingTable.PropertyRemoved -= OnScoreRemoved;
            Member.RatingTable.Updated -= OnRatingTableUpdated;
            Member.OwnRatingUpdated -= OnOwnRatingUpdated;
        }

        // PORTED_RVA: 0x89596c8
        private void OnUpdated()
        {
            CallUpdated();
        }

        // PORTED_RVA: 0x8959700
        private void OnChanged(IProperty property)
        {
            CallUpdated();
        }

        // PORTED_RVA: 0x89591ac
        private void FillSortedCollection()
        {
            SortedRatingTable.Clear();
            foreach (TournamentScore score in Member.RatingTable.GetAll())
            {
                SortedRatingTable.Add(score);
            }

            SortedRatingTable.Sort();
        }

        // PORTED_RVA: 0x8958edc
        public bool IsActive(INow now)
        {
            if (Rule == null)
            {
                return false;
            }

            if (Member.Version != Rule.Version)
            {
                return false;
            }

            if (!Rule.Schedule.IsActive(now))
            {
                return false;
            }

            return Member.Period == Rule.Schedule.GetPeriod(now);
        }

        // PORTED_RVA: 0x8958c90
        public long GetNextOccurrence(INow now)
        {
            if (Rule == null)
            {
                return -1L;
            }

            return Rule.Schedule.GetNextOccurrence(now);
        }

        // PORTED_RVA: 0x895971c
        private void OnScoreAdded(IProperty property)
        {
            SortedRatingTable.SafeAddItem((TournamentScore)property);
            UpdateMemberIndex();
        }

        // PORTED_RVA: 0x89597c8
        private void OnScoreRemoved(IProperty property)
        {
            SortedRatingTable.Remove((TournamentScore)property);
            UpdateMemberIndex();
        }

        // PORTED_RVA: 0x8959874
        private void OnRatingTableUpdated()
        {
            CallRatingUpdated();
        }

        // PORTED_RVA: 0x89598ac
        private void OnOwnRatingUpdated(int oldValue, int newValue)
        {
            if (SortedRatingTable.Contains(Member.MemberId))
            {
                SortedRatingTable.UpdateItem(Member.MemberId, score => score.SetScore(newValue));
                UpdateMemberIndex();
            }

            CallRatingUpdated();
            OwnRatingUpdated?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89594cc
        private void UpdateMemberIndex()
        {
            int index = 0;
            foreach (TournamentScore score in SortedRatingTable)
            {
                if (score.MemberId == Member.MemberId)
                {
                    MemberIndex = index;
                    break;
                }

                index++;
            }
        }

        // PORTED_RVA: 0x89596e4
        private void CallUpdated()
        {
            Updated?.Invoke();
        }

        // PORTED_RVA: 0x8959890
        private void CallRatingUpdated()
        {
            RatingTableUpdated?.Invoke();
        }
    }
}
