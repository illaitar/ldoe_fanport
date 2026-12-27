// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.NewPuppy.ColorSelectorItemController
using System;
using Assets.Core.Manager;
using Assets.Core.Models.PetColor.View;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Pets.NewPuppy
{
    public class ColorSelectorItemController : ControllerBase
    {
        public ColorSelectorItemContainer Container;
        private string _color;

        // PORTED_RVA: 0x4eed914, 0x4eed9c4
        public event Action<string> OnColorSelected;

        // PORTED_RVA: 0x4eeda74
        public void Init(GameManager manager, string color, bool rare)
        {
            _color = color;
            PetColorViewDescription colorView = manager.References.PetColorsView[color];
            if (Container.CheckBoxMark != null)
            {
                Container.CheckBoxMark.SetActive(false);
            }

            Container.Title.text = LocalizationManager.GetTermTranslation(colorView.DescriptionText, true);
            Container.Icon.sprite = manager.LoadManager.GetSprite(colorView.ColorIconId);
            if (Container.RarityMark != null)
            {
                Container.RarityMark.SetSafeActive(rare);
            }

            if (Container.Selection != null)
            {
                Container.Selection.SetSafeActive(false);
            }

            if (Container.Button != null)
            {
                Container.Button.onClick.AddListener(OnButtonClicked);
            }
        }

        // PORTED_RVA: 0x4eedd60
        private void OnButtonClicked()
        {
            OnColorSelected?.Invoke(_color);
        }

        // PORTED_RVA: 0x4eedd80
        public override void Dispose()
        {
            if (Container.Button != null)
            {
                Container.Button.onClick.RemoveListener(OnButtonClicked);
            }
        }

        // PORTED_RVA: 0x4eede68
        public void SetSelected()
        {
            if (Container.CheckBoxMark != null)
            {
                Container.CheckBoxMark.SetActive(true);
            }

            if (Container.Selection != null)
            {
                Container.Selection.SetSafeActive(true);
            }

            if (Container.ShowAnimation != null)
            {
                Container.ShowAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4eedf90
        public void ResetSelected()
        {
            if (Container.CheckBoxMark != null)
            {
                Container.CheckBoxMark.SetActive(false);
            }

            if (Container.Selection != null)
            {
                Container.Selection.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4eee070
        public ColorSelectorItemController()
        {
        }
    }
}
