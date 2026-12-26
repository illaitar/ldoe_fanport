using global::Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration
{
    public class ServerResourcesMigrationDescription : global::Assets.Core.Models.Description.Description
    {
        public global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription> AbonementsCorrectionDescriptions { get; } =
            new global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription>();

        public global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription> CumulativeBoxesCorrectionDescriptions { get; } =
            new global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription>();

        public global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription> DeferredSetsCorrectionDescriptions { get; } =
            new global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription>();

        public ServerResourcesMigrationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FillCorrections(descrNode.GetNodeList("abonements_corrections"), AbonementsCorrectionDescriptions);
            FillCorrections(descrNode.GetNodeList("cumulative_boxes_corrections"), CumulativeBoxesCorrectionDescriptions);
            FillCorrections(descrNode.GetNodeList("deferred_sets_corrections"), DeferredSetsCorrectionDescriptions);
        }

        private void FillCorrections(
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> rawCorrections,
            global::System.Collections.Generic.List<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription> corrections)
        {
            foreach (global::System.Collections.Generic.IDictionary<string, object> rawCorrection in rawCorrections)
            {
                corrections.Add(new global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription(rawCorrection));
            }
        }
    }
}
