// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HungryLabelComponent
namespace Assets.Core.Game.Dialogs.Inventory
{
    public class HungryLabelComponent : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animation _animationStat;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _amountStat;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _iconStat;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _cacheAmountTransfrom;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Inventory.ColorGradient[] _colors;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color _increaseColor;
        private global::UnityEngine.Color _currentTextColor;
        private global::UnityEngine.Color _defaultTextColor;
        private global::UnityEngine.Vector3 _defaultPosition;
        private global::UnityEngine.Vector3 _defaultScale;
        private global::UnityEngine.Quaternion _defaultRotation;
        private bool _isPlaying;

        // PORTED_RVA: 0x504646c
        private void Awake()
        {
            InitCache();
        }

        // PORTED_RVA: 0x5046470
        public void InitCache()
        {
            _defaultPosition = _cacheAmountTransfrom.localPosition;
            _defaultScale = _cacheAmountTransfrom.localScale;
            _defaultRotation = _cacheAmountTransfrom.localRotation;
        }

        // PORTED_RVA: 0x50464cc
        private global::System.Collections.IEnumerator ShowAnimation()
        {
            Play();
            _amountStat.color = _increaseColor;
            while (_animationStat.isPlaying)
            {
                yield return new global::UnityEngine.WaitForEndOfFrame();
            }
            _amountStat.color = _currentTextColor;
        }

        // PORTED_RVA: 0x5046560
        private global::UnityEngine.Color GetColor(int amount)
        {
            global::UnityEngine.Color color = global::UnityEngine.Color.white;
            for (int i = 0; i < _colors.Length; i++)
            {
                global::Assets.Core.Game.Dialogs.Inventory.ColorGradient colorGradient = _colors[i];
                if (amount < colorGradient.Count)
                {
                    return color;
                }
                color = colorGradient.Color;
            }
            return color;
        }

        // PORTED_RVA: 0x50465d4
        private void Stop()
        {
            if (!_isPlaying)
            {
                return;
            }
            Reset();
        }

        // PORTED_RVA: 0x50465e4
        public void Reset()
        {
            StopAllCoroutines();
            _animationStat.Stop();
            _cacheAmountTransfrom.localPosition = _defaultPosition;
            _cacheAmountTransfrom.localScale = _defaultScale;
            _cacheAmountTransfrom.localRotation = _defaultRotation;
            _amountStat.color = _currentTextColor;
        }

        // PORTED_RVA: 0x504666c
        public void SetAmount(int amount, bool isIncrease)
        {
            _amountStat.text = amount.ToString();
            _currentTextColor = GetColor(amount);
            _amountStat.color = _currentTextColor;
            if (gameObject.activeInHierarchy && isIncrease)
            {
                StartCoroutine(ShowAnimation());
            }
        }

        // PORTED_RVA: 0x5046718
        private void Play()
        {
            _animationStat.Play("Stats_Low");
            _isPlaying = true;
        }

        // PORTED_RVA: 0x5046778
        public HungryLabelComponent()
        {
        }
    }
}
