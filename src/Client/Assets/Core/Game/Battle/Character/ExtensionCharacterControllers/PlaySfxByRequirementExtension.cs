// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.PlaySfxByRequirementExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class PlaySfxByRequirementExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.RequirementExtension
    {
        private readonly global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.PlaySfxByRequirementExtensionContainer _container;
        private bool _isSfxPlaying;

        // PORTED_RVA: 0x4bd4900
        public PlaySfxByRequirementExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.RequirementExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _container = FindContainerWithId<global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.PlaySfxByRequirementExtensionContainer>(_description.ComponentOnPrefabId);
        }

        // PORTED_RVA: 0x4bd49a0
        protected override void UpdateState(bool immediate)
        {
            if (_container == null)
            {
                return;
            }

            bool check = _description.Requirement.Check(_controller.Model, _manager.EntityContext.Arguments);
            if (_isSfxPlaying == check)
            {
                return;
            }

            _isSfxPlaying = check;
            if (check)
            {
                _container.Sfx.Play();
            }
            else
            {
                _container.Sfx.Stop();
            }
        }
    }
}
