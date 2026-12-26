// PORTED_CLASS: UnityEngine.UI.Extensions.BestFitOutline
#pragma warning disable 0618, 0672
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/BestFit Outline")]
    public class BestFitOutline : Shadow
    {
        // PORTED_RVA: 0x9556bf4
        protected BestFitOutline()
        {
        }

        // PORTED_RVA: 0x9556bfc
        public override void ModifyMesh(Mesh mesh)
        {
            if (!IsActive())
            {
                return;
            }
            List<UIVertex> list = new List<UIVertex>();
            using (VertexHelper vertexHelper = new VertexHelper(mesh))
            {
                vertexHelper.GetUIVertexStream(list);
            }
            Text component = GetComponent<Text>();
            float num = 1f;
            if ((bool)component && component.resizeTextForBestFit)
            {
                num = (float)component.cachedTextGenerator.fontSizeUsedForBestFit / (float)(component.resizeTextMaxSize - 1);
            }
            int start = 0;
            int count = list.Count;
            ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x * num, effectDistance.y * num);
            start = count;
            count = list.Count;
            ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x * num, (0f - effectDistance.y) * num);
            start = count;
            count = list.Count;
            ApplyShadowZeroAlloc(list, effectColor, start, list.Count, (0f - effectDistance.x) * num, effectDistance.y * num);
            start = count;
            ApplyShadowZeroAlloc(list, effectColor, start, list.Count, (0f - effectDistance.x) * num, (0f - effectDistance.y) * num);
            using (VertexHelper vertexHelper2 = new VertexHelper())
            {
                vertexHelper2.AddUIVertexTriangleStream(list);
                vertexHelper2.FillMesh(mesh);
            }
        }
    }
}
