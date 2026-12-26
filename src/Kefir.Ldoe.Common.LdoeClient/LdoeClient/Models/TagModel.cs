// PORTED_CLASS: LdoeClient.Models.TagModel
using Models.Model.Tag;

namespace LdoeClient.Models
{
    public class TagModel : BaseTagModel
    {
        private readonly ITagModel _model;

        // PORTED_RVA: 0x894bb8c
        public override ITagDescription Description => _model.Description;

        // PORTED_RVA: 0x894b850
        public TagModel(ITagModel model)
        {
            _model = model;
            _name = _model.Name;
            _index = _model.Index;
        }

        // PORTED_RVA: 0x894b998
        private void OnTagChanged(ITagModel model, string name, long index)
        {
            OnChanged(name, index);
        }

        // PORTED_RVA: 0x894b9a8
        public override void AddListener()
        {
            _model.TagChanged += OnTagChanged;
        }

        // PORTED_RVA: 0x894ba98
        public override void RemoveListener()
        {
            _model.TagChanged -= OnTagChanged;
        }
    }
}
