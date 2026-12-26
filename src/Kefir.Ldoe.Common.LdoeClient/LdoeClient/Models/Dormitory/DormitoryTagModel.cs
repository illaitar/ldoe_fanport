// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryTagModel
using Models.Model.DormitoryMember;
using Models.Model.Tag;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryTagModel : BaseTagModel
    {
        private readonly IDormitoryMember _member;
        private readonly ITagDescription _description;

        // PORTED_RVA: 0x89bc35c
        public override ITagDescription Description => _description;

        // PORTED_RVA: 0x89b8130
        public DormitoryTagModel(IDormitoryMember member, ITagDescription description)
        {
            _member = member;
            _description = description;
            _name = _member.TagName;
            _index = _member.TagIndex;
        }

        // PORTED_RVA: 0x89bc164
        public override void AddListener()
        {
            _member.TagChanged += OnTagChanged;
        }

        // PORTED_RVA: 0x89bc258
        public override void RemoveListener()
        {
            _member.TagChanged -= OnTagChanged;
        }

        // PORTED_RVA: 0x89bc34c
        private void OnTagChanged(IDormitoryMember dormitoryMember, string oldName, string newName, long oldIndex, long newIndex)
        {
            OnChanged(newName, newIndex);
        }
    }
}
