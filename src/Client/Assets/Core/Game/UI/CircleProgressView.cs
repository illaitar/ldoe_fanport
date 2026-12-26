// PORTED_CLASS: Assets.Core.Game.UI.CircleProgressView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    public class CircleProgressView : MonoBehaviour
    {
        public Image FillImage;
        private static readonly int ArcCount = Shader.PropertyToID("_ArcCount");
        private static readonly int ArcAngle = Shader.PropertyToID("_ArcAngle");
        private const int StartAngle = -90;
        private const int CountOffset = 2;
        private const int RotationAngle = 45;
        private float _maxProgress = 1f;

        // PORTED_RVA: 0x47fbf70
        public void SetMaxProgress(float value)
        {
            _maxProgress = value;
        }

        // PORTED_RVA: 0x47fbf78
        public void SetSectionCount(int count)
        {
            FillImage.material.SetFloat(ArcCount, count);
            FillImage.material.SetFloat(ArcAngle, StartAngle + (count - CountOffset) * RotationAngle);
        }

        // PORTED_RVA: 0x47fc054
        public void SetCurrentProgress(float currentProgress)
        {
            SetFillAmount(currentProgress / _maxProgress);
        }

        // PORTED_RVA: 0x47fc078
        private void SetFillAmount(float fillAmount)
        {
            FillImage.fillAmount = fillAmount;
        }

        // PORTED_RVA: 0x47fc090
        public CircleProgressView()
        {
        }
    }
}
