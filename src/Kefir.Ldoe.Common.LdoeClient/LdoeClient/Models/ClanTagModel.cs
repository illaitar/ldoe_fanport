// PORTED_CLASS: LdoeClient.Models.ClanTagModel
using Models.Model.ClanMember;
using Models.Model.Tag;

namespace LdoeClient.Models
{
    public class ClanTagModel : BaseTagModel
    {
        private readonly IClanMember _member;
        private readonly ITagDescription _tagDescription;

        // PORTED_RVA: 0x8944fb4
        public override ITagDescription Description => _tagDescription;

        // PORTED_RVA: 0x8944c5c
        public ClanTagModel(IClanMember member, ITagDescription tagDescription)
        {
            _member = member;
            _tagDescription = tagDescription;
            _name = _member.TagName;
            _index = _member.TagIndex;
        }

        // PORTED_RVA: 0x8944dc0
        public override void AddListener()
        {
            _member.TagChanged += OnTagChanged;
        }

        // PORTED_RVA: 0x8944eb4
        public override void RemoveListener()
        {
            _member.TagChanged -= OnTagChanged;
        }

        // PORTED_RVA: 0x8944fa8
        private void OnTagChanged(IClanMember clanmember, string oldname, string newname, long oldindex, long newindex)
        {
            OnChanged(newname, newindex);
        }
    }
}
