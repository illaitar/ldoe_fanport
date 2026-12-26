// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ZombieSpawnPointLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ZombieSpawnPointLocationActionView : UseProcessLocationActionView<ZombieSpawnPointLocationAction, ProcessLocationActionViewDescription>
    {
        private QuestDecorControllerBase _decorTarget;
        private CharacterController _character;

        // PORTED_RVA: 0x4667a68
        public ZombieSpawnPointLocationActionView(GameManager manager, BattleController battleController, ZombieSpawnPointLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4667b54
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x4667b6c
        protected override bool CheckAttachProgress()
        {
            return true;
        }

        // PORTED_RVA: 0x4667b74
        protected override void OnStart()
        {
            _decorTarget = (QuestDecorControllerBase)BattleController.LocationController.ObjectsCollection.LocationDecors[Action.Target];
            _character = BattleController.Characters[Action.Character];
            LootProgressBarScale = ViewDescription.BarScale;
            LootProgressBarOffset = ViewDescription.BarOffset;
            _character.CharacterContainer.AnimatorController.UseContainer();
        }

        // PORTED_RVA: 0x4667d84
        protected override double GetDuration()
        {
            return Action.Description.Duration;
        }

        // PORTED_RVA: 0x4667dd8
        protected override IFollowTarget GetProgressFollowTarget()
        {
            return new FollowTransformTarget(_decorTarget.Transform, true);
        }

        // PORTED_RVA: 0x4667e54
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            _character.CharacterContainer.AnimatorController.StopActionStance(false);
            if (!Action.IsCancelled)
            {
                _decorTarget.Activate();
            }
        }

        // PORTED_RVA: 0x4667f1c
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.OnUpdate -= OnUpdate;
        }
    }
}
