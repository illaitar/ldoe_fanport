// PORTED_CLASS: Assets.Core.Models.Builder.Building.ContainerFurnitureBuildingDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Unlock;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ContainerFurnitureBuildingDescription : FurnitureBuildingDescription, IContainerFurnitureBuildingDescription, IFurnitureBuildingDescription, IBuildingDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5ee904c
        public string Inventory { get; private set; }

        // PORTED_RVA: 0x5ee9064
        public string DefaultColorId { get; private set; }

        // PORTED_RVA: 0x5ee907c
        public Dictionary<string, IPrice> PaintPrices { get; private set; }

        // PORTED_RVA: 0x5ee9094
        public IList<LockDescriptionBase> LockDescriptions { get; }

        // PORTED_RVA: 0x5ee909c
        public string InventoriesGetterId { get; }

        // PORTED_RVA: 0x5ee90a4
        public ContainerFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventory = descrNode.GetString("inventory", string.Empty);
            DefaultColorId = descrNode.GetString("default_color", string.Empty);
            PaintPrices = new Dictionary<string, IPrice>();
            IDictionary<string, object> paintPricesNode = descrNode.TryGetNode("paint_prices");
            foreach (KeyValuePair<string, object> pair in paintPricesNode)
            {
                PaintPrices[pair.Key] = BuildTypedDescription<IPrice>((IDictionary<string, object>)pair.Value);
            }

            LockDescriptions = new List<LockDescriptionBase>();
            IList<IDictionary<string, object>> lockNodes = descrNode.GetNodeList("lock_descriptions");
            foreach (IDictionary<string, object> lockNode in lockNodes)
            {
                LockDescriptions.Add(FactoryManager.Factory.Build<LockDescriptionBase>(lockNode.GetString("type", string.Empty), lockNode));
            }

            _ = LockDescriptions.Count;
            InventoriesGetterId = descrNode.GetString("inventories_getter_id", "inventories_for_home_collections");
        }
    }
}
