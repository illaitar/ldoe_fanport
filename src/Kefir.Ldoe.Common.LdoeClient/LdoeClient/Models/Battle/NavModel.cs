// PORTED_CLASS: LdoeClient.Models.Battle.NavModel
using LdoeClient.Models.Fields;

namespace LdoeClient.Models.Battle
{
    public class NavModel : FieldsModel, INavModel
    {
        private readonly IIntField _cellField;
        private readonly IByteField _nodeField;

        // PORTED_RVA: 0x8a15758
        public IIntField CellField => _cellField;

        // PORTED_RVA: 0x8a15760
        public byte Node => _nodeField.Value;

        // PORTED_RVA: 0x8a15618
        public NavModel(IIntField cellField, IByteField nodeField)
        {
            _cellField = cellField;
            _nodeField = nodeField;
            _cellField.AddListener();
            _nodeField.AddListener();
        }

        // PORTED_RVA: 0x8a15804
        public void Dispose()
        {
            _cellField.RemoveListener();
            _nodeField.RemoveListener();
        }
    }
}
