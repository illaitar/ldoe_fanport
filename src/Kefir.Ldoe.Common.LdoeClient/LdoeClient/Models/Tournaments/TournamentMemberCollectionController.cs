// PORTED_CLASS: LdoeClient.Models.Tournaments.TournamentMemberCollectionController
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Controllers;
using LdoeClient.Utils;
using Models.Model.Ratings;
using Models.Model.Ratings.Description;

namespace LdoeClient.Models.Tournaments
{
    public class TournamentMemberCollectionController : IController, IEnumerable<TournamentMemberModelController>, IEnumerable
    {
#pragma warning disable 0649
        private Action Updated;
        private Action RatingTableUpdated;
#pragma warning restore 0649
        private readonly TournamentMemberCollection _tournamentsCollection;
        private readonly IDictionary<string, ISharedTournamentRule> _tournamentRules;
        private readonly IBackwardsCompatibilityTournamentValidator _tournamentValidator;
        private List<TournamentMemberModelController> _tournamentControllers;

        // PORTED_RVA: 0x89569f0
        // PORTED_RVA: 0x8956aa0
        public event UpdatedHandler<int> RatingUpdated;

        // PORTED_RVA: 0x8956b50
        // PORTED_RVA: 0x8956c00
        public event UpdatedHandler<int> AwardStateUpdated;

        // PORTED_RVA: 0x8956cb0
        public TournamentMemberCollectionController(TournamentMemberCollection tournamentsCollection, IDictionary<string, ISharedTournamentRule> tournamentRules, IBackwardsCompatibilityTournamentValidator tournamentValidator)
        {
            _tournamentsCollection = tournamentsCollection;
            _tournamentRules = tournamentRules;
            _tournamentValidator = tournamentValidator;
        }

        // PORTED_RVA: 0x8956d10
        public void Activate()
        {
            _tournamentControllers = _tournamentsCollection
                .Where(t => _tournamentValidator.IsValid(t.RuleId))
                .Select(member => new TournamentMemberModelController(_tournamentRules, member))
                .ToList();
            _tournamentControllers.ForEach(tournament => tournament.Activate());
            _tournamentControllers.ForEach(Attach);
            _tournamentsCollection.Added += OnAdded;
            _tournamentsCollection.Removed += OnRemoved;
        }

        // PORTED_RVA: 0x895704c
        private void Attach(TournamentMemberModelController tournament)
        {
            tournament.Member.AwardStateUpdated += OnAwardStateUpdated;
            tournament.Member.Updated += OnMemberUpdated;
            tournament.OwnRatingUpdated += OnRatingUpdated;
            tournament.RatingTableUpdated += OnRatingTableUpdated;
        }

        // PORTED_RVA: 0x8957328
        private void Detach(TournamentMemberModelController tournament)
        {
            tournament.Member.AwardStateUpdated -= OnAwardStateUpdated;
            tournament.Member.Updated -= OnMemberUpdated;
            tournament.OwnRatingUpdated -= OnRatingUpdated;
            tournament.RatingTableUpdated -= OnRatingTableUpdated;
        }

        // PORTED_RVA: 0x8957604
        public void Deactivate()
        {
            _tournamentControllers.ForEach(tournament => tournament.Deactivate());
            _tournamentControllers.ForEach(Detach);
            _tournamentsCollection.Added -= OnAdded;
            _tournamentsCollection.Removed -= OnRemoved;
        }

        // PORTED_RVA: 0x8957824
        private void OnMemberUpdated()
        {
            CallUpdated();
        }

        // PORTED_RVA: 0x8957840
        private void CallUpdated()
        {
            Updated?.Invoke();
        }

        // PORTED_RVA: 0x895785c
        private void OnRemoved(ICollectionModel<TournamentMember> model, TournamentMember member)
        {
            _tournamentValidator.IsValid(member.RuleId);
        }

        // PORTED_RVA: 0x8957918
        private void OnAdded(ICollectionModel<TournamentMember> model, TournamentMember member)
        {
            if (!_tournamentValidator.IsValid(member.RuleId))
            {
                return;
            }

            TournamentMemberModelController controller = new TournamentMemberModelController(_tournamentRules, member);
            controller.Activate();
            Attach(controller);
            _tournamentControllers.Add(controller);
            CallUpdated();
        }

        // PORTED_RVA: 0x8957ec8
        private void OnRatingTableUpdated()
        {
            RatingTableUpdated?.Invoke();
        }

        // PORTED_RVA: 0x8957ee4
        private void OnRatingUpdated(int oldValue, int newValue)
        {
            RatingUpdated?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8957f00
        private void OnAwardStateUpdated(int oldValue, int newValue)
        {
            AwardStateUpdated?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8957f1c
        public bool IsAnyDistributed()
        {
            return _tournamentControllers.Any(tournament => !string.IsNullOrEmpty(tournament.Member.RatingTableId));
        }

        // PORTED_RVA: 0x8958018
        public string GetFirstActiveRatingTableId(INow now)
        {
            if (TryGetFirstActiveTournament(now, out TournamentMemberModelController activeTournament) &&
                !string.IsNullOrEmpty(activeTournament.Member.RatingTableId))
            {
                return activeTournament.Member.RatingTableId;
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x89581b0
        public TournamentMemberModelController GetActiveOrNearestTournament(INow now)
        {
            if (TryGetFirstActiveTournament(now, out TournamentMemberModelController activeTournament))
            {
                return activeTournament;
            }

            return GetNearestTournament(now);
        }

        // PORTED_RVA: 0x89581f0
        private TournamentMemberModelController GetNearestTournament(INow now)
        {
            if (_tournamentControllers.Any(member => member.GetNextOccurrence(now) > now.Get))
            {
                return _tournamentControllers
                    .Where(member => member.GetNextOccurrence(now) > now.Get)
                    .MinByCustom(member => member.GetNextOccurrence(now));
            }

            return _tournamentControllers.MaxByCustom(member => member.GetNextOccurrence(now));
        }

        // PORTED_RVA: 0x8958088
        public bool TryGetFirstActiveTournament(INow now, out TournamentMemberModelController activeTournament)
        {
            activeTournament = _tournamentControllers.FirstOrDefault(tournament => tournament.IsActive(now));
            if (activeTournament != null)
            {
                return true;
            }

            return TryGetFirstNotAwardedTournament(out activeTournament);
        }

        // PORTED_RVA: 0x8958420
        public bool TryGetFirstNotAwardedTournament(out TournamentMemberModelController activeTournament)
        {
            activeTournament = _tournamentControllers.FirstOrDefault(tournament => tournament.Member.StartedTournament && !tournament.Member.FinishedTournament);
            return activeTournament != null;
        }

        // PORTED_RVA: 0x8958548
        public void Reset()
        {
            _tournamentControllers.ForEach(tournament => tournament.Member.Reset());
        }

        // PORTED_RVA: 0x895864c
        public int GetCurrentScore(INow now)
        {
            if (TryGetFirstActiveTournament(now, out TournamentMemberModelController activeTournament))
            {
                return activeTournament.Member.Score;
            }

            return 0;
        }

        // PORTED_RVA: 0x8958688
        public IEnumerator<TournamentMemberModelController> GetEnumerator()
        {
            return _tournamentControllers.GetEnumerator();
        }

        // PORTED_RVA: 0x8958718
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
