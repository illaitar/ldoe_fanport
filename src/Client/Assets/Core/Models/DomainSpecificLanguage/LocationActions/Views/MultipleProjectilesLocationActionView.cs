// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.MultipleProjectilesLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Assets.Core.Models.LocationActions.Views.ViewDescriptions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Models.Property;
using Assets.Core.Models.ThrowableItems;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class MultipleProjectilesLocationActionView : LocationActionView<MultipleProjectilesLocationAction, MultipleProjectilesLocationActionViewDescription>
    {
        private readonly Dictionary<ThrowableItem, ThrowableItemController> _projectileControllers = new Dictionary<ThrowableItem, ThrowableItemController>();

        // PORTED_RVA: 0x4634b84
        public MultipleProjectilesLocationActionView(GameManager manager, BattleController battleController, MultipleProjectilesLocationAction action)
            : base(manager, battleController, action)
        {
            GenerateProjectileControllers();
            PlayThrowSounds();
            PlayStartSfxs();
            Attach();
        }

        // PORTED_RVA: 0x4634c68
        private void GenerateProjectileControllers()
        {
            foreach (KeyValuePair<ThrowableItem, ValueTuple<Vector3, Vector3>> pair in Action.Projectiles)
            {
                ThrowableItem item = pair.Key;
                Vector3 position = pair.Value.Item1;
                Vector3 velocity = pair.Value.Item2;
                ThrowableItemController controller = Manager.CacheManager.Take<ThrowableItemController>(CacheType.Object, ViewDescription.PoolItemId);
                controller.Init(Manager);
                controller.SetParentPositionRotation(BattleController.LocationController.CachedTransform, position, Quaternion.LookRotation(velocity.normalized));
                controller.InitializePhysicalController(item);
                controller.SetVelocity(velocity, false);
                _projectileControllers.Add(item, controller);
            }
        }

        // PORTED_RVA: 0x46353bc
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
            Action.ProjectileDestroyed += OnProjectileDestroyed;
        }

        // PORTED_RVA: 0x46354bc
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
            Action.ProjectileDestroyed -= OnProjectileDestroyed;
        }

        // PORTED_RVA: 0x46355bc
        private void OnUpdate(double deltaTime)
        {
            foreach (KeyValuePair<ThrowableItem, ThrowableItemController> pair in _projectileControllers)
            {
                pair.Key.GetProperty<Vector3Property>("position").Value = pair.Value.transform.position;
            }
        }

        // PORTED_RVA: 0x46357d0
        private void OnProjectileDestroyed(ThrowableItem projectile)
        {
            ThrowableItemController controller = _projectileControllers[projectile];
            _projectileControllers.Remove(projectile);
            PlayCollisionSound(controller);
            controller.PlayDestroySfx(BattleController.LocationController.DestroySfxPool);
            controller.Dispose();
            Manager.CacheManager.Release(controller);
        }

        // PORTED_RVA: 0x4635070
        private void PlayThrowSounds()
        {
            if (string.IsNullOrEmpty(ViewDescription.ThrowSound))
            {
                return;
            }

            foreach (ThrowableItemController controller in _projectileControllers.Values)
            {
                Manager.SoundManager.PlaySound(ViewDescription.ThrowSound, controller.Container.transform, true);
            }
        }

        // PORTED_RVA: 0x463526c
        private void PlayStartSfxs()
        {
            foreach (ThrowableItemController controller in _projectileControllers.Values)
            {
                controller.PlayStartSfx();
            }
        }

        // PORTED_RVA: 0x46358b4
        private void PlayCollisionSound(ThrowableItemController projectile)
        {
            if (!string.IsNullOrEmpty(ViewDescription.CollisionSound))
            {
                Manager.SoundManager.PlaySound(ViewDescription.CollisionSound, projectile.Container.transform.position, true, 0f);
            }
        }

        // PORTED_RVA: 0x463596c
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            foreach (ThrowableItemController controller in _projectileControllers.Values)
            {
                controller.Dispose();
                Manager.CacheManager.Release(controller);
            }
            _projectileControllers.Clear();
        }

        // PORTED_RVA: 0x4635b20
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
