// PORTED_CLASS: LdoeClient.Utils.Selection`1
namespace LdoeClient.Utils
{
    public class Selection<T>
    {
        private T _item;

        // PORTED_RVA: 0x7a81758
        // PORTED_RVA: 0x7a81808
        public event SelectedHandler<T> Selected;

        public T Item
        {
            // PORTED_RVA: 0x7a818b8
            get => _item;
            // PORTED_RVA: 0x7a818c4
            set
            {
                T oldItem = _item;
                _item = value;
                CallSelected(oldItem);
            }
        }

        // PORTED_RVA: 0x7a81934
        private void CallSelected(T oldItem)
        {
            Selected?.Invoke(this, oldItem, _item);
        }

        // PORTED_RVA: 0x7a81964
        public Selection()
        {
        }
    }
}
