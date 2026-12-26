// PORTED_CLASS: Assets.Core.Extensions.RectTransformExtensions
namespace Assets.Core.Extensions
{
    public static class RectTransformExtensions
    {
        // PORTED_RVA: 0x5b5fa8c
        public static void SetDefaultScale(this global::UnityEngine.RectTransform trans)
        {
            trans.localScale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        }

        // PORTED_RVA: 0x5b5faac
        public static void SetPivotAndAnchors(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 aVec)
        {
            trans.pivot = aVec;
            trans.anchorMin = aVec;
            trans.anchorMax = aVec;
        }

        // PORTED_RVA: 0x5b5fb00
        public static global::UnityEngine.Vector2 GetSize(this global::UnityEngine.RectTransform trans)
        {
            return trans.rect.size;
        }

        // PORTED_RVA: 0x5b5fb7c
        public static float GetWidth(this global::UnityEngine.RectTransform trans)
        {
            return trans.rect.width;
        }

        // PORTED_RVA: 0x5b5fbf0
        public static float GetHeight(this global::UnityEngine.RectTransform trans)
        {
            return trans.rect.height;
        }

        // PORTED_RVA: 0x5b5fc64
        public static void SetLocalPosition(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 newPos)
        {
            trans.localPosition = new global::UnityEngine.Vector3(newPos.x, newPos.y, trans.localPosition.z);
        }

        // PORTED_RVA: 0x5b5fca4
        public static void SetLeftBottomPosition(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 newPos)
        {
            trans.localPosition = new global::UnityEngine.Vector3(newPos.x + trans.pivot.x * trans.rect.width, newPos.y + trans.pivot.y * trans.rect.height, trans.localPosition.z);
        }

        // PORTED_RVA: 0x5b5fd80
        public static void SetLeftTopPosition(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 newPos)
        {
            trans.localPosition = new global::UnityEngine.Vector3(newPos.x + trans.pivot.x * trans.rect.width, newPos.y - (1f - trans.pivot.y) * trans.rect.height, trans.localPosition.z);
        }

        // PORTED_RVA: 0x5b5fe64
        public static void SetRightBottomPosition(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 newPos)
        {
            trans.localPosition = new global::UnityEngine.Vector3(newPos.x - (1f - trans.pivot.x) * trans.rect.width, newPos.y + trans.pivot.y * trans.rect.height, trans.localPosition.z);
        }

        // PORTED_RVA: 0x5b5ff48
        public static void SetRightTopPosition(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 newPos)
        {
            trans.localPosition = new global::UnityEngine.Vector3(newPos.x - (1f - trans.pivot.x) * trans.rect.width, newPos.y - (1f - trans.pivot.y) * trans.rect.height, trans.localPosition.z);
        }

        // PORTED_RVA: 0x5b60030
        public static void SetSizeDelta(this global::UnityEngine.RectTransform trans, global::UnityEngine.Vector2 newSize)
        {
            global::UnityEngine.Vector2 oldSize = trans.rect.size;
            global::UnityEngine.Vector2 deltaSize = newSize - oldSize;
            trans.offsetMin = trans.offsetMin - new global::UnityEngine.Vector2(deltaSize.x * trans.pivot.x, deltaSize.y * trans.pivot.y);
            trans.offsetMax = trans.offsetMax + new global::UnityEngine.Vector2(deltaSize.x * (1f - trans.pivot.x), deltaSize.y * (1f - trans.pivot.y));
        }

        // PORTED_RVA: 0x5b60164
        public static void SetWidth(this global::UnityEngine.RectTransform trans, float newSize)
        {
            trans.SetSizeDelta(new global::UnityEngine.Vector2(newSize, trans.rect.size.y));
        }

        // PORTED_RVA: 0x5b601e4
        public static void SetHeight(this global::UnityEngine.RectTransform trans, float newSize)
        {
            trans.SetSizeDelta(new global::UnityEngine.Vector2(trans.rect.size.x, newSize));
        }
    }
}
