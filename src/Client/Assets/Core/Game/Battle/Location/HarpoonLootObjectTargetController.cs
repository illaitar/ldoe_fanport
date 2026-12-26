// PORTED_CLASS: Assets.Core.Game.Battle.Location.HarpoonLootObjectTargetController
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    internal class HarpoonLootObjectTargetController : HarpoonTargetController
    {
        [SerializeField]
        private LocationChestController _lootObject;
        [SerializeField]
        private StateElementBase _state;

        // PORTED_RVA: 0x4abb2e4
        private void Start()
        {
            if (_state != null && _lootObject != null)
            {
                _state.State = _lootObject.LootModel.UnlockModel.IsUnlocked ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4abb3bc
        public override void PullOut(Vector3 pullDirection, Vector3 position)
        {
            if (!_ignorePullOut)
            {
                Unlock();
                base.PullOut(pullDirection, position);
            }
        }

        // PORTED_RVA: 0x4abb428
        private void Unlock()
        {
            if (!(_lootObject == null))
            {
                BattleController battleController = GameManager.Instance.GameSceneManager.CurrentScene.SceneController as BattleController;
                Arguments arguments = new Arguments();
                arguments.AddEntity("loot", _lootObject.LootEntity);
                arguments.AddEntity("player", battleController.BattleContext.Player);
                arguments.AddEntity("location", battleController.BattleContext.LocationModel);
                _lootObject.LootModel.UnlockModel.Unlock(battleController.BattleContext.LocationModel, arguments);
            }
        }

        // PORTED_RVA: 0x4abb620
        public HarpoonLootObjectTargetController()
        {
        }
    }
}
