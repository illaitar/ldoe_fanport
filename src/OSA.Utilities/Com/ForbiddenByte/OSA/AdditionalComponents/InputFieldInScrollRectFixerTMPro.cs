// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.InputFieldInScrollRectFixerTMPro
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    public class InputFieldInScrollRectFixerTMPro : global::Com.ForbiddenByte.OSA.AdditionalComponents.InputFieldInScrollRectFixerBase
    {
        private global::System.Reflection.MethodInfo _ActivateInputFieldMI;
        private global::System.Reflection.PropertyInfo _isFocusedPI;

        // PORTED_RVA: 0x9039d58
        protected override void CacheMethods()
        {
            var type = _InputField.GetType();
            const string expected = "TMPro.TMP_InputField";
            if (type.FullName != expected)
                throw new global::System.InvalidOperationException("This script can only be attached to a GameObject containing a " + expected);

            _ActivateInputFieldMI = type.GetMethod("ActivateInputField");
            _isFocusedPI = type.GetProperty("isFocused");
        }

        // PORTED_RVA: 0x9039e90
        protected override void ActivateInputField()
        {
            if (_ActivateInputFieldMI != null)
                _ActivateInputFieldMI.Invoke(_InputField, null);
        }

        // PORTED_RVA: 0x9039ed4
        protected override bool IsInputFieldFocused()
        {
            return (bool)_isFocusedPI.GetValue(_InputField, null);
        }

        // PORTED_RVA: 0x9039f38
        public InputFieldInScrollRectFixerTMPro()
        {
        }
    }
}
