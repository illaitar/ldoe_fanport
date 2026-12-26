// PORTED_CLASS: Assets.Core.Any.BattlerHud.UiEffectItem
using Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Entity;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.BattlerHud
{
    public class UiEffectItem : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private StateGraphicColor _backgroundColorState;

        [SerializeField]
        private StateGraphicColor _imageColorState;

        [SerializeField]
        private Image _image;

        // PORTED_RVA: 0x53497b8
        public void Show(IEntity entity, UiEffectDescription description)
        {
            _root.SetSafeActive(true);
            _backgroundColorState.State = (int)description.BackgroundColorNumber.Generate(entity, entity.Context.Arguments);
            _imageColorState.State = (int)description.ImageColorNumber.Generate(entity, entity.Context.Arguments);
            _image.sprite = entity.Context.ModelView.LoadManager.GetSprite(description.IconId);
        }

        // PORTED_RVA: 0x5349ad4
        public void Hide()
        {
            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5349ae4
        public UiEffectItem()
        {
        }
    }
}
