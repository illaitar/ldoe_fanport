// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.CharacterMapRadiusComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class CharacterMapRadiusComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.MapRadiusComponentController
    {
        private global::Assets.Core.Game.Battle.Character.CharacterController _characterController;

        // PORTED_RVA: 0x4b09470
        public CharacterMapRadiusComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.MapRadiusComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _characterController = ((global::Assets.Core.Game.Battle.Character.CharacterContainer)container).GetComponent<global::Assets.Core.Game.Battle.Character.CharacterController>();
        }

        // PORTED_RVA: 0x4b09578
        protected override void OnInit()
        {
            base.OnInit();
            _characterController.OnDead += OnDead;
        }

        // PORTED_RVA: 0x4b09614
        protected override bool Check()
        {
            if (_characterController.IsDead)
            {
                return false;
            }
            return base.Check();
        }

        // PORTED_RVA: 0x4b0963c
        private void OnDead(global::Assets.Core.Game.Battle.Character.CharacterController obj)
        {
            UpdateMinimapIconVisible();
        }

        // PORTED_RVA: 0x4b09644
        protected override void OnDispose()
        {
            if (_characterController != null)
            {
                _characterController.OnDead -= OnDead;
            }
            base.OnDispose();
        }
    }
}
