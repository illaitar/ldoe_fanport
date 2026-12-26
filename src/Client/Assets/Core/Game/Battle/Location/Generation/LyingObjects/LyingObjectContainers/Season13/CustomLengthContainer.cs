// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13.CustomLengthContainer
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13
{
    public class CustomLengthContainer : LyingObjectContainer, ILyingObjectTriggerContainer, ILocationFloatDataItemObjectContainer
    {
        public enum Axis
        {
            X = 0,
            Y = 1,
            Z = 2,
        }

        [Space]
        public Transform StaticLeftTransform;
        public Transform StaticRightTranform;
        public Transform StrechedTransform;
        [Space]
        public MeshRenderer StrechedRenderer;
        public float TextureTilingMultyplyer = 1.5f;
        [Space]
        public BoxCollider StrechedTrigger;
        [Space]
        public Axis StratchDirection;
        private readonly Vector3[] _stretchAxis = new Vector3[] { Vector3.right, Vector3.up, Vector3.forward };
        private MaterialPropertyBlock _materialPropertyBlock;

        // PORTED_RVA: 0x4afc410
        public override void Init(IViewContext viewContext)
        {
            ViewContext = viewContext;
            _materialPropertyBlock = new MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4afc48c
        private void RecalculateModels(float length)
        {
            if (StrechedRenderer != null)
            {
                StrechedRenderer.GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetVector("_MainTex_ST", new Vector4(length * TextureTilingMultyplyer, 1f, 0f, 0f));
                StrechedRenderer.SetPropertyBlock(_materialPropertyBlock);
            }

            if (StrechedTrigger != null)
            {
                StrechedTrigger.size += _stretchAxis[(int)StratchDirection] * (length - 0.1f);
            }

            StrechedTransform.localScale = Vector3.one + _stretchAxis[(int)StratchDirection] * (length - 1f);
            StaticLeftTransform.transform.localPosition = _stretchAxis[(int)StratchDirection] * (length * 0.5f);
            StaticRightTranform.transform.localPosition = _stretchAxis[(int)StratchDirection] * (length * -0.5f);
        }

        // PORTED_RVA: 0x4afc74c
        public void InitLocationFloatDataItem(float value)
        {
            RecalculateModels(value);
        }

        // PORTED_RVA: 0x4afc750
        public void UpdateLocationFloatDataItem(float oldValue, float newValue)
        {
            RecalculateModels(newValue);
        }

        // PORTED_RVA: 0x4afc758
        public void InitTrigger(bool state)
        {
            if (StrechedRenderer != null)
            {
                StrechedRenderer.enabled = state;
            }

            if (StrechedTrigger != null)
            {
                StrechedTrigger.enabled = state;
            }
        }

        // PORTED_RVA: 0x4afc82c
        public void UpdateTrigger(bool state)
        {
            if (StrechedRenderer != null)
            {
                StrechedRenderer.enabled = state;
            }

            if (StrechedTrigger != null)
            {
                StrechedTrigger.enabled = state;
            }
        }

        // PORTED_RVA: 0x4afc900
        public CustomLengthContainer()
        {
        }
    }
}
