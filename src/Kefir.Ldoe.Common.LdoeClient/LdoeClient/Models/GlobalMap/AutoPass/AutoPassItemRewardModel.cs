// PORTED_CLASS: LdoeClient.Models.GlobalMap.AutoPass.AutoPassItemRewardModel
using Models.Model.InventoryItem;

namespace LdoeClient.Models.GlobalMap.AutoPass
{
    public class AutoPassItemRewardModel : IAutoPassItemRewardModel
    {
        private bool _selected;

        // PORTED_RVA: 0x899ee50
        // PORTED_RVA: 0x899ef00
        public event ModelChangedHandler<IAutoPassItemRewardModel, bool> SelectedChanged;

        // PORTED_RVA: 0x899eff4
        // PORTED_RVA: 0x899effc
        public bool Selected
        {
            get => _selected;
            set
            {
                if (_selected != value)
                {
                    _selected = value;
                    SelectedChanged?.Invoke(this, !value, value);
                }
            }
        }

        // PORTED_RVA: 0x899f040
        public int Count { get; }

        // PORTED_RVA: 0x899f048
        public IInventoryItemDescription Item { get; }

        // PORTED_RVA: 0x899efb0
        public AutoPassItemRewardModel(int count, IInventoryItemDescription item)
        {
            Item = item;
            Count = count;
            _selected = true;
        }
    }
}
