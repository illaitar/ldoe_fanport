// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.NotifyCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class NotifyCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private global::Assets.Core.Game.Battle.Character.Npc.NpcNotifyController _notify;

        // PORTED_RVA: 0x4bd3f74
        public NotifyCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd3fec
        protected override void OnActivate()
        {
            _notify = new global::Assets.Core.Game.Battle.Character.Npc.NpcNotifyController();
            _notify.Init(_manager, _battleController, _controller);
            _controller.OnDead += CallOnDead;
        }

        // PORTED_RVA: 0x4bd40cc
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd40d0
        private void CallOnDead(global::Assets.Core.Game.Battle.Character.CharacterController obj)
        {
            ClearNotify();
        }

        // PORTED_RVA: 0x4bd40d4
        private void ClearNotify()
        {
            _notify?.Dispose();
            _notify = null;
        }

        // PORTED_RVA: 0x4bd40fc
        protected override void OnDeactivate()
        {
            _controller.OnDead -= CallOnDead;
            ClearNotify();
        }
    }
}
