// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingItemViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.Recycling.View
{
    public class RecyclingItemViewDescription
    {
        public string RecyclingType
        {
            // PORTED_RVA: 0x50ac2f4
            get;
            // PORTED_RVA: 0x50ac2fc
            private set;
        }
        public int ExperienceIncrement
        {
            // PORTED_RVA: 0x50ac304
            get;
            // PORTED_RVA: 0x50ac30c
            private set;
        }
        public global::System.Collections.Generic.List<string> ProbabilityAmountIds
        {
            // PORTED_RVA: 0x50ac314
            get;
            // PORTED_RVA: 0x50ac31c
            private set;
        }
        public global::System.Collections.Generic.List<string> AttemptsCountsIds
        {
            // PORTED_RVA: 0x50ac324
            get;
            // PORTED_RVA: 0x50ac32c
            private set;
        }

        // PORTED_RVA: 0x50ac334
        public RecyclingItemViewDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            RecyclingType = global::Extensions.RawNodeExtension.GetString(node, "recycling_type", string.Empty);
            ExperienceIncrement = global::Extensions.RawNodeExtension.GetInt(node, "experience_increment", 0);
            ProbabilityAmountIds = global::Extensions.RawNodeExtension.GetStringList(node, "probabilities");
            AttemptsCountsIds = global::Extensions.RawNodeExtension.GetStringList(node, "attempts_counts");
        }
    }
}
