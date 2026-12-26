// PORTED_CLASS: Models.Model.Ratings.TournamentMember
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Utility.Logger;
using Model.Ratings;
using Models.Model.Ratings.History;

namespace Models.Model.Ratings
{
    public class TournamentMember : HybridStorageModel.HybridStorageModel
    {
        private Action<string> Started;
        private readonly StringProperty _name;
        private readonly StringProperty _memberId;
        private readonly StringProperty _ratingTableId;
        private readonly IntProperty _rate;
        private readonly IntProperty _version;
        private readonly LongProperty _period;
        private readonly IntProperty _score;
        private readonly StringProperty _tournamentId;
        private readonly StringProperty _ruleId;
        private readonly IntProperty _awardState;
        private readonly IntProperty _awardPlace;
        private readonly TournamentScores _ratingTable;
        private readonly AwardedTags _awardedTags;
        private TournamentScore _ownTournamentScore;
        private readonly ILogger _logger;
        private static readonly IStrategy _strategy;
        private static readonly int _diffIndex;
        private static readonly int _wholeIndex;

        // PORTED_RVA: 0x8b68338
        static TournamentMember()
        {
            Dictionary<Definition, IStrategy> definitions = new Dictionary<Definition, IStrategy>
            {
                { Definition.Room, new ExceptStrategy(new[] { "tb" }) },
                { Definition.Client, AllKeysStrategy.Instance },
                { Definition.Member, AllKeysStrategy.Instance },
                { Definition.Database, AllKeysStrategy.Instance },
                { Definition.Public, new ExceptStrategy(new[] { "tb" }) }
            };
            _strategy = new DefinitionsStrategy(definitions, AllKeysStrategy.Instance);
            _diffIndex = 5;
            _wholeIndex = 6;
        }

        public event UpdatedHandler<int> OwnRatingUpdated
        {
            // PORTED_RVA: 0x8b673ac
            add => _score.Updated += value;
            // PORTED_RVA: 0x8b67404
            remove => _score.Updated -= value;
        }

        public event UpdatedHandler<int> AwardStateUpdated
        {
            // PORTED_RVA: 0x8b6745c
            add => _awardState.Updated += value;
            // PORTED_RVA: 0x8b674b4
            remove => _awardState.Updated -= value;
        }

        // PORTED_RVA: 0x8b6750c
        public bool Distributed => !string.IsNullOrEmpty(RatingTableId);

        // PORTED_RVA: 0x8b67574
        public bool StartedTournament => !string.IsNullOrEmpty(TournamentId);

        // PORTED_RVA: 0x8b675dc
        public bool FinishedTournament => AwardState != TournamentMemberAwardState.None;

        // PORTED_RVA: 0x8b6763c
        public string MemberId => _memberId.Value;

        // PORTED_RVA: 0x8b6752c
        public string RatingTableId => _ratingTableId.Value;

        // PORTED_RVA: 0x8b67684
        public int Version => _version.Value;

        // PORTED_RVA: 0x8b676cc
        public long Period => _period.Value;

        // PORTED_RVA: 0x8b67714
        public int Score => _score.Value;

        // PORTED_RVA: 0x8b675f4
        public TournamentMemberAwardState AwardState => (TournamentMemberAwardState)_awardState.Value;

        // PORTED_RVA: 0x8b6775c
        public int AwardPlace => _awardPlace.Value;

        // PORTED_RVA: 0x8b67594
        public string TournamentId => _tournamentId.Value;

        // PORTED_RVA: 0x8b677a4
        public string RuleId => _ruleId.Value;

        // PORTED_RVA: 0x8b677ec
        public TournamentScores RatingTable => _ratingTable;

        // PORTED_RVA: 0x8b677f4
        public AwardedTags AwardedTags => _awardedTags;

        // PORTED_RVA: 0x8b677fc
        public TournamentMember(string id, IEntity entity)
            : base(id, entity, null, _strategy)
        {
            _logger = entity.Context.Loggers.ToggleableGet("TournamentMember");
            _name = _data.AddProperty(new StringProperty("n"));
            _memberId = _data.AddProperty(new StringProperty("mid"));
            _ratingTableId = _data.AddProperty(new StringProperty("tbid"));
            _rate = _data.AddProperty(new IntProperty("rt", 0));
            _version = _data.AddProperty(new IntProperty("v", 0));
            _period = _data.AddProperty(new LongProperty("p", 0L));
            _score = _data.AddProperty(new IntProperty("sc", 0));
            _tournamentId = _data.AddProperty(new StringProperty("tid"));
            _ruleId = _data.AddProperty(new StringProperty("rid"));
            _awardState = _data.AddProperty(new IntProperty("as", 0));
            _awardPlace = _data.AddProperty(new IntProperty("ap", -1));
            _ratingTable = _data.AddProperty(new TournamentScores("tb", entity));
            _awardedTags = _data.AddProperty(new AwardedTags(entity));
            _ruleId.Value = id;
        }

        // PORTED_RVA: 0x8b681e4
        public void Reset()
        {
            _memberId.Value = string.Empty;
            _ratingTableId.Value = string.Empty;
            _rate.Value = 0;
            _version.Value = 0;
            _period.Value = 0L;
            _score.Value = 0;
            _tournamentId.Value = string.Empty;
            _awardState.Value = 0;
            _awardPlace.Value = -1;
            _ratingTable.Clear();
        }
    }
}
