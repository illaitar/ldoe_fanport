using global::Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration
{
    public class CorrectionDescription : global::Assets.Core.Models.Description.Description
    {
        public global::System.Collections.Generic.List<string> TransactionsIds { get; }
        public string ItemId { get; }

        public CorrectionDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(null, descrNode)
        {
            TransactionsIds = descrNode.GetStringList("transactions");
            ItemId = descrNode.GetString("item_id", "");
        }
    }
}
