// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DragBoxInfectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class DragBoxInfectionController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Equipment.DragBoxInfectionContainer Container;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private int _offsetID;
        private int _offset2ID;
        private int _opacityID;
        private bool _constant;

        // PORTED_RVA: 0x4aa7878
        // PORTED_RVA: 0x4aa7880
        public bool IsShow { get; private set; }

        // PORTED_RVA: 0x4aa7888
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            ManagerInit(manager);
            _offsetID = global::UnityEngine.Shader.PropertyToID("_Offset");
            _offset2ID = global::UnityEngine.Shader.PropertyToID("_Offset2");
            _opacityID = global::UnityEngine.Shader.PropertyToID("_Opacity");
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4aa7984
        public void Show(bool immediately, bool isTaken)
        {
            IsShow = true;
            CachedGo.SetActive(true);
            _constant = immediately && !isTaken;
            Container.Mesh.SetActive(_constant);
            if (immediately)
            {
                Container.Transform.localScale = global::UnityEngine.Vector3.one;
                return;
            }

            Container.BottomCreep.SetPropertyBlock(_materialPropertyBlock);
            Container.TopCreep.SetPropertyBlock(_materialPropertyBlock);
            _materialPropertyBlock.SetFloat(_offsetID, -1f);
            _materialPropertyBlock.SetFloat(_offset2ID, 0f);
            _materialPropertyBlock.SetFloat(_opacityID, 0f);
            StartCoroutine(CreepApearing(8f));
        }

        // PORTED_RVA: 0x4aa7ae8
        private global::System.Collections.IEnumerator CreepApearing(float duration)
        {
            global::UnityEngine.WaitForEndOfFrame wait = new global::UnityEngine.WaitForEndOfFrame();
            float totalDuration = duration;
            while (duration > 0f)
            {
                float progress = 1f - duration / totalDuration;
                _materialPropertyBlock.SetFloat(_offsetID, Container.OffsetCurve.Evaluate(progress));
                _materialPropertyBlock.SetFloat(_offset2ID, Container.OffsetCurve2.Evaluate(progress));
                duration -= global::UnityEngine.Time.deltaTime;
                Container.BottomCreep.SetPropertyBlock(_materialPropertyBlock);
                Container.TopCreep.SetPropertyBlock(_materialPropertyBlock);
                yield return wait;
            }
        }

        // PORTED_RVA: 0x4aa7b8c
        private global::System.Collections.IEnumerator CreepDisapearing(float duration)
        {
            global::UnityEngine.WaitForEndOfFrame wait = new global::UnityEngine.WaitForEndOfFrame();
            float totalDuration = duration;
            while (duration > 0f)
            {
                _materialPropertyBlock.SetFloat(_opacityID, Container.OpacityCurve.Evaluate(1f - duration / totalDuration));
                duration -= global::UnityEngine.Time.deltaTime;
                Container.BottomCreep.SetPropertyBlock(_materialPropertyBlock);
                Container.TopCreep.SetPropertyBlock(_materialPropertyBlock);
                yield return wait;
            }

            Dispose();
        }

        // PORTED_RVA: 0x4aa7c30
        public void Hide(bool immediately, float delay = 0.5f)
        {
            if (_constant)
            {
                return;
            }

            IsShow = false;
            if (immediately)
            {
                Dispose();
            }
            else
            {
                StartCoroutine(CreepDisapearing(5f));
            }
        }

        // PORTED_RVA: 0x4aa7c84
        public override void Prepare()
        {
            Container.Transform.localScale = global::UnityEngine.Vector3.one;
            CachedGo.SetActive(false);
            Container.Mesh.SetSafeActive(false);
            base.Prepare();
        }

        // PORTED_RVA: 0x4aa7d30
        public override void Dispose()
        {
            StopAllCoroutines();
            base.Dispose();
        }

        // PORTED_RVA: 0x4aa7d50
        public DragBoxInfectionController()
        {
        }
    }
}
