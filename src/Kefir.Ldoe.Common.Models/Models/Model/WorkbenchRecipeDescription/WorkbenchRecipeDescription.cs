// PORTED_CLASS: Models.Model.WorkbenchRecipeDescription.WorkbenchRecipeDescription
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Models.Model.InventoryItem;

namespace Models.Model.WorkbenchRecipeDescription
{
    public class WorkbenchRecipeDescription : Identified, IWorkbenchRecipeDescription, IIdentified
    {
        private readonly IDictionary<IInventoryItemDescription, int> _sourceItems = new Dictionary<IInventoryItemDescription, int>();
        private readonly IInventoryItemDescription _resultItem;
        private readonly int _resultAmount;
        private readonly long _time;

        // PORTED_RVA: 0x8b2edc0
        public IEnumerable<KeyValuePair<IInventoryItemDescription, int>> SourceItems => _sourceItems;

        // PORTED_RVA: 0x8b2edc8
        public IInventoryItemDescription ResultItem => _resultItem;

        // PORTED_RVA: 0x8b2edd0
        public int ResultAmount => _resultAmount;

        // PORTED_RVA: 0x8b2edd8
        public long Time => _time;

        // PORTED_RVA: 0x8b2e310
        public WorkbenchRecipeDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
            ParseItems(reader.GetNode("source_items").AsNodeList(), _sourceItems);
            _resultItem = reader.GetNode("result_item").AsItem<IInventoryItemDescription>("inventory_items");
            _resultAmount = reader.GetNode("result_amount").AsInt();
            _time = reader.GetNode("time").AsLong();
        }

        // PORTED_RVA: 0x8b2e7fc
        private void ParseItems(IList<IDescriptionReader> readers, IDictionary<IInventoryItemDescription, int> dict)
        {
            foreach (IDescriptionReader itemReader in readers)
            {
                IList<IDescriptionReader> pair = itemReader.AsNodeList();
                dict.Add(pair[0].AsItem<IInventoryItemDescription>("inventory_items"), pair[1].AsInt());
            }
        }
    }
}
