// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class RewardChestViewDescription
    {
        public string Id
        {
            // PORTED_RVA: 0x50b0c6c
            get;
            // PORTED_RVA: 0x50b0c74
            private set;
        }
        public string RequirementId
        {
            // PORTED_RVA: 0x50b0c7c
            get;
            // PORTED_RVA: 0x50b0c84
            private set;
        }
        public string LocationResourceId
        {
            // PORTED_RVA: 0x50b0c8c
            get;
            // PORTED_RVA: 0x50b0c94
            private set;
        }
        public string ActionId
        {
            // PORTED_RVA: 0x50b0c9c
            get;
            // PORTED_RVA: 0x50b0ca4
            private set;
        }

        // PORTED_RVA: 0x50b0b4c
        public RewardChestViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Id = id;
            RequirementId = global::Extensions.RawNodeExtension.GetString(descrNode, "requirement_id", string.Empty);
            LocationResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "location_resource_id", string.Empty);
            ActionId = global::Extensions.RawNodeExtension.GetString(descrNode, "action_id", string.Empty);
        }
    }
}
