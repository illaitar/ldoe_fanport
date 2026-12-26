// PORTED_CLASS: Assets.Core.Any.HideTop
using System;
using Assets.Core.Game.Battle.Target;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Any
{
    public class HideTop : MonoBehaviour
    {
        private Renderer[] _rend;
        [SerializeField]
        private bool _inverseLogic;
        [SerializeField]
        private bool _urpUpdatedLogic;
        [SerializeField]
        private ShadowCastingMode _onMode = ShadowCastingMode.On;
        [SerializeField]
        private ShadowCastingMode _offMode = ShadowCastingMode.ShadowsOnly;
        [SerializeField]
        private GameObject _objectsToSwitch;
        private Renderer[] _renderersToSwitch;
        [SerializeField]
        private GameObject _objectsToHide;

        // PORTED_RVA: 0x531dc8c
        public GameObject ObjectsToSwitch => _objectsToSwitch;

        // PORTED_RVA: 0x531dc94
        public void Start()
        {
            if (!_urpUpdatedLogic)
            {
                _rend = gameObject.GetComponentsInChildren<Renderer>(true);
            }
            else
            {
                _renderersToSwitch = _objectsToSwitch != null
                    ? _objectsToSwitch.GetComponentsInChildren<Renderer>(true)
                    : Array.Empty<Renderer>();
            }

            ToggleVisibility(true);
        }

        // PORTED_RVA: 0x531dfbc
        public void OnTriggerStay(Collider other)
        {
            DoorTriggerController doorTrigger = other.GetComponent<DoorTriggerController>();
            if (doorTrigger != null && doorTrigger.CharacterModel.IsPlayerCreated && !doorTrigger.CharacterModel.IsDead)
            {
                ToggleVisibility(false);
            }
        }

        // PORTED_RVA: 0x531e090
        public void OnTriggerExit(Collider other)
        {
            DoorTriggerController doorTrigger = other.GetComponent<DoorTriggerController>();
            if (doorTrigger != null && doorTrigger.CharacterModel.IsPlayerCreated)
            {
                ToggleVisibility(true);
            }
        }

        // PORTED_RVA: 0x531ddec
        private void ToggleVisibility(bool state)
        {
            if (!_urpUpdatedLogic)
            {
                foreach (Renderer renderer in _rend)
                {
                    if (renderer != null)
                    {
                        renderer.enabled = _inverseLogic != state;
                    }
                }
            }
            else
            {
                ShadowCastingMode mode = state ? _onMode : _offMode;
                if (_renderersToSwitch != null)
                {
                    foreach (Renderer renderer in _renderersToSwitch)
                    {
                        if (renderer != null)
                        {
                            renderer.shadowCastingMode = mode;
                        }
                    }
                }

                if (_objectsToHide != null)
                {
                    _objectsToHide.SetActive(_inverseLogic != state);
                }
            }
        }

        // PORTED_RVA: 0x531e150
        public HideTop()
        {
        }
    }
}
