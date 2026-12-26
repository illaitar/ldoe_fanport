// PORTED_CLASS: Assets.Core.Models.Builder.Building.FurnitureBuilding`1
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public abstract class FurnitureBuilding<T> : Building<T>, IFurnitureBuilding, IBuilding, IEntity, IModel, ISerializableObject, IIdentified, ILocationObject, IUIdentified where T : IFurnitureBuildingDescription
    {
        protected readonly IntProperty _rotation;

        // PORTED_RVA: 0x6bdcf08
        public override int RotationIndex => _rotation.Value;

        // PORTED_RVA: 0x6bdcf24
        public override IBuildingDescription Description => _innerDescription;

        // PORTED_RVA: 0x6bdcf2c
        public IFurnitureBuildingDescription FurnitureDescription => _innerDescription;

        // PORTED_RVA: 0x6bdcf34
        public bool IsSolid => !_innerDescription.IsLittle && !_isBroken.Value;

        // PORTED_RVA: 0x6bdd004
        protected FurnitureBuilding(string guid, EntityContext context, T description, IDictionary<string, object> initNode)
            : base(guid, context, description, initNode)
        {
            _rotation = AddProperty("rotation", new IntProperty(initNode.GetInt("rotation", 0)));
            _rotation.Changed += OnRotationChanged;
        }

        // PORTED_RVA: 0x6bdd16c
        private void OnRotationChanged(IProperty property)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x6bdd188
        protected void SerializeRotation(ISerializeWriter writer)
        {
            writer.WriteKeyValue("rotation", _rotation);
        }

        // PORTED_RVA: 0x6bdd250
        public virtual void Attach()
        {
        }

        // PORTED_RVA: 0x6bdd254
        public virtual void Detach()
        {
        }

        // PORTED_RVA: 0x6bdd258
        public virtual bool CheckNothingInside()
        {
            return _innerDescription.NothingInsideRequirement.Check(this, Context.Arguments);
        }

        // PORTED_RVA: 0x6bdd390
        public virtual bool CheckBroken(IEntity location)
        {
            return false;
        }

        // PORTED_RVA: 0x6bdd398
        public override void DamageBuilding(Player player, LocationModel location, int amount, bool isAwardSiegeReward = true, string damageSource = "", string toolId = "")
        {
            if (!_innerDescription.DamageRequirement.Check(this) || _isBroken.Value)
            {
                return;
            }

            base.DamageBuilding(player, location, amount, isAwardSiegeReward, damageSource, toolId);
        }

        // PORTED_RVA: 0x6bdd54c
        public T GetDescription()
        {
            return _innerDescription;
        }

        public abstract void CreationInit();
    }
}
