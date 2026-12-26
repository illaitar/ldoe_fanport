// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.C4ExplosiveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class C4ExplosiveLocationActionView : LocationActionView<C4ExplosiveLocationAction, C4ExplosiveLocationActionViewDescription>
    {
        private readonly C4PlantedController _c4;

        // PORTED_RVA: 0x45f2404
        public C4ExplosiveLocationActionView(GameManager manager, BattleController battleController, C4ExplosiveLocationAction action)
            : base(manager, battleController, action)
        {
            CharacterController ownerController = battleController.Characters[action.Owner];
            _c4 = Manager.CacheManager.Take<C4PlantedController>(CacheType.Object, ViewDescription.C4PoolId);
            _c4.Init(manager, action.Position, action.Rotation, ownerController.CharacterContainer.Transfrom.eulerAngles);
            Action.OnBeforeHit += OnBeforeHit;
        }

        // PORTED_RVA: 0x45f263c
        private void OnBeforeHit(bool willDestroyed)
        {
            if (willDestroyed && !string.IsNullOrEmpty(ViewDescription.DestroySound))
            {
                Manager.SoundManager.PlaySound(ViewDescription.DestroySound);
            }

            _c4.Play();
        }

        // PORTED_RVA: 0x45f26c8
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45f26cc
        protected override void OnDispose()
        {
            Action.OnBeforeHit -= OnBeforeHit;
            _c4.Dispose();
        }
    }
}
