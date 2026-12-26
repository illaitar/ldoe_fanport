// PORTED_CLASS: Assets.Core.Game.Battle.Builder.MultiUseStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;

namespace Assets.Core.Game.Battle.Builder
{
    public class MultiUseStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase
    {
        private global::Assets.Core.Game.Battle.Builder.MultiUseStructureContainer _container;
        private global::Assets.Core.Game.Battle.Builder.IStructureSubController[] _subControllers;

        // PORTED_RVA: 0x4c3c184
        protected override void OnInit()
        {
            _container = (global::Assets.Core.Game.Battle.Builder.MultiUseStructureContainer)Container;
            _subControllers = _container.SubControllers.OfType<global::Assets.Core.Game.Battle.Builder.IStructureSubController>().ToArray();
            base.OnInit();
        }

        // PORTED_RVA: 0x4c3c2a0
        protected override void OnAttach()
        {
            foreach (var usePoint in _container.UsePoints)
            {
                usePoint.Init(Manager);
            }

            foreach (var subController in _subControllers)
            {
                subController.Init(Manager);
            }

            Container.RotatorController.OnSetRotation += OnStructureRotated;
        }

        // PORTED_RVA: 0x4c3c51c
        protected override void OnDestroyGameObject()
        {
        }

        // PORTED_RVA: 0x4c3c520
        protected override void OnSetPosition(global::UnityEngine.Vector3 position)
        {
            base.OnSetPosition(position);
            if (_container != null)
            {
                foreach (var usePoint in _container.UsePoints)
                {
                    usePoint.UpdatePosition();
                }
            }

            foreach (var subController in _subControllers)
            {
                subController.OnPositionSet();
            }
        }

        // PORTED_RVA: 0x4c3c798
        private void OnStructureRotated(float angle)
        {
            if (_container != null)
            {
                foreach (var usePoint in _container.UsePoints)
                {
                    usePoint.UpdatePosition();
                }
            }

            foreach (var subController in _subControllers)
            {
                subController.OnRotated();
            }
        }

        // PORTED_RVA: 0x4c3c9dc
        public override void Dispose()
        {
            Container.RotatorController.OnSetRotation -= OnStructureRotated;
            foreach (var subController in _subControllers)
            {
                subController.Dispose();
            }

            if (_container != null)
            {
                foreach (var usePoint in _container.UsePoints)
                {
                    usePoint.Dispose();
                }
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4c3cc84
        public MultiUseStructureController()
        {
        }
    }
}
