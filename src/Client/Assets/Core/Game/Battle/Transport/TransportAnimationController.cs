// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class TransportAnimationController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.HeaderAttribute("Visual Effects")]
        [global::UnityEngine.SerializeField]
        protected global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.VisualEffectController> _visualEffectControllers;
        [global::UnityEngine.SpaceAttribute]
        protected global::Assets.Core.Models.Transport.TransportModel _model;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        protected global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.Transport.TransportMotionSfxController _transportMotionSfxController;

        // PORTED_RVA: 0x4a507f0
        public void Init(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Transport.TransportModel model, global::UnityEngine.Transform rootTransform, global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController dynamicPhysicsController = default)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _battleController = battleController;
            _manager = battleController.Manager;
            _model = model;
            _transportMotionSfxController = new global::Assets.Core.Game.Battle.Transport.TransportMotionSfxController(_manager.LoadManager, model, rootTransform, dynamicPhysicsController);
            OnInit();
            BackfireEnable(_model.HasFuel());
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x4a544d8
        public virtual void UpdateAnimations()
        {
            if (!InitedController)
            {
                return;
            }

            _transportMotionSfxController.Update();
        }

        // PORTED_RVA: 0x4a5455c
        public void AnimateIncoming(global::Assets.Core.Game.Battle.Character.CharacterController character)
        {
            foreach (string resolverId in _model.TransportDescription.IncomingResolvers)
            {
                global::Assets.Core.Models.Users.LocationObject.ILocationActionResolver resolver = _manager.References.LocationActionResolversDescriptions[resolverId];
                if (resolver.Check(_battleController.BattleContext, character.Model, _model, global::Assets.Core.Models.Users.Reasoner.EmptyReasoner.Default))
                {
                    resolver.Resolve(_battleController.BattleContext, character.Model, _model);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4a54854
        public void StopVisualEffects()
        {
            foreach (global::Assets.Core.Game.Battle.Transport.VisualEffectController vfx in _visualEffectControllers)
            {
                vfx.Dispose();
            }
        }

        // PORTED_RVA: 0x4a54988
        public virtual void BackfireEnable(bool enable)
        {
        }

        // PORTED_RVA: 0x4a5498c
        public virtual void GenerateBackfireSfx(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
        }

        // PORTED_RVA: 0x4a54990
        protected void SetupVisualEffects(bool isRide)
        {
            foreach (global::Assets.Core.Game.Battle.Transport.VisualEffectController vfx in _visualEffectControllers)
            {
                vfx.CachedGo.SetSafeActive(isRide);
                if (isRide)
                {
                    vfx.Init();
                }
            }
        }

        // PORTED_RVA: 0x4a54b04
        protected virtual void OnDispose()
        {
            _transportMotionSfxController.Dispose();
        }

        // PORTED_RVA: 0x4a54bc4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            OnDispose();
        }

        // PORTED_RVA: 0x4a54bf4
        protected TransportAnimationController()
        {
            _visualEffectControllers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.VisualEffectController>();
        }
    }
}
