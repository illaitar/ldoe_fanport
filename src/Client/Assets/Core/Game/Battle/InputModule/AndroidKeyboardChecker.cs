// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.AndroidKeyboardChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class AndroidKeyboardChecker
    {
        private global::UnityEngine.AndroidJavaClass _unityPlayer;
        private global::UnityEngine.AndroidJavaObject _activity;
        private global::UnityEngine.AndroidJavaObject _context;
        private global::UnityEngine.AndroidJavaObject _resources;
        private global::UnityEngine.AndroidJavaObject _config;
        private global::UnityEngine.AndroidJavaObject _androidInputManager;
        private bool _enableInputPolling;
        private readonly global::System.Collections.Generic.List<int> _requiredKeys;

        // PORTED_RVA: 0x4a81654
        public void Init()
        {
            if (global::UnityEngine.Application.platform != global::UnityEngine.RuntimePlatform.Android)
            {
                return;
            }
            InitAndroidJavaEnvironment();
        }

        // PORTED_RVA: 0x4a81658
        private void InitAndroidJavaEnvironment()
        {
            try
            {
                _unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer");
                _activity = _unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
                _context = _activity?.Call<global::UnityEngine.AndroidJavaObject>("getApplicationContext");
                if (_context == null)
                {
                    return;
                }

                _resources = _context.Call<global::UnityEngine.AndroidJavaObject>("getResources");
                _config = _resources?.Call<global::UnityEngine.AndroidJavaObject>("getConfiguration");
                _androidInputManager = _context.Call<global::UnityEngine.AndroidJavaObject>("getSystemService", "input");
            }
            catch (global::System.Exception)
            {
            }
        }

        // PORTED_RVA: 0x4a81a80
        public bool CheckKeyboardAvaliable()
        {
            if (global::UnityEngine.Application.platform != global::UnityEngine.RuntimePlatform.Android)
            {
                return global::UnityEngine.InputSystem.Keyboard.current != null;
            }
            bool available = false;
            try
            {
                if (_androidInputManager == null)
                {
                    return false;
                }

                using (global::UnityEngine.AndroidJavaObject idsObj = _androidInputManager.Call<global::UnityEngine.AndroidJavaObject>("getInputDeviceIds"))
                {
                    if (idsObj == null)
                    {
                        return false;
                    }

                    int[] ids = global::UnityEngine.AndroidJNIHelper.ConvertFromJNIArray<int[]>(idsObj.GetRawObject());
                    for (int i = 0; i < ids.Length; i++)
                    {
                        using (global::UnityEngine.AndroidJavaObject device = _androidInputManager.Call<global::UnityEngine.AndroidJavaObject>("getInputDevice", ids[i]))
                        {
                            if (device == null)
                            {
                                continue;
                            }

                            using (global::UnityEngine.AndroidJavaObject keyMap = device.Call<global::UnityEngine.AndroidJavaObject>("getKeyCharacterMap"))
                            {
                                if (keyMap == null)
                                {
                                    continue;
                                }

                                bool isVirtual = device.Call<bool>("isVirtual");
                                int sources = device.Call<int>("getSources");
                                if (sources != 257)
                                {
                                    continue;
                                }

                                bool hasAllKeys = true;
                                for (int k = 0; k < _requiredKeys.Count; k++)
                                {
                                    if (!keyMap.CallStatic<bool>("deviceHasKey", _requiredKeys[k]))
                                    {
                                        hasAllKeys = false;
                                        break;
                                    }
                                }

                                available |= hasAllKeys && !isVirtual;
                            }
                        }
                    }
                }
            }
            catch (global::System.Exception)
            {
            }

            return available;
        }

        // PORTED_RVA: 0x4a823b8
        public void Dispose()
        {
            _unityPlayer?.Dispose();
            _activity?.Dispose();
            _context?.Dispose();
            _resources?.Dispose();
            _config?.Dispose();
            _androidInputManager?.Dispose();
        }

        // PORTED_RVA: 0x4a8242c
        public AndroidKeyboardChecker()
        {
            _requiredKeys = new global::System.Collections.Generic.List<int>
            {
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_E,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_W,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_A,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_S,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_D,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_Q,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_TAB,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_CTRL_LEFT,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_SPACE,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_F,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_Z,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_V,
                global::Assets.Core.Game.Battle.InputModule.AndroidKeyCode.KEYCODE_B
            };
        }
    }
}
