// PORTED_CLASS: Client.Any.WorldRotationLocker
namespace Client.Any
{
    public class WorldRotationLocker : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.HeaderAttribute("Целевые объекты")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform[] targets;
        [global::UnityEngine.HeaderAttribute("Настройки поворота")]
        [global::UnityEngine.TooltipAttribute("Погрешность для проверки поворота (в градусах)")]
        [global::UnityEngine.SerializeField]
        private float rotationTolerance = 0.1f;
        private float dotTolerance;
        private global::UnityEngine.Quaternion[] initialRotations;

        // PORTED_RVA: 0x53c5934
        private void Start()
        {
            dotTolerance = global::UnityEngine.Mathf.Cos(rotationTolerance * global::UnityEngine.Mathf.Deg2Rad * 0.5f);
            InitializeRotations();
        }

        // PORTED_RVA: 0x53c5aa8
        private void LateUpdate()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                global::UnityEngine.Transform target = targets[i];
                if (target != null)
                {
                    if (global::UnityEngine.Mathf.Abs(global::UnityEngine.Quaternion.Dot(target.rotation, initialRotations[i])) < dotTolerance)
                    {
                        target.rotation = initialRotations[i];
                    }
                }
            }
        }

        // PORTED_RVA: 0x53c5968
        private void InitializeRotations()
        {
            initialRotations = new global::UnityEngine.Quaternion[targets.Length];
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                {
                    initialRotations[i] = targets[i].rotation;
                }
            }
        }

        // PORTED_RVA: 0x53c5be8
        public WorldRotationLocker()
        {
        }
    }
}
