// PORTED_CLASS: UnityEngine.UI.Extensions.InputFieldEnterSubmit
using System;
using UnityEngine.Events;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(InputField))]
    [AddComponentMenu("UI/Extensions/Input Field Submit")]
    public class InputFieldEnterSubmit : MonoBehaviour
    {
        [Serializable]
        public class EnterSubmitEvent : UnityEvent<string>
        {
            // PORTED_RVA: 0x95797e8
            public EnterSubmitEvent()
            {
            }
        }

        public EnterSubmitEvent EnterSubmit;

        private InputField _input;

        // PORTED_RVA: 0x9579684
        private void Awake()
        {
            _input = GetComponent<InputField>();
            _input.onEndEdit.AddListener(OnEndEdit);
        }

        // PORTED_RVA: 0x957975c
        public void OnEndEdit(string txt)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                EnterSubmit.Invoke(txt);
            }
        }

        // PORTED_RVA: 0x95797e0
        public InputFieldEnterSubmit()
        {
        }
    }
}
