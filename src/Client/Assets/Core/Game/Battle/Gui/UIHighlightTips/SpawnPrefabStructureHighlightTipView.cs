// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabStructureHighlightTipView
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class SpawnPrefabStructureHighlightTipView : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipView<global::Assets.Core.Game.Battle.BehaviourNodeSpawnPrefabActionDescription>
    {
        private global::UnityEngine.GameObject _highlight;

        // PORTED_RVA: 0x4c87008
        public SpawnPrefabStructureHighlightTipView(global::Assets.Core.Game.Battle.BehaviourNodeSpawnPrefabActionDescription highlightDescription, global::Assets.Core.Models.Entity.EntityContext context)
            : base(highlightDescription, context)
        {
        }

        // PORTED_RVA: 0x4c87068
        // PORTED_RVA: 0x4c871b8
        protected override async void OnShow()
        {
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel model = _context.ModelView.SpawnPrefabHighlightTipModelView.SpawnPrefabHighlightTipModel;
            if (model == null)
            {
                return;
            }

            global::UnityEngine.GameObject prefab = await _context.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetAsync<global::UnityEngine.GameObject>(model.Description.PrefabAddressable);
            _highlight = global::UnityEngine.Object.Instantiate(prefab, model.Description.Position, global::UnityEngine.Quaternion.Euler(model.Description.Rotation));
        }

        // PORTED_RVA: 0x4c8710c
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4c87110
        private void InnerDispose()
        {
            if (_highlight == null)
            {
                return;
            }

            global::UnityEngine.Object.Destroy(_highlight);
            _highlight = null;
        }

        // PORTED_RVA: 0x4c871b0
        protected override void OnHide()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4c871b4
        protected override void OnDispose()
        {
            InnerDispose();
        }
    }
}
