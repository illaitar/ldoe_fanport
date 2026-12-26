// PORTED_CLASS: Model.Ratings.TournamentScore
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Model.Ratings
{
    public class TournamentScore : HybridStorageModel
    {
        private readonly StringProperty _memberName = new StringProperty("mn");
        private readonly StringProperty _memberId = new StringProperty("mid");
        private readonly IntProperty _score = new IntProperty("sc", 0);
        private readonly IntProperty _rate = new IntProperty("ra", 0);

        public string MemberName
        {
            // PORTED_RVA: 0x8a86860
            get => _memberName.Value;
        }

        public string MemberId
        {
            // PORTED_RVA: 0x8a868a8
            get => Id;
        }

        public int Score
        {
            // PORTED_RVA: 0x8a868f0
            get => _score.Value;
        }

        // PORTED_RVA: 0x8a86938
        public TournamentScore(string id, IEntity entity)
            : base(id, entity)
        {
            AddProperties();
        }

        // PORTED_RVA: 0x8a86c08
        public void SetScore(int score)
        {
            _score.Value = score;
        }

        // PORTED_RVA: 0x8a86acc
        private void AddProperties()
        {
            _data.AddProperty(_memberName);
            _data.AddProperty(_score);
            _data.AddProperty(_rate);
            _data.AddProperty(_memberId);
        }
    }
}
