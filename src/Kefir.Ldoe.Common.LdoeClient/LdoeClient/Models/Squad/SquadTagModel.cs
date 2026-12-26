// PORTED_CLASS: LdoeClient.Models.Squad.SquadTagModel
using Models.Model.Tag;

namespace LdoeClient.Models.Squad
{
    public class SquadTagModel : BaseTagModel
    {
        private readonly ITagDescription _description;

        // PORTED_RVA: 0x89621d4
        public override ITagDescription Description => _description;

        // PORTED_RVA: 0x895c83c
        public SquadTagModel(string tagName, long tagIndex, ITagDescription description)
        {
            _description = description;
            _name = tagName;
            _index = tagIndex;
        }

        // PORTED_RVA: 0x89621cc
        public override void AddListener()
        {
        }

        // PORTED_RVA: 0x89621d0
        public override void RemoveListener()
        {
        }
    }
}
