// PORTED_CLASS: Utils.ClientOptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    [global::System.Serializable]
    public class ClientOptions
    {
        [global::UnityEngine.TooltipAttribute("Разрешить вывод всех логов")]
        [global::UnityEngine.SerializeField]
        public bool _logEnabled;
        [global::UnityEngine.TooltipAttribute("Включать ли канал DEBUG логов по умолчанию")]
        [global::UnityEngine.SerializeField]
        public bool _debugChannelEnabledByDefault;
        [global::UnityEngine.TooltipAttribute("Разрешить вывод info логов")]
        [global::UnityEngine.SerializeField]
        public bool _isDebug;
        [global::UnityEngine.TooltipAttribute("Разрешить вывод warning логов")]
        [global::UnityEngine.SerializeField]
        public bool _isDebugWarning;
        [global::UnityEngine.TooltipAttribute("Разрешить вывод error логов")]
        [global::UnityEngine.SerializeField]
        public bool _isDebugError;
        [global::UnityEngine.TooltipAttribute("Разрешить выделение каналов логов цветом")]
        [global::UnityEngine.SerializeField]
        public bool _isColoredLogs;
        [global::UnityEngine.TooltipAttribute("Логировать удаление текстовых объектов")]
        [global::UnityEngine.SerializeField]
        public bool _isDebugCustomText;

        // PORTED_RVA: 0x9e6cb80
        public ClientOptions()
        {
            _logEnabled = true;
        }
    }
}
