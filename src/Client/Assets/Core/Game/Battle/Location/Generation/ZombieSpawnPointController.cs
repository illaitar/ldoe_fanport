// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.ZombieSpawnPointController
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class ZombieSpawnPointController : global::Assets.Core.Game.Battle.Location.QuestDecorControllerBase
    {
        private global::Assets.Core.Game.Battle.Location.Generation.ZombieSpawnPointContainer _container;
        // PORTED_RVA: 0x4ae22dc
        private static readonly int BurnId = Animator.StringToHash("Burn");
        private string _lockUseTrigger;

        // PORTED_RVA: 0x4ae2010
        public override string ContentId => View.Id;

        // PORTED_RVA: 0x4ae2028
        public override string ControllerTag => "zombie_spawn_point";

        // PORTED_RVA: 0x4ae2068
        public override float Radius => 2f;

        // PORTED_RVA: 0x4ae2070
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _container = (ZombieSpawnPointContainer)Container;
            base.Init(manager, battleController, location, view);
            _lockUseTrigger = GameManager.References.ContentViews[View.Id].ParamsNode.GetString("lock_use_trigger", "");
        }

        // PORTED_RVA: 0x4ae21f8
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return base.CheckUse(model) && !LocationModel.CheckTrigger(_lockUseTrigger);
        }

        // PORTED_RVA: 0x4ae223c
        protected override void OnLocationTriggerChanged(bool state)
        {
            if (state)
            {
                StopSound();
                _container.SpawnAnimator.SetTrigger(BurnId);
            }
        }

        // PORTED_RVA: 0x4ae22d4
        public ZombieSpawnPointController()
        {
        }
    }
}
