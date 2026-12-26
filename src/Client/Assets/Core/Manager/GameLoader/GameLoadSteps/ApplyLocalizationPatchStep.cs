namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class ApplyLocalizationPatchStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "apply_localization_patch";
        public override string StepDescription => "Инициализируем окно с сообщением о потере соединения";

        public ApplyLocalizationPatchStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (_manager.References.LocalizationPatches.Count >= 1 &&
                global::I2.Loc.LocalizationManager.Sources.Count >= 1)
            {
                global::I2.Loc.LocalizationManager.Sources[0].Import_CSV(
                    string.Empty,
                    _manager.References.LocalizationPatches,
                    global::I2.Loc.eSpreadsheetUpdateMode.Merge);
            }

            CallCompleted();
        }
    }
}
