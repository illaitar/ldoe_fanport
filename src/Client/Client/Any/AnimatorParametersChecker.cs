// PORTED_CLASS: Client.Any.AnimatorParametersChecker
namespace Client.Any
{
    public class AnimatorParametersChecker
    {
        private global::System.Collections.Generic.HashSet<string> _animatorParameters;

        // PORTED_RVA: 0x53c5648
        public AnimatorParametersChecker(global::UnityEngine.Animator animator)
        {
            _animatorParameters = new global::System.Collections.Generic.HashSet<string>();
            global::UnityEngine.AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                _animatorParameters.Add(parameters[i].name);
            }
        }

        // PORTED_RVA: 0x53c5768
        public bool ParameterExists(string parameterName)
        {
            return _animatorParameters.Contains(parameterName);
        }
    }
}
