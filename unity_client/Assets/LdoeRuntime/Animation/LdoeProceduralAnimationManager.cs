using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using UnityEngine;
using UnityEngine.SceneManagement;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Ldoe.Runtime.Animation
{
    /// <summary>
    /// Auto-bootstrapping manager that attaches LdoeProceduralCharacter to the player
    /// and LdoeZombieProceduralAnim to every enemy CharacterController in Battle scenes.
    /// Zero scene/prefab edits required, zero overhead on GlobalMap/Menus.
    /// </summary>
    public sealed class LdoeProceduralAnimationManager : MonoBehaviour
    {
        private static LdoeProceduralAnimationManager _instance;

        private LdoeProceduralCharacter _playerProc;
        private readonly HashSet<int> _attachedIds = new HashSet<int>(128);
        private float _nextScanTime;
        private float _fastScanUntil;
        private bool _inBattleScene;

        public static LdoeProceduralCharacter ActivePlayerProcedural => _instance != null ? _instance._playerProc : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrap()
        {
            if (_instance != null) return;
            GameObject go = new GameObject("[LdoeProceduralAnimationManager]");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LdoeProceduralAnimationManager>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            RefreshSceneFlag();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            if (_instance == this) _instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _attachedIds.Clear();
            _playerProc = null;
            float now = Time.unscaledTime;
            _nextScanTime = now + 0.12f;
            _fastScanUntil = now + 2.5f;
            RefreshSceneFlag();
        }

        private void OnSceneUnloaded(Scene scene)
        {
            _attachedIds.Clear();
            if (_playerProc == null) _playerProc = null;
            RefreshSceneFlag();
        }

        private void RefreshSceneFlag()
        {
            _inBattleScene = false;
            int count = SceneManager.sceneCount;
            for (int i = 0; i < count; i++)
            {
                string n = SceneManager.GetSceneAt(i).name;
                if (string.IsNullOrEmpty(n)) continue;
                if (n.IndexOf("GlobalMap", System.StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Battle", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Bunker", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _inBattleScene = true;
                    break;
                }
            }
        }

        public static void NotifyPlayerLandedHit(float recoilStrength)
        {
            if (_instance == null || _instance._playerProc == null) return;
            _instance._playerProc.InjectRecoilImpulse(
                recoilStrength,
                new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(-0.22f, 0.22f), -1f));
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            if (now < _nextScanTime) return;
            float interval = !_inBattleScene
                ? 2.0f
                : (_playerProc == null || now < _fastScanUntil ? 0.25f : 1.5f);
            _nextScanTime = now + interval;

            if (!_inBattleScene)
            {
                RefreshSceneFlag();
                if (!_inBattleScene) return;
            }

            CharacterController[] controllers = FindObjectsByType<CharacterController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < controllers.Length; i++)
            {
                CharacterController cc = controllers[i];
                if (cc == null || cc.Model == null) continue;
                int id = cc.GetInstanceID();
                if (_attachedIds.Contains(id)) continue;

                _attachedIds.Add(id);

                if (cc.Model.IsPlayerCreated)
                {
                    LdoeProceduralCharacter pc = cc.GetComponent<LdoeProceduralCharacter>();
                    if (pc == null) pc = cc.gameObject.AddComponent<LdoeProceduralCharacter>();
                    pc.Initialize(cc);
                    _playerProc = pc;
                }
                else
                {
                    LdoeZombieProceduralAnim za = cc.GetComponent<LdoeZombieProceduralAnim>();
                    if (za == null) za = cc.gameObject.AddComponent<LdoeZombieProceduralAnim>();
                    za.Initialize(cc);
                }
            }
        }
    }
}
