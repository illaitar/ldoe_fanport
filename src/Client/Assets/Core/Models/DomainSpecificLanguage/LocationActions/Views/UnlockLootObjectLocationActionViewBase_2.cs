// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UnlockLootObjectLocationActionViewBase`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.LootObjects.Views;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users.LocationObject;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public abstract class UnlockLootObjectLocationActionViewBase<TAction, TViewDescription> : UseProcessLocationActionView<TAction, TViewDescription>
        where TAction : UnlockLootObjectLocationAction
        where TViewDescription : LocationActionViewDescriptionBase
    {
        protected readonly CharacterController Character;
        private SimpleLockDescription _lockDescription;

        // PORTED_RVA: 0x7cc69b8
        protected UnlockLootObjectLocationActionViewBase(GameManager manager, BattleController battleController, TAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
            Character = BattleController.Characters[Action.Character];
            _lockDescription = (SimpleLockDescription)Action.UnlockModel.GetCurrentLockModel().Description;
        }

        // PORTED_RVA: 0x7cc6c4c
        protected override bool CheckAttachProgress()
        {
            return !Action.UnlockModel.IsUnlocked && GetDuration() > 0.0;
        }

        // PORTED_RVA: 0x7cc6c9c
        protected override void OnStart()
        {
            if (Action.CurrentStatus == LocationActionStatus.Complete)
            {
                return;
            }
            FillViewParams();
            PlayAnimation();
        }

        // PORTED_RVA: 0x7cc6d1c
        protected virtual void FillViewParams()
        {
            LootObjectModel lootModel = (LootObjectModel)Action.Target;
            LootObjectView lootObjectView = Manager.References.LootObjectViews[lootModel.LootDescription.Id];
            if (lootModel.PrefabIndex < lootObjectView.UnlockSounds.Count)
            {
                UnlockSound = lootObjectView.UnlockSounds[lootModel.PrefabIndex];
            }
            LootProgressBarScale = lootObjectView.LootProgressBarScale;
            LootProgressBarOffset = lootObjectView.LootProgressBarOffset;
        }

        // PORTED_RVA: 0x7cc6e88
        protected override double GetDuration()
        {
            return _lockDescription.UnlockDuration.Generate(Manager.Player);
        }

        // PORTED_RVA: 0x7cc6f4c
        protected override IFollowTarget GetProgressFollowTarget()
        {
            LocationChestController lootController = GetLootController();
            return new FollowTransformTarget(lootController.Container.UseTransform, true);
        }

        // PORTED_RVA: 0x7cc6fc8
        protected LocationChestController GetLootController()
        {
            LootObjectModel lootModel = (LootObjectModel)Action.Target;
            LocationControllerObjectsCollection objectsCollection = BattleController.LocationController.ObjectsCollection;
            if (objectsCollection.LocationLoots.ContainsKey(lootModel))
            {
                return objectsCollection.LocationLoots[lootModel];
            }

            return ((LootLocationObjectController)objectsCollection.GetLyingLocationObjectPair(lootModel).Value).LocationChestController;
        }

        // PORTED_RVA: 0x7cc7134
        protected virtual void PlayAnimation()
        {
            Character.CharacterContainer.AnimatorController.UseContainer();
        }

        // PORTED_RVA: 0x7cc7160
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x7cc7178
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.UnlockModel.IsUnlocked)
            {
                OnUnlocked();
            }
            Character.CharacterContainer.AnimatorController.StopActionStance(true);
        }

        protected abstract void OnUnlocked();

        // PORTED_RVA: 0x7cc71dc
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
