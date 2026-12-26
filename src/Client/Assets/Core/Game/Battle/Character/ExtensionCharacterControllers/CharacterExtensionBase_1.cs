// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public abstract class CharacterExtensionBase<TDescription> : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.ICharacterExtension, global::Common.ReactCore.IController, global::Client.Models.Common.IUpdated
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Game.Battle.Character.CharacterController _controller;
        protected readonly global::Assets.Core.Game.Battle.BattleController _battleController;
        protected readonly TDescription _description;

        // PORTED_RVA: 0x813e080
        protected CharacterExtensionBase(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, TDescription description)
        {
            _manager = manager;
            _controller = controller;
            _description = description;
            _battleController = battleController;
        }

        // PORTED_RVA: 0x813e0f4
        public void Update(double deltaTime)
        {
            if (_inited)
            {
                OnUpdate(deltaTime);
            }
        }

        // PORTED_RVA: 0x62ab0a0
        protected T FindContainerWithId<T>(string id) where T : global::Assets.Core.Models.Identified.IIdentified
        {
            T[] components = _controller.GetComponentsInChildren<T>(true);
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i].Id == id)
                {
                    return components[i];
                }
            }

            return default;
        }

        protected abstract void OnUpdate(double deltaTime);
    }
}
