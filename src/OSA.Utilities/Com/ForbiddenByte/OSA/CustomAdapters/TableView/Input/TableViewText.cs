// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input.TableViewText
using Com.ForbiddenByte.OSA.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input
{
    public class TableViewText : MonoBehaviour
    {
        [Tooltip("Only needed if you want to display something like an ellipsis when the text shown isn't the entire text. If you're using TMPro, you won't need this, as TMPro already has an ellipsis adding mechanism built-in")]
        [SerializeField]
        private Transform _ObjectToActivateOnOverflow;
        private bool _RetrievedRT;
        private RectTransform _RT;
        private Text _Text;

        public string text
        {
            // PORTED_RVA: 0x9048550
            get => _Text.text;
            // PORTED_RVA: 0x9046df8
            set => _Text.text = value;
        }

        public bool supportRichText
        {
            // PORTED_RVA: 0x9049de0
            get => _Text.supportRichText;
            // PORTED_RVA: 0x9048534
            set => _Text.supportRichText = value;
        }

        public int fontSize
        {
            // PORTED_RVA: 0x9049df8
            get => _Text.fontSize;
            // PORTED_RVA: 0x9049e10
            set => _Text.fontSize = value;
        }

        public Color color
        {
            // PORTED_RVA: 0x9049e28
            get => _Text.color;
            // PORTED_RVA: 0x9049e48
            set => _Text.color = value;
        }

        public RectTransform RT
        {
            // PORTED_RVA: 0x9049e68
            get
            {
                if (!_RetrievedRT)
                {
                    _RetrievedRT = true;
                    _RT = transform as RectTransform;
                }

                return _RT;
            }
        }

        // PORTED_RVA: 0x9049f08
        private void OnEnable()
        {
            if (_Text)
                _Text.enabled = true;
        }

        // PORTED_RVA: 0x9049f8c
        private void Awake()
        {
            _Text = GetComponent<Text>();
            if (!_Text)
                throw new OSAException("TableViewText: no " + typeof(Text).Name + " component found (expecting it because OSA_TV_TMPRO scripting symbol is defined)");

            if (_ObjectToActivateOnOverflow)
                SetOverflowActive(false);
        }

        // PORTED_RVA: 0x904a150
        private void Update()
        {
            if (Time.frameCount % 10 == 0)
                CheckOverflow();
        }

        // PORTED_RVA: 0x904a194
        private void CheckOverflow()
        {
            if (!_Text || !_ObjectToActivateOnOverflow)
                return;

            var gen = _Text.cachedTextGenerator;
            bool overflow = gen != null && gen.characterCountVisible != _Text.text.Length;
            SetOverflowActive(overflow);
        }

        // PORTED_RVA: 0x904a120
        private void SetOverflowActive(bool overFlowActive)
        {
            _ObjectToActivateOnOverflow.gameObject.SetActive(overFlowActive);
        }

        // PORTED_RVA: 0x904a284
        private void OnDisable()
        {
            if (_Text)
                _Text.enabled = false;
        }

        // PORTED_RVA: 0x904a308
        public float SetAlpha(float alpha)
        {
            if (!_Text)
                return 0f;

            var c = _Text.color;
            float prev = c.a;
            c.a = alpha;
            _Text.color = c;
            return prev;
        }

        // PORTED_RVA: 0x904a3bc
        public TableViewText()
        {
        }
    }
}
