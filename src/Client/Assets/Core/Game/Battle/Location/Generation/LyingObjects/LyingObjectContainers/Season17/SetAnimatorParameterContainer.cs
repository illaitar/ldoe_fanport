// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season17.SetAnimatorParameterContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season17
{
    public class SetAnimatorParameterContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer
    {
        public global::UnityEngine.Animator Animator;
        public string ParameterToSet;
        public float ParameterValue;
        private int ParameterHash;

        // PORTED_RVA: 0x4afa9d0
        private void Start()
        {
            ParameterHash = global::UnityEngine.Animator.StringToHash(ParameterToSet);
        }

        // PORTED_RVA: 0x4afa9f0
        public void Update()
        {
            Animator.SetFloat(ParameterHash, ParameterValue);
        }

        // PORTED_RVA: 0x4afaa14
        public SetAnimatorParameterContainer()
        {
        }
    }
}
