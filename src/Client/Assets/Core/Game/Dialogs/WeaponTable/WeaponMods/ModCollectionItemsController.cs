// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.ModCollectionItemsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.WeaponModules.View;
using Extensions;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class ModCollectionItemsController : ControllerBase
    {
        public List<ModCollectionItemController> ModCollectionItems;
        private GameManager _manager;

        // PORTED_RVA: 0x4dc12f4
        public void Init(GameManager manager, string modeId)
        {
            _manager = manager;
            WeaponModuleView view = manager.References.WeaponModuleView[modeId];
            BuildingCollection collection = manager.Player.Collections.Get<BuildingCollection>(view.PlayerCollectionId);
            int index = 0;
            foreach (KeyValuePair<string, IntPrivate> pair in collection.Amounts)
            {
                ModCollectionItems[index].Init(manager, collection, pair.Key);
                index++;
            }

            while (index < ModCollectionItems.Count)
            {
                ModCollectionItems[index].Dispose();
                index++;
            }

            CallInited();
        }

        // PORTED_RVA: 0x4dc2e0c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
            foreach (ModCollectionItemController item in ModCollectionItems)
            {
                item.Dispose();
            }

            CallDisposed();
        }

        // PORTED_RVA: 0x4dc2f7c
        public ModCollectionItemsController()
        {
        }
    }
}
