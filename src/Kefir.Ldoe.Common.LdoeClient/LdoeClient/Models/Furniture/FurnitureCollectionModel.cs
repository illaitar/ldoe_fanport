// PORTED_CLASS: LdoeClient.Models.Furniture.FurnitureCollectionModel
using System.Collections.Generic;
using System.Linq;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;
using Models.Model.FurnitureItem;
using Models.Model.Int;

namespace LdoeClient.Models.Furniture
{
    public class FurnitureCollectionModel : IFurnitureCollectionModel
    {
        private readonly IFurniture _furniture;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IFurnitureDescription> _furnitureDescriptions;

        // PORTED_RVA: 0x89a3438
        // PORTED_RVA: 0x89a34d4
        public event FurnitureAddedHandler FurnitureAdded;

        // PORTED_RVA: 0x89a3734
        // PORTED_RVA: 0x89a43b4
        // PORTED_RVA: 0x89a441c
        // PORTED_RVA: 0x89a4424
        public IEnumerable<IFurnitureDescription> Furnitures => _furniture.Select(item => item.Description);

        // PORTED_RVA: 0x89a3570
        public FurnitureCollectionModel(
            IFurniture furniture,
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IFurnitureDescription> furnitureDescriptions)
        {
            _furniture = furniture;
            _furnitureDescriptions = furnitureDescriptions;
        }

        // PORTED_RVA: 0x89a35b4
        public int GetAmount(IFurnitureDescription furniture)
        {
            _furniture.TryGetAmount(furniture, out int amount);
            return amount;
        }

        // PORTED_RVA: 0x89a3678
        public bool TryGetAmount(IFurnitureDescription furniture, out int amount)
        {
            return _furniture.TryGetAmount(furniture, out amount);
        }

        // PORTED_RVA: 0x89a3830
        public void AddListeners()
        {
            foreach (var item in _furniture)
            {
                AttachFurnitureItem(item);
            }
            _furniture.ItemAdded += OnFurnitureItemAdded;
        }

        // PORTED_RVA: 0x89a3c8c
        public void RemoveListeners()
        {
            foreach (var item in _furniture)
            {
                DetachFurnitureItem(item);
            }
            _furniture.ItemAdded -= OnFurnitureItemAdded;
        }

        // PORTED_RVA: 0x89a40f0
        private void OnFurnitureItemAdded(IFurniture model, IFurnitureItem item)
        {
            CallFurnitureAdded(item.Description, item.Value);
            AttachFurnitureItem(item);
        }

        // PORTED_RVA: 0x89a3b9c
        private void AttachFurnitureItem(IFurnitureItem item)
        {
            item.ValueChanged += OnItemValueChanged;
        }

        // PORTED_RVA: 0x89a3ffc
        private void DetachFurnitureItem(IFurnitureItem item)
        {
            item.ValueChanged -= OnItemValueChanged;
        }

        // PORTED_RVA: 0x89a424c
        private void OnItemValueChanged(IInt model, int oldValue, int newValue)
        {
            int delta = newValue - oldValue;
            if (delta > 0)
            {
                CallFurnitureAdded(_furnitureDescriptions[model.Id], delta);
            }
        }

        // PORTED_RVA: 0x89a4230
        private void CallFurnitureAdded(IFurnitureDescription description, int amount)
        {
            FurnitureAdded?.Invoke(description, amount);
        }
    }
}
