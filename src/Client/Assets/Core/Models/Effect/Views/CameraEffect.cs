// PORTED_CLASS: Assets.Core.Models.Effect.Views.CameraEffect
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Effect.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.Effect.Views
{
    public class CameraEffect : EffectViewBase<IEffect, CameraEffectViewDescription>
    {
        private GameObject _effect;
        private double _time;
        private bool _shown;

        // PORTED_RVA: 0x5df66bc
        public CameraEffect(CameraEffectViewDescription description, GameManager manager, CharacterController characterController, IEffect effect)
            : base(description, manager, characterController, effect)
        {
        }

        // PORTED_RVA: 0x5df6734
        public override void Update(float deltaTime)
        {
            _time += deltaTime;
            if (!_shown && _time >= ViewDescription.Delay)
            {
                _shown = true;
                SpawnEffect();
            }
        }

        // PORTED_RVA: 0x5df6778
        private void SpawnEffect()
        {
            Transform parent = ViewDescription.IsCanvasEffect
                ? Manager.ModelView.BattleUiModelView.GetCanvasEffectTransform()
                : Manager.ModelView.CameraModelView.GetCameraEffectTransform();
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.PrefabId);
            _effect = Object.Instantiate(prefab, parent);
        }

        // PORTED_RVA: 0x5df68ac
        public override void Dispose()
        {
            if (_effect != null)
            {
                if (_effect.TryGetComponent(out ISelfDestroy selfDestroy))
                {
                    selfDestroy.SelfDestroy();
                }
                else
                {
                    Object.DestroyImmediate(_effect);
                }
            }
        }
    }
}
