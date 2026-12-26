// PORTED_CLASS: UnityEngine.UI.Extensions.CurvedText

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(Text), typeof(RectTransform))]
    [AddComponentMenu("UI/Effects/Extensions/Curved Text")]
    public class CurvedText : BaseMeshEffect
    {
        public AnimationCurve curveForText = AnimationCurve.Linear(0f, 0f, 1f, 10f);

        public float curveMultiplier = 1f;

        private RectTransform rectTrans;

        // PORTED_RVA: 0x9557084
        protected override void Awake()
        {
            base.Awake();
            rectTrans = GetComponent<RectTransform>();
            OnRectTransformDimensionsChange();
        }

        // PORTED_RVA: 0x95570f8
        protected override void OnEnable()
        {
            base.OnEnable();
            rectTrans = GetComponent<RectTransform>();
            OnRectTransformDimensionsChange();
        }

        // PORTED_RVA: 0x955716c
        public override void ModifyMesh(VertexHelper vh)
        {
            int currentVertCount = vh.currentVertCount;
            if (!IsActive() || currentVertCount == 0)
            {
                return;
            }
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                UIVertex vertex = default(UIVertex);
                vh.PopulateUIVertex(ref vertex, i);
                vertex.position.y += curveForText.Evaluate(rectTrans.rect.width * rectTrans.pivot.x + vertex.position.x) * curveMultiplier;
                vh.SetUIVertex(vertex, i);
            }
        }

        // PORTED_RVA: 0x95572fc
        protected override void OnRectTransformDimensionsChange()
        {
            Keyframe key = curveForText[curveForText.length - 1];
            key.time = rectTrans.rect.width;
            curveForText.MoveKey(curveForText.length - 1, key);
        }

        // PORTED_RVA: 0x9557400
        public CurvedText()
        {
        }
    }
}
