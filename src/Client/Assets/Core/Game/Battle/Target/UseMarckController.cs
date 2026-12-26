// PORTED_CLASS: Assets.Core.Game.Battle.Target.UseMarckController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class UseMarckController : global::Assets.Core.Game.Battle.Target.MarckController, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private global::Assets.Core.Game.Battle.Character.CharacterController _controller;
        private global::Assets.Core.Models.Avatar.View.AvatarViewDescription _avatarView;

        // PORTED_RVA: 0x4a76e14
        // PORTED_RVA: 0x4a76ec4
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a76f74
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => _characterModel;
        }

        // PORTED_RVA: 0x4a76f7c
        public global::Assets.Core.Game.Battle.Character.CharacterController Controller
        {
            get => _controller;
        }

        // PORTED_RVA: 0x4a7708c
        public float Radius
        {
            get => _controller.GetUseRadius();
        }

        // PORTED_RVA: 0x4a770a4
        public string ControllerTag
        {
            get => _characterModel.IsDead ? _avatarView.DeathControllerTag : _avatarView.UseControllerTag;
        }

        // PORTED_RVA: 0x4a770f0
        public global::UnityEngine.Transform Transform
        {
            get => _controller.GetUseTransform();
        }

        // PORTED_RVA: 0x4a77110
        public global::Assets.Core.Models.Characters.CharacterModel CharacterModel
        {
            get => _characterModel;
        }

        // PORTED_RVA: 0x4a77118
        // PORTED_RVA: 0x4a77120
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4a77128
        public global::UnityEngine.Collider Collider
        {
            get => Container.ColliderUse;
        }

        // PORTED_RVA: 0x4a76f84
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            _context = context;
            _controller = controller;
            _characterModel = _controller.Model;
            _avatarView = _context.References.AvatarsView[_characterModel.AvatarDescription.Id];
            Init();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4a77068
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _characterModel.CheckToSelect(_context, _characterModel);
        }

        // PORTED_RVA: 0x4a77140
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            if (OnDestroyObject != null)
            {
                OnDestroyObject(this);
            }
        }

        // PORTED_RVA: 0x4a771a4
        public UseMarckController()
        {
        }
    }
}
