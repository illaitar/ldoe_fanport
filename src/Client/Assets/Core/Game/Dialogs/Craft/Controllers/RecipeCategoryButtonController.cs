// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.RecipeCategoryButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class RecipeCategoryButtonController : ControllerBase
    {
        [SerializeField]
        private RecipeCategoryButtonContainer _container;

        // PORTED_RVA: 0x521f268
        // PORTED_RVA: 0x521f318
        public event Action<RecipeCategoryButtonController> Selected;

        public RecipeCategoryDescription Description
        {
            // PORTED_RVA: 0x521f3c8
            get;
            // PORTED_RVA: 0x521f3d0
            private set;
        }

        // PORTED_RVA: 0x521f3d8
        public void Init(GameManager manager, RecipeCategoryDescription description)
        {
            Description = description;
            _container.SetIcon(manager.LoadManager.GetSprite(description.Icon));
            _container.SetEnabledState(false);
            Attach();
        }

        // PORTED_RVA: 0x521f544
        public void SetEnabledState(bool isEnabled)
        {
            _container.SetEnabledState(isEnabled);
        }

        // PORTED_RVA: 0x521f4ac
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnButtonClicked);
        }

        // PORTED_RVA: 0x521f570
        private void OnButtonClicked()
        {
            Selected(this);
        }

        // PORTED_RVA: 0x521f594
        private void Detach()
        {
            _container.Button.onClick.RemoveListener(OnButtonClicked);
        }

        // PORTED_RVA: 0x521f62c
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x521f794
        public RecipeCategoryButtonController()
        {
        }
    }
}
