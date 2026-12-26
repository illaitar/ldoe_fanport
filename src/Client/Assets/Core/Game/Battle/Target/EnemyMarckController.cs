// PORTED_CLASS: Assets.Core.Game.Battle.Target.EnemyMarckController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class EnemyMarckController : global::Assets.Core.Game.Battle.Target.MarckController, global::Assets.Core.Game.Battle.Target.IEnemyTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private global::Assets.Core.Game.Battle.Character.CharacterController _controller;
        private global::Assets.Core.Models.Avatar.View.AvatarViewDescription _avatarView;
        private global::Assets.Core.Models.State.IState _playerCharacterAuto;

        // PORTED_RVA: 0x4a73074
        // PORTED_RVA: 0x4a73124
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a731d4
        public bool IsInitialized
        {
            get => Inited;
        }

        // PORTED_RVA: 0x4a731dc
        public global::UnityEngine.Collider Collider
        {
            get => Container.ColliderUse;
        }

        // PORTED_RVA: 0x4a7356c
        public float Radius
        {
            get
            {
                if (_controller.CharacterContainer.CharacterMove == null)
                {
                    return 0.3f;
                }
                return _controller.CharacterContainer.CharacterMove.radius;
            }
        }

        // PORTED_RVA: 0x4a73590
        public string ControllerTag
        {
            get => _avatarView.AttackControllerTag;
        }

        // PORTED_RVA: 0x4a735a8
        public global::UnityEngine.Transform Transform
        {
            get => _controller.GetUseTransform();
        }

        // PORTED_RVA: 0x4a735c8
        public global::Assets.Core.Models.Characters.CharacterModel CharacterModel
        {
            get => _characterModel;
        }

        // PORTED_RVA: 0x4a7365c
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => _characterModel;
        }

        // PORTED_RVA: 0x4a731f4
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            _context = context;
            _controller = controller;
            _characterModel = _controller.Model;
            _avatarView = _context.References.AvatarsView[_characterModel.AvatarDescription.Id];
            _playerCharacterAuto = _context.Player.Character.States["auto"];
            Init();
        }

        // PORTED_RVA: 0x4a733a0
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (_characterModel.IsDead || !CheckAttitude())
            {
                return false;
            }
            return _characterModel.CheckToAttack(_context, _context.Player.Character);
        }

        // PORTED_RVA: 0x4a73408
        private bool CheckAttitude()
        {
            if (!_playerCharacterAuto.Activated && _controller.Model.Attitude != global::Assets.Core.Models.Characters.Attitude.Friendly)
            {
                return true;
            }
            return _playerCharacterAuto.Activated && _controller.Model.Attitude == global::Assets.Core.Models.Characters.Attitude.Aggressive;
        }

        // PORTED_RVA: 0x4a735d0
        public override void Dispose()
        {
            base.Dispose();
            if (OnDestroyObject != null)
            {
                OnDestroyObject(this);
            }
        }

        // PORTED_RVA: 0x4a73664
        public EnemyMarckController()
        {
        }
    }
}
