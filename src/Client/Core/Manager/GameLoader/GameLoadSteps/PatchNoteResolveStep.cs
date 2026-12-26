namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class PatchNoteResolveStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "patch_notes_resolve";
        public override string StepDescription => "Проверяем наличие патч ноутов и отображаем их, если есть";

        public PatchNoteResolveStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _context.HostConnectionDelay = 0.1f;
            global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo connectionInfo = _context.ConnectionInfo;
            _manager.AdsManager.SetEnable(connectionInfo.AdsEnabled);
            _manager.AnalyticsManager.SetEnableStatistics(connectionInfo.EnableStatistcs);

            int savedVersion = global::Utils.LdoePlayerPrefs.GetInt("patch_note", 0);
            int currentVersion = _manager.Version.GetValue();
            if (savedVersion == 0
                || (currentVersion <= savedVersion && !connectionInfo.ShowPatchNoteForce)
                || !connectionInfo.ShowPatchNote)
            {
                CallCompleted();
            }
            else
            {
                if (_manager.ConnectionInfo.PatchNoteUrl == string.Empty)
                {
                    CallCompleted();
                    return;
                }

                LoadAndOpenPatchNotes(_manager.ConnectionInfo.PatchNoteUrl);
            }

            global::Utils.LdoePlayerPrefs.SetInt("patch_note", _manager.Version.GetValue());
        }

        private async void LoadAndOpenPatchNotes(string patchNoteUrl)
        {
            global::System.ValueTuple<bool, global::System.Collections.Generic.IDictionary<string, object>> result =
                await global::Assets.Core.Manager.PatchNotes.PatchNotesLoader.TryGetPatchNotesParams(patchNoteUrl);
            if (result.Item1)
            {
                result.Item2["need_to_translate"] = false;
                result.Item2["is_shown_dev_blog_button"] = true;
                await _manager.ModalDialogsManager.ShowUiToolkitDialog("patch_notes_dialog", result.Item2).GetResult<object>();
                _context.HostConnectionDelay = 2f;
            }

            CallCompleted();
        }
    }
}
