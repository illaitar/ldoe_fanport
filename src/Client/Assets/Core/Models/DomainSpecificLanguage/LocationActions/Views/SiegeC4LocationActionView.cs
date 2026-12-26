// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SiegeC4LocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Location;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class SiegeC4LocationActionView : LocationActionView<SiegeC4LocationAction, SiegeC4LocationActionViewDescription>
    {
        private readonly C4PlantedController _c4;
        private readonly CharacterController _character;
        private IAreaTelegraph _telegraph;

        // PORTED_RVA: 0x464ad18
        public SiegeC4LocationActionView(GameManager manager, BattleController battleController, SiegeC4LocationAction action) : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Owner];
            _c4 = manager.CacheManager.Take<C4PlantedController>(CacheType.Object, ViewDescription.C4PoolId);
            BuilderStructureControllerBase buildingController = battleController.BuilderController.GetBuildingController(action.Building, action.Building.X, action.Building.Y);
            _c4.Init(manager, action.Position, buildingController.Container.RotatorController.CurrentAngle, _character.CharacterContainer.Transfrom.eulerAngles);
            action.OnBeforeHit += OnBeforeHit;
            if (ViewDescription.ShowTelegraph)
            {
                InitTelegraph();
            }
        }

        // PORTED_RVA: 0x464b0d4
        private void InitTelegraph()
        {
            LocationGroundType groundType = Manager.References.LocationsView[BattleController.BattleContext.LocationModel.Description.Id].GroundType;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(
                BattleController.BattleContext,
                Action.Position,
                Vector3.zero,
                Action.ExplosionDelay,
                Action.GetDamageRadius(),
                360f,
                null,
                groundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null);
        }

        // PORTED_RVA: 0x464b348
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x464b404
        private void OnBeforeHit(bool willDestroyed)
        {
            if (willDestroyed)
            {
                BuilderStructureControllerBase buildingController = BattleController.BuilderController.GetBuildingController(Action.Building, Action.Building.X, Action.Building.Y);
                if (_character.UseTargetChecker.CurrentTarget != null && _character.UseTargetChecker.CurrentTarget.LocationObject == buildingController.Building)
                {
                    _character.UseTargetChecker.DestroyObject(_character.UseTargetChecker.CurrentTarget);
                }
                if (buildingController != null)
                {
                    SfxDissolveController.Create(Manager.LoadManager, buildingController.Container.SfxDestroyId, buildingController.Container.RotatorController.Transform, true);
                }
                StructureView structureView = BattleController.BuilderController.GetBuildingStructureView(Action.Building);
                if (structureView.DestroySound.Count > 0)
                {
                    Manager.SoundManager.PlaySound(structureView.DestroySound[Random.Range(0, structureView.DestroySound.Count)]);
                }
            }
            _c4.Play();
        }

        // PORTED_RVA: 0x464b750
        protected override void OnActionComplete(ILocationAction action)
        {
            TryReleaseTelegraph();
        }

        // PORTED_RVA: 0x464b754
        protected override void OnDispose()
        {
            Action.OnBeforeHit -= OnBeforeHit;
            TryReleaseTelegraph();
            _c4.Dispose();
        }
    }
}
