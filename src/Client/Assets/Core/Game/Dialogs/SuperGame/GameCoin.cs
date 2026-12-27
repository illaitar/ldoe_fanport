// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.GameCoin
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class GameCoin : ControllerBase
    {
        [Space]
        public Transform RootTransform;
        [Space]
        public SkinnedMeshRenderer[] Renderers;
        [Space]
        public Animator CoinAnimator;
        [Space]
        public LineAnimation VerticalAnimation;
        public LineAnimation HorizontalAnimation;
        private string _id;
        private bool _isOpen;
        private int _rendererId;
        private int _animationId;
        private GameManager _manager;
        private StateContainer _winnerState;
        private ActionModel<string> _actionModel;
        private readonly int _dropdownKey;
        private readonly int _initKey;
        private readonly int _turnKey;
        private readonly int _turnVariantKey;
        private static readonly float[] _openAnimationDelay;
        private static readonly string[] _upSounds;
        private static readonly string[][] _downSounds;
        private Material _material;

        // PORTED_RVA: 0x4dd762c
        static GameCoin()
        {
            _openAnimationDelay = new float[] { 1f, 0.3f, 0.3f };
            _upSounds = new string[]
            {
                "sounds_slot_car_cap_a_up",
                "sounds_slot_car_cap_b_up",
                "sounds_slot_car_cap_c_up"
            };
            _downSounds = new string[][]
            {
                new string[] { "sounds_slot_car_cap_a_drop", "sounds_slot_car_cap_a_drop2" },
                new string[] { "sounds_slot_car_cap_b_drop", "sounds_slot_car_cap_b_drop2" },
                new string[] { "sounds_slot_car_cap_c_drop", "sounds_slot_car_cap_c_drop2" }
            };
        }

        // PORTED_RVA: 0x4dd6d7c
        public void Init(GameManager manager, ActionModel<string> actionModel, StateContainer winnerState, string id)
        {
            _id = id;
            _manager = manager;
            _actionModel = actionModel;
            _winnerState = winnerState;
            _isOpen = false;
            _rendererId = UnityEngine.Random.Range(0, 3);
            RootTransform.rotation = Quaternion.Euler(Vector3.up * UnityEngine.Random.Range(-19f, 19f));
            for (int i = 0; i < Renderers.Length; i++)
            {
                Renderers[i].enabled = i == _rendererId;
            }
            CoinAnimator.SetTrigger(_initKey);
        }

        // PORTED_RVA: 0x4dd6f0c
        public void Dropdown()
        {
            CoinAnimator.SetTrigger(_dropdownKey);
            StartCoroutine(PlayDropdownSound());
        }

        // PORTED_RVA: 0x4dd6fb4
        public void FlyAway()
        {
            Vector3 position = RootTransform.position;
            HorizontalAnimation.From = position;
            HorizontalAnimation.To = position + Vector3.up * 6f;
            HorizontalAnimation.Delay = UnityEngine.Random.Range(0f, 0.2f);
            HorizontalAnimation.EndDelay = 0.7f;
            HorizontalAnimation.Play();
        }

        // PORTED_RVA: 0x4dd70b4
        public void FlyMiddle(int i, Vector3 position)
        {
            float offset = i == 0 ? 0f : (i == 1 ? 0.1f : 0.2f);
            VerticalAnimation.To = Vector3.up * offset;
            VerticalAnimation.EndDelay = 0.6f;
            VerticalAnimation.Delay = i * 0.1f;
            HorizontalAnimation.From = RootTransform.position;
            HorizontalAnimation.To = position;
            HorizontalAnimation.Delay = i * 0.1f;
            HorizontalAnimation.EndDelay = 0.6f;
            VerticalAnimation.Play();
            HorizontalAnimation.Play();
        }

        // PORTED_RVA: 0x4dd6f48
        private IEnumerator PlayDropdownSound()
        {
            yield return new WaitForSeconds(0.2f);
            _manager.SoundManager.PlaySound(_downSounds[UnityEngine.Random.Range(0, 3)][UnityEngine.Random.Range(0, 2)]);
        }

        // PORTED_RVA: 0x4dd7244
        public void Click()
        {
            if (!_isOpen && !_winnerState.IsWinner)
            {
                _actionModel.CallAction(_id);
            }
        }

        // PORTED_RVA: 0x4dd72bc
        public void SetOpen(GameCoinType type)
        {
            _material = Renderers[_rendererId].material;
            _material.SetFloat("_Variant", (float)type);
            _material.SetOverrideTag("CustomShadow", "GeometryFoliage");
            _material.EnableKeyword("FOLIAGE");
            _isOpen = true;
            _animationId = UnityEngine.Random.Range(0, 3);
            CoinAnimator.SetInteger(_turnVariantKey, _animationId);
            CoinAnimator.SetTrigger(_turnKey);
            _manager.SoundManager.PlaySound(_upSounds[_animationId]);
            StartCoroutine(PlayDropSound());
        }

        // PORTED_RVA: 0x4dd7490
        private IEnumerator PlayDropSound()
        {
            float delay = _openAnimationDelay[_animationId];
            double endTs = _manager.TsNow.Now + delay;
            if (_winnerState.CoinAnimationEndTs < endTs)
            {
                _winnerState.CoinAnimationEndTs = endTs;
            }
            yield return new WaitForSeconds(delay);
            _manager.SoundManager.PlaySound(_downSounds[_animationId][UnityEngine.Random.Range(0, 2)]);
            yield return new WaitForSeconds(0.4f);
            _material.SetOverrideTag("CustomShadow", "Geometry");
            _material.DisableKeyword("FOLIAGE");
        }

        // PORTED_RVA: 0x4dd7524
        public override void Dispose()
        {
            StopAllCoroutines();
            _material = null;
        }

        // PORTED_RVA: 0x4dd7548
        public GameCoin()
        {
            _dropdownKey = Animator.StringToHash("Dropdown");
            _initKey = Animator.StringToHash("Init");
            _turnKey = Animator.StringToHash("Turn");
            _turnVariantKey = Animator.StringToHash("TurnVariant");
        }
    }
}
