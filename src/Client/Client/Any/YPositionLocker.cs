// PORTED_CLASS: Client.Any.YPositionLocker
namespace Client.Any
{
    public class YPositionLocker : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.HeaderAttribute("Целевые объекты")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform[] targets;
        [global::UnityEngine.HeaderAttribute("Настройки позиции")]
        [global::UnityEngine.SerializeField]
        private float targetHeight;
        [global::UnityEngine.TooltipAttribute("Погрешность для проверки смещения (в метрах)")]
        [global::UnityEngine.SerializeField]
        private float positionTolerance = 0.001f;

        // PORTED_RVA: 0x53c5bfc
        private void LateUpdate()
        {
            float minY = targetHeight - positionTolerance;
            float maxY = targetHeight + positionTolerance;
            for (int i = 0; i < targets.Length; i++)
            {
                global::UnityEngine.Transform target = targets[i];
                if (target != null)
                {
                    global::UnityEngine.Vector3 pos = target.position;
                    if (pos.y > maxY || pos.y < minY)
                    {
                        pos.y = targetHeight;
                        target.position = pos;
                    }
                }
            }
        }

        // PORTED_RVA: 0x53c5cf8
        public YPositionLocker()
        {
        }
    }
}
