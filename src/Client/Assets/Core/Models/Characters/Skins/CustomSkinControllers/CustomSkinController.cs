// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.CustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public abstract class CustomSkinController
    {
        protected CharacterController _character;
        protected BattleController _battleController;
        protected GameManager _manager;
        private bool _inited;

        // PORTED_RVA: 0x5e58620
        // PORTED_RVA: 0x5e58628
        public CharacterSkin Skin { get; private set; }

        // PORTED_RVA: 0x5e56e48
        protected CustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e56dc4
        public virtual void Init(GameManager manager, BattleController battleController, CharacterController character, CharacterSkin skin)
        {
            if (_inited)
            {
                return;
            }

            _inited = true;
            _manager = manager;
            _battleController = battleController;
            _character = character;
            Skin = skin;
            OnInit();
        }

        protected abstract void OnInit();

        protected abstract void OnDispose();

        // PORTED_RVA: 0x5e58630
        public virtual void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5e58634
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            OnDispose();
            Skin = null;
            _character = null;
            _battleController = null;
            _manager = null;
        }
    }
}
