// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.FrendlyUseViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class FrendlyUseViewDescription
    {
        public string ActionId
        {
            // PORTED_RVA: 0x50c45fc
            get;
            // PORTED_RVA: 0x50c4604
            private set;
        }

        // PORTED_RVA: 0x50c460c
        public FrendlyUseViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            ActionId = global::Extensions.RawNodeExtension.GetString(descrNode, "use_action_id", string.Empty);
        }
    }
}
