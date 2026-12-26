// PORTED_CLASS: Extensions.RectTransformToCameraExtensions
using UnityEngine;

namespace Extensions
{
    public static class RectTransformToCameraExtensions
    {
        // PORTED_RVA: 0x609900c
        private static Rect _screenBounds = new Rect(0f, 0f, Screen.width, Screen.height);
        private static Vector3[] _objectCorners = new Vector3[4];

        // PORTED_RVA: 0x6098ca4
        public static bool CornersVisibleFromCamera(this RectTransform rectTransform, Camera camera, float widthError = 1f, int startingIndex = 0)
        {
            return CountCornersVisibleFromCamera(rectTransform, camera, widthError, startingIndex) > 0;
        }

        // PORTED_RVA: 0x6098d2c
        private static int CountCornersVisibleFromCamera(RectTransform rectTransform, Camera camera, float widthError = 1f, int startingIndex = 0)
        {
            ResetStatics();
            float originalWidth = _screenBounds.width;
            _screenBounds.width = originalWidth * widthError;
            rectTransform.GetWorldCorners(_objectCorners);
            int visibleCorners = 0;
            for (int i = startingIndex; i < _objectCorners.Length; i++)
            {
                Vector3 screenCorner = camera.WorldToScreenPoint(_objectCorners[i]);
                if (_screenBounds.Contains(screenCorner))
                {
                    visibleCorners++;
                }
            }
            _screenBounds.width = originalWidth;
            return visibleCorners;
        }

        // PORTED_RVA: 0x6098f8c
        private static void ResetStatics()
        {
            _screenBounds = new Rect(0f, 0f, Screen.width, Screen.height);
        }
    }
}
