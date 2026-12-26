using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Client.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class AtvExchangePalletContainer : LyingObjectContainer, IStringPropertiesComponentContainer
    {
        [SerializeField]
        private Transform _placeContainer;
        [SerializeField]
        private float _animationDelay = 0.5f;
        [SerializeField]
        private float _delayBeforeDispose = 3f;
        [SerializeField]
        private string _setBoxSound = "sounds_other_chest_zombie_drop_to_chopper";
        [SerializeField]
        private string _lineSound;
        [SerializeField]
        private Animator _animatorController;
        [SerializeField]
        private string _animationTrigger;
        private CharacterModel _characterModel;

        public void UpdateView(LocationObjectModel locationObject, List<string> propertiesIds)
        {
            if (propertiesIds.Count == 0)
            {
                return;
            }
            StringProperty property = locationObject.GetProperty<StringProperty>(propertiesIds[0]);
            string dragBoxId = property.Value;
            if (string.IsNullOrEmpty(dragBoxId))
            {
                return;
            }
            _characterModel = ViewContext.EntityContext.Player.Character;
            if (ViewContext.GameSceneManager.CurrentScene.SceneController as BattleController != null)
            {
                StartCoroutine(DelayedSetBox(_animationDelay, dragBoxId));
                property.Value = string.Empty;
            }
        }

        private IEnumerator DelayedSetBox(float delay, string dragBoxId)
        {
            yield return new WaitForSeconds(delay);
            if (_characterModel.IsDead)
            {
                yield break;
            }
            if (GameManager.Instance.SoundManager != null)
            {
                GameManager.Instance.SoundManager.PlaySound(_setBoxSound);
                if (!string.IsNullOrEmpty(_lineSound))
                {
                    GameManager.Instance.SoundManager.PlaySound(_lineSound);
                }
            }
            DragBoxObjectView view = ViewContext.EntityContext.References.DragBoxObjectViews[dragBoxId];
            DragBoxEquipmentController controller = GameManager.Instance.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, view.PoolId);
            controller.Init(GameManager.Instance, view);
            controller.CachedTransform.SetParent(_placeContainer, false);
            _animatorController.SetTrigger(_animationTrigger);
            yield return new WaitForSeconds(_delayBeforeDispose);
            controller.Dispose();
        }

        public AtvExchangePalletContainer()
        {
        }
    }
}
