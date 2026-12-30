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
            global::I2.Loc.LocalizationManager.UpdateSources();
            if (_manager.References.LocalizationPatches.Count >= 1 &&
                global::I2.Loc.LocalizationManager.Sources.Count >= 1)
            {
                global::I2.Loc.LocalizationManager.Sources[0].Import_CSV(
                    string.Empty,
                    _manager.References.LocalizationPatches,
                    global::I2.Loc.eSpreadsheetUpdateMode.Merge);
                _manager.References.LocalizationPatches.Clear();
            }

            PruneUnusedLocalizationLanguages();
            CallCompleted();
        }

        private static void PruneUnusedLocalizationLanguages()
        {
            var sources = global::I2.Loc.LocalizationManager.Sources;
            if (sources == null || sources.Count == 0)
            {
                return;
            }
            string currentLang = global::I2.Loc.LocalizationManager.CurrentLanguage ?? string.Empty;
            for (int s = 0; s < sources.Count; s++)
            {
                var source = sources[s];
                if (source == null || source.mLanguages == null || source.mTerms == null)
                {
                    continue;
                }
                int langCount = source.mLanguages.Count;
                if (langCount <= 3)
                {
                    continue;
                }
                bool[] keep = new bool[langCount];
                for (int i = 0; i < langCount; i++)
                {
                    string name = source.mLanguages[i]?.Name ?? string.Empty;
                    if (string.Equals(name, currentLang, global::System.StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "English", global::System.StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "Russian", global::System.StringComparison.OrdinalIgnoreCase))
                    {
                        keep[i] = true;
                    }
                }
                var terms = source.mTerms;
                for (int t = 0; t < terms.Count; t++)
                {
                    var term = terms[t];
                    if (term == null)
                    {
                        continue;
                    }
                    string[] langs = term.Languages;
                    if (langs != null)
                    {
                        int n = global::System.Math.Min(langs.Length, langCount);
                        for (int i = 0; i < n; i++)
                        {
                            if (!keep[i])
                            {
                                langs[i] = null;
                            }
                        }
                    }
                }
            }
        }
    }
}
