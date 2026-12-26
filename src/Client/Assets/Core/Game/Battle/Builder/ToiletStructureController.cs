// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ToiletStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ToiletStructureController : global::Assets.Core.Game.Battle.Builder.DecorationStructureController
    {
        public global::Assets.Core.Game.Battle.Builder.ToiletDoorController DoorController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;

        // PORTED_RVA: 0x4c48914
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return !IsSiege || !Building.IsBroken;
        }

        // PORTED_RVA: 0x4c489dc
        protected override void AttachActualProperties(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            base.AttachActualProperties(building);
            _usePoint = building.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("use_point");
            _usePoint.UpdateProperty += OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4c48b50
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4c48b74
        protected override void DetachActualProperties()
        {
            base.DetachActualProperties();
            if (_usePoint == null)
            {
                return;
            }

            _usePoint.Value = OnUpdateUsePoint();
            _usePoint.UpdateProperty -= OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4c48c58
        public ToiletStructureController()
        {
        }
    }
}
