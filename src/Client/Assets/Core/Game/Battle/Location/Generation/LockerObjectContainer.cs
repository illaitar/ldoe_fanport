// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LockerObjectContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LockerObjectContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform LockerRoot;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.MeshFilter MeshFilter;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LockerType> Lockers;
        private global::UnityEngine.Animation _animation;
        private global::Assets.Core.Game.Battle.Location.Generation.LockerType _currentType;
        private global::System.Nullable<bool> _openState;

        // PORTED_RVA: 0x4ad6220
        public void InitType(int lockerType)
        {
            foreach (LockerType locker in Lockers)
            {
                if (locker.Key == lockerType)
                {
                    _currentType = locker;
                }
            }
            InitState();
        }

        // PORTED_RVA: 0x4ad6534
        public void InitState(bool openState)
        {
            _openState = openState;
            InitState();
        }

        // PORTED_RVA: 0x4ad6374
        public void InitState()
        {
            if (!_openState.HasValue || _currentType == null)
            {
                return;
            }
            if (MeshFilter != null)
            {
                MeshFilter.sharedMesh = _openState.Value ? _currentType.OpenMesh : _currentType.ClosedMesh;
            }
            if (_currentType.AnimatedPrefab != null)
            {
                _animation = Instantiate(_currentType.AnimatedPrefab, LockerRoot).GetComponent<Animation>();
                if (_openState.Value)
                {
                    _animation.Play();
                }
            }
        }

        // PORTED_RVA: 0x4ad65a4
        public void UpdateState(global::Assets.Core.Manager.IViewContext viewContext, bool openState)
        {
            if (MeshFilter != null && _currentType != null)
            {
                MeshFilter.sharedMesh = openState ? _currentType.OpenMesh : _currentType.ClosedMesh;
            }
            if (openState)
            {
                if (_animation != null)
                {
                    _animation.Play();
                }
                if (_currentType != null && !string.IsNullOrEmpty(_currentType.Sound))
                {
                    viewContext.SoundManager.PlaySound(_currentType.Sound);
                }
            }
        }

        // PORTED_RVA: 0x4ad67a8
        public LockerObjectContainer()
        {
        }
    }
}
