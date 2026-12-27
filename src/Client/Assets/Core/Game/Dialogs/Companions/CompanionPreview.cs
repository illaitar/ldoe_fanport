// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionPreview
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Companions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionPreview
    {
        private const string ManPrefab = "prefab_character_man_ui";
        private const string WomanPrefab = "prefab_character_woman_ui";
        // PORTED_RVA: 0x530a60c
        private static readonly int UpgradeAction = Animator.StringToHash("ActionJoy");
        private static readonly int UpgradeState = Animator.StringToHash("Action_Joy");
        private readonly GameManager _manager;
        private readonly CompanionService _companions;
        private readonly Transform _placer;
        private CharacterGenerationController _generation;
        private CharacterModel _body;
        private GameObject _characterGo;
        private CharacterContainer _character;
        private CharacterGenerationData _generationData;
        private bool _hasGeneratedBody;
        private SimpleCancellationToken _cancellation;
        private string _companionId;
        private string _weaponId;
        private int _upgradeReturnState;

        // PORTED_RVA: 0x5309ea0
        public CompanionPreview(GameManager manager, Transform placer)
        {
            _manager = manager;
            _companions = manager.Player.Companions;
            _placer = placer;
        }

        // PORTED_RVA: 0x5309f0c
        // PORTED_RVA: 0x530afb4
        // PORTED_RVA: 0x530bd78
        public async IAwaiter<Unit> Show(string companionId, IMainSceneController scene)
        {
            string weaponId = _companions.GetPartyWeapon(companionId);
            if (_cancellation != null && _companionId == companionId && _weaponId == weaponId)
            {
                return Unit.unit;
            }

            Hide();
            CharacterGenerationController generation = scene?.CharacterGeneration;
            if (generation == null || !_companions.TryGetDescription(companionId, out CompanionDescription description))
            {
                return Unit.unit;
            }

            CharacterModel body = CompanionBody.CreateCharacter(_manager.Player.Context, description, weaponId, null);
            string prefab = _manager.References.CompanionsView.TryGet(companionId, out CompanionViewDescription view)
                ? view.PreviewPrefab
                : null;
            bool hasPreviewPrefab = !string.IsNullOrEmpty(prefab);
            if (!hasPreviewPrefab)
            {
                prefab = body.Gender == 0 ? ManPrefab : WomanPrefab;
            }

            _companionId = companionId;
            _weaponId = weaponId;
            SimpleCancellationToken cancellation = new SimpleCancellationToken();
            _cancellation = cancellation;
            GameObject prefabAsset = await _manager.LoadManager.GetLoader(LoaderType.Other).GetAsync<GameObject>(prefab);
            if (!cancellation.IsCancelled && prefabAsset != null)
            {
                _body = body;
                _generation = generation;
                _characterGo = Object.Instantiate(prefabAsset, _placer, false);
                _characterGo.ChangeLayers(_placer.gameObject.layer);
                _character = _characterGo.GetComponent<CharacterContainer>();
                _character.AnimatorController.Init(body, body.Gender);
                if (!hasPreviewPrefab)
                {
                    CharacterModelView modelView = new CharacterModelView(_manager.Player.Context, body);
                    _generationData = new CharacterGenerationData(_manager, modelView, false, true, true);
                    _generationData.SetCacheVariant(14);
                    modelView.Dispose();
                    _generation.GenerateBody(_character.MeshRenderer, _generationData, true);
                    _hasGeneratedBody = true;
                }
                else
                {
                    foreach (CharacterController controller in _characterGo.GetComponentsInChildren<CharacterController>(true))
                    {
                        controller.enabled = false;
                    }

                    foreach (Collider collider in _characterGo.GetComponentsInChildren<Collider>(true))
                    {
                        collider.enabled = false;
                    }

                    Deactivate(_character.TextNameGameObject);
                    Deactivate(_character.MiniMapIconLive);
                    Deactivate(_character.MiniMapIconLoot);
                    Deactivate(_character.MiniMapIconTombstone);
                }

                if (_manager.References.WeaponViews.TryGetValue(body.Weapon.Id, out WeaponView weaponView))
                {
                    await SetWeaponAsync(weaponView, body, scene.WeaponGeneration, cancellation);
                }

                return Unit.unit;
            }

            body.Dispose();
            if (!cancellation.IsCancelled)
            {
                Hide();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x530a00c
        private static void Deactivate(GameObject gameObject)
        {
            if (gameObject != null)
            {
                gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x530a090
        // PORTED_RVA: 0x530a6ac
        // PORTED_RVA: 0x530af5c
        private async IAwaiter<Unit> SetWeaponAsync(WeaponView weaponView, CharacterModel body, WeaponGenerationController weaponGeneration, SimpleCancellationToken cancellation)
        {
            await _character.AnimatorController.SetWeaponAsync(weaponView.PrefabAddressables, null, body.WeaponStack, true, 0, true, cancellation);
            if (!cancellation.IsCancelled && _character != null && _character.AnimatorController.CurrentWeapon != null)
            {
                WeaponContainer weaponContainer = _character.AnimatorController.CurrentWeapon.WeaponContainer;
                if (weaponContainer != null && body.WeaponStack is WeaponInventoryStack weaponStack)
                {
                    List<KeyValuePair<WeaponGenerationView, bool>> views = new List<KeyValuePair<WeaponGenerationView, bool>>
                    {
                        new KeyValuePair<WeaponGenerationView, bool>(weaponContainer.WeaponGenerationView, true)
                    };
                    await weaponGeneration.GenerateWeaponAsync(views, new WeaponGenerationData(body, weaponStack, weaponView.UiMaterialAddressablePath), false);
                }
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x530a1c0
        public void PlayUpgradeAnimation()
        {
            if (_character == null)
            {
                return;
            }

            CharacterAnimatorController animatorController = _character.AnimatorController;
            Animator animator = animatorController.Animator;
            if (_upgradeReturnState == 0)
            {
                _upgradeReturnState = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
            }

            animatorController.StartAction(UpgradeAction, 0, 1f);
            for (int i = 0; i < animator.layerCount; i++)
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(i);
                if (stateInfo.shortNameHash == UpgradeState)
                {
                    animator.Play(stateInfo.fullPathHash, i, 0f);
                }
            }
        }

        // PORTED_RVA: 0x530a3b0
        public void StopUpgradeAnimation()
        {
            if (_character == null || _upgradeReturnState == 0)
            {
                return;
            }

            CharacterAnimatorController animatorController = _character.AnimatorController;
            animatorController.SetActionStopTrigger();
            animatorController.Animator.CrossFade(_upgradeReturnState, 0.15f, 0);
            _upgradeReturnState = 0;
        }

        // PORTED_RVA: 0x530a46c
        public void Hide()
        {
            _cancellation?.Cancel();
            _cancellation = null;
            if (_characterGo != null)
            {
                _character.AnimatorController.UnsetWeapon();
                if (_hasGeneratedBody)
                {
                    _generation.ReleaseBody(_generationData, false);
                }

                Object.Destroy(_characterGo);
                _body.Dispose();
            }

            _body = null;
            _generation = null;
            _characterGo = null;
            _generationData = default;
            _character = null;
            _companionId = null;
            _weaponId = null;
            _upgradeReturnState = 0;
        }
    }
}
