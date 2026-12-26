// PORTED_CLASS: UnityEngine.UI.Extensions.InputFocus

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(InputField))]
    [AddComponentMenu("UI/Extensions/InputFocus")]
    public class InputFocus : MonoBehaviour
    {
        protected InputField _inputField;

        public bool _ignoreNextActivation;

        // PORTED_RVA: 0x9579830
        private void Start()
        {
            _inputField = GetComponent<InputField>();
        }

        // PORTED_RVA: 0x9579888
        private void Update()
        {
            if (Input.GetKeyUp(KeyCode.Return) && !_inputField.isFocused)
            {
                if (_ignoreNextActivation)
                {
                    _ignoreNextActivation = false;
                    return;
                }
                _inputField.Select();
                _inputField.ActivateInputField();
            }
        }

        // PORTED_RVA: 0x95798ec
        public void buttonPressed()
        {
            bool flag = _inputField.text == "";
            _inputField.text = "";
            if (!flag)
            {
                _inputField.Select();
                _inputField.ActivateInputField();
            }
        }

        // PORTED_RVA: 0x9579998
        public void OnEndEdit(string textString)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                bool flag = _inputField.text == "";
                _inputField.text = "";
                if (flag)
                {
                    _ignoreNextActivation = true;
                }
            }
        }

        // PORTED_RVA: 0x9579a2c
        public InputFocus()
        {
        }
    }
}
