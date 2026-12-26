// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.EquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class EquipmentController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Equipment.ToolContainer ToolContainer;
        public global::Assets.Core.Game.Battle.Equipment.WeaponContainer WeaponContainer;
        public global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack Stack;
        public global::Assets.Core.Game.Battle.Character.CharacterController CharacterController;
        protected bool _isUi;
        private global::System.Collections.Generic.Queue<global::UnityEngine.Vector3> _oldPosition =
            new global::System.Collections.Generic.Queue<global::UnityEngine.Vector3>();
        private global::System.Collections.Generic.Queue<global::UnityEngine.Quaternion> _oldRotation =
            new global::System.Collections.Generic.Queue<global::UnityEngine.Quaternion>();
        protected bool _inited;
        private global::UnityEngine.Vector3 _previousPosition;
        private global::UnityEngine.Quaternion _previousRotation;
        private global::UnityEngine.Coroutine _switchOffPhysics;
        private bool _attached;

        // PORTED_RVA: 0x4aaa138
        public bool Inited
        {
            get => _inited;
        }

        // PORTED_RVA: 0x4aa5a9c
        public virtual void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            InitCachedObject(manager);
            _isUi = isUi;
            Stack = stack;
            CharacterController = characterController;
            ResetPhysics();
        }

        // PORTED_RVA: 0x4aa83ac
        public override void Prepare()
        {
            if (WeaponContainer != null)
            {
                WeaponContainer.ReleaseGeneratedWeapon();
            }
            base.Prepare();
            WeaponContainer.WeaponObject.SetSafeActive(true);
            _inited = false;
            Detach();
        }

        // PORTED_RVA: 0x4aaa478
        public virtual void SetToLocationDecorationView()
        {
        }

        // PORTED_RVA: 0x4aaa140
        public void InitCachedObject(global::Assets.Core.Manager.GameManager manager)
        {
            _inited = true;
            Attach();
            WeaponContainer.Prepare();
            StopCoroutine();
            foreach (global::UnityEngine.GameObject go in WeaponContainer.ChangeLayerObjects)
            {
                go.SetSafeActive(true);
            }
            if (WeaponContainer.WeaponTrail != null)
            {
                WeaponContainer.WeaponTrail.Deactivate();
            }
            ManagerInit(manager);
            ResetPhysics();
            OnInitCachedObject();
        }

        // PORTED_RVA: 0x4aaa54c
        protected virtual void OnInitCachedObject()
        {
        }

        // PORTED_RVA: 0x4aaa334
        protected void ResetPhysics()
        {
            _previousPosition = WeaponContainer.Transform.position;
            _previousRotation = WeaponContainer.Transform.rotation;
            _oldPosition.Clear();
            _oldRotation.Clear();
            MakeStatic();
        }

        // PORTED_RVA: 0x4aaa508
        private void StopCoroutine()
        {
            if (_switchOffPhysics != null)
            {
                StopCoroutine(_switchOffPhysics);
                _switchOffPhysics = null;
            }
        }

        // PORTED_RVA: 0x4aaa778
        private void OnBaseUpdate()
        {
            if (_inited)
            {
                OnUpdate();
            }
        }

        // PORTED_RVA: 0x4aaa794
        protected virtual void OnUpdate()
        {
            _oldPosition.Enqueue(CachedTransform.position);
            _oldRotation.Enqueue(CachedTransform.rotation);
            if (_oldPosition.Count > 2)
            {
                _previousPosition = _oldPosition.Dequeue();
                _previousRotation = _oldRotation.Dequeue();
            }
        }

        // PORTED_RVA: 0x4aaa47c
        private void Attach()
        {
            if (!_attached)
            {
                global::Assets.Core.Any.UpdateManager.OnUpdate += OnBaseUpdate;
                _attached = true;
            }
        }

        // PORTED_RVA: 0x4aaa3f0
        protected void Detach()
        {
            if (_attached)
            {
                global::Assets.Core.Any.UpdateManager.OnUpdate -= OnBaseUpdate;
                _attached = false;
            }
        }

        // PORTED_RVA: 0x4aaa8b4
        public void DropPhysically()
        {
            WeaponContainer.Transform.SetParent(null);
            MakePhysicsObject();
            _switchOffPhysics = StartCoroutine(SwitchOffPhysics());
        }

        // PORTED_RVA: 0x4aaa910
        private void MakePhysicsObject()
        {
            foreach (global::Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer physicsContainer in WeaponContainer.PhysicsContainers)
            {
                physicsContainer.Rigidbody.isKinematic = false;
                physicsContainer.Collider.enabled = true;
                global::UnityEngine.Vector3 foundedSize = global::UnityEngine.Vector3.one;
                if (physicsContainer.GeneratedCollider)
                {
                    int maxIndex = GetMaxLengthIndex(ref foundedSize);
                    global::UnityEngine.Vector3 boxSize = GenerateBoxSize(foundedSize, maxIndex);
                    if (physicsContainer.Collider is global::UnityEngine.BoxCollider boxCollider)
                    {
                        boxCollider.size = boxSize;
                    }
                }

                global::UnityEngine.Vector3 velocity = (transform.position - _previousPosition) * 5f;
                physicsContainer.Rigidbody.linearVelocity = global::UnityEngine.Vector3.ClampMagnitude(velocity, 50f);
                global::UnityEngine.Quaternion deltaRotation = transform.rotation * global::UnityEngine.Quaternion.Inverse(_previousRotation);
                physicsContainer.Rigidbody.angularVelocity = deltaRotation.eulerAngles;
                physicsContainer.GameObject.layer = global::UnityEngine.LayerMask.NameToLayer("Physical");
            }
        }

        // PORTED_RVA: 0x4aaaf18
        private int GetMaxLengthIndex(ref global::UnityEngine.Vector3 foundedSize)
        {
            int maxIndex = 0;
            if (WeaponContainer != null)
            {
                foundedSize = FoundBoxSizeAttribute();
                for (int i = 0; i < 3; i++)
                {
                    if (foundedSize[i] > foundedSize[maxIndex])
                    {
                        maxIndex = i;
                    }
                }
            }
            return maxIndex;
        }

        // PORTED_RVA: 0x4aaaeac
        // PORTED_RVA: 0x4aab400
        private global::System.Collections.IEnumerator SwitchOffPhysics()
        {
            yield return new global::UnityEngine.WaitForSeconds(3f);
            MakeStatic();
            _switchOffPhysics = null;
        }

        // PORTED_RVA: 0x4aaa550
        private void MakeStatic()
        {
            foreach (global::Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer physicsContainer in WeaponContainer.PhysicsContainers)
            {
                if (physicsContainer.Rigidbody != null)
                {
                    physicsContainer.Rigidbody.isKinematic = true;
                    physicsContainer.Collider.enabled = false;
                    physicsContainer.GameObject.layer = global::UnityEngine.LayerMask.NameToLayer("Default");
                }
            }
        }

        // PORTED_RVA: 0x4aab05c
        private static global::UnityEngine.Vector3 GenerateBoxSize(global::UnityEngine.Vector3 foundedSize, int maxIndex)
        {
            global::UnityEngine.Vector3 size = global::UnityEngine.Vector3.zero;
            for (int i = 0; i < 3; i++)
            {
                if (i == maxIndex && foundedSize[maxIndex] > 0f)
                {
                    size[maxIndex] = foundedSize[maxIndex] * 1.3f;
                }
                else
                {
                    size[i] = 0.25f;
                }
            }
            return size;
        }

        // PORTED_RVA: 0x4aab1d4
        private global::UnityEngine.Vector3 FoundBoxSizeAttribute()
        {
            global::UnityEngine.Vector3 result = global::UnityEngine.Vector3.zero;
            if (WeaponContainer.WeaponTrail != null)
            {
                WeaponContainer.WeaponTrail.StopSmoothly(0.4f);
                result = global::UnityEngine.Vector3.Max(WeaponContainer.WeaponTrail.PointEnd.localPosition, WeaponContainer.WeaponTrail.PointStart.localPosition);
            }
            else if (WeaponContainer.WeaponAttackSfx != null)
            {
                result = WeaponContainer.WeaponAttackSfx.Transform.localPosition;
            }
            return result;
        }

        // PORTED_RVA: 0x4aab3a8
        public virtual global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.ISwitchScreenWeaponDecorator GetSwitchScreenWeaponDecorator()
        {
            return new global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.StandardWeaponDecorator();
        }

        // PORTED_RVA: 0x4aa5f20
        public override void Dispose()
        {
            Detach();
            if (WeaponContainer != null)
            {
                WeaponContainer.ReleaseGeneratedWeapon();
            }
            if (_inited)
            {
                _inited = false;
                if (WeaponContainer.WeaponFxController != null)
                {
                    WeaponContainer.WeaponFxController.Stop();
                }
                StopCoroutine();
                ResetPhysics();
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4aa9618
        protected override void OnDestroying()
        {
            base.OnDestroying();
            Detach();
            if (WeaponContainer != null)
            {
                WeaponContainer.ReleaseGeneratedWeapon();
            }
        }

        // PORTED_RVA: 0x4aa95f8
        public virtual void OnWeaponActivate(bool active)
        {
        }

        // PORTED_RVA: 0x4aa6018
        public EquipmentController()
        {
        }
    }
}
