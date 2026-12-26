namespace Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420
{
    public class StateMachineContext : global::Unity.SB2420Texas.FSM.BaseStateMachineContext
    {
        private readonly global::Assets.Core.Manager.GameManager _gameManager;

        public StateMachineContext(global::Unity.SB2420Texas.FSM.IErrorsManager errorsManager, global::Assets.Core.Manager.GameManager gameManager)
            : base(errorsManager)
        {
            _gameManager = gameManager;
        }

        public override global::Unity.SB2420Texas.FSM.SB2420PlatformEnum GetPlatform()
        {
            return global::Unity.SB2420Texas.FSM.SB2420PlatformEnum.Google;
        }

        public override global::Unity.SB2420Texas.FSM.ISB2420Settings GetSettings()
        {
            return new global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings(_gameManager.References.ContentViews);
        }

        public override bool CheckIfEnabled(global::Unity.SB2420Texas.FSM.ISB2420Settings settings)
        {
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings sb2420Settings =
                (global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings)settings;
            string requirementId = sb2420Settings.SB2420TexasEnabledRequirementId;
            if (string.IsNullOrEmpty(requirementId))
            {
                Log("CheckIfDisabled SB2420TexasEnabledRequirementId is empty");
                return true;
            }

            if (_gameManager.References.Requirements.TryGetValue(
                requirementId,
                out global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer.IRequirementContainer requirementContainer))
            {
                return requirementContainer.Requirement.Check(_gameManager.Player, _gameManager.EntityContext.Arguments);
            }

            Log("CheckIfDisabled SB2420TexasEnabledRequirementId does not exist, check requirements.json, id: '" + requirementId + "'");
            return true;
        }

        public bool CheckIfShowWarningDialog()
        {
            return ((global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings)GetSettings()).ShowWarningDialog;
        }

        public override void Log(string text)
        {
        }
    }
}
