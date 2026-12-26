// PORTED_CLASS: Assets.Core.Models.Builder.Building.GradableBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class GradableBuilding : Building<IGradableBuildingDescription>, IGradableBuilding, IBuilding, IEntity, IModel, ISerializableObject, IIdentified, ILocationObject, IUIdentified
    {
        private int _grade;

        // PORTED_RVA: 0x5eecc98
        public override int RotationIndex => 0;

        // PORTED_RVA: 0x5eecca0
        public override IBuildingDescription Description => CurrentGradeDescription;

        // PORTED_RVA: 0x5eecca4
        public IGradeDescription CurrentGradeDescription => _innerDescription.Grades[_grade];

        // PORTED_RVA: 0x5eecdc0
        public IGradableBuildingDescription GradableBuildingDescription => _innerDescription;

        // PORTED_RVA: 0x5eecdc8
        public IGradeDescription NextGradeDescription => _grade + 1 < _innerDescription.Grades.Count ? _innerDescription.Grades[_grade + 1] : null;

        // PORTED_RVA: 0x5eecfe4
        public int GradeIndex => _grade;

        // PORTED_RVA: 0x5ee0764
        public GradableBuilding(string guid, EntityContext context, IGradableBuildingDescription description, IDictionary<string, object> initNode)
            : base(guid, context, description, initNode)
        {
            _grade = initNode.GetInt("grade", 0);
        }

        // PORTED_RVA: 0x5eecfec
        public void Grade(IEntity player)
        {
            _grade++;
            CurrentGradeDescription.BuildPrice.Pay(player);
            CurrentGradeDescription.BuildReward.Award(player);
            ResetDamage();
            RebuildCommunications();
            CallChanged();
        }

        // PORTED_RVA: 0x5eed288
        public void SetGrade(int gradeIndex)
        {
            _grade = gradeIndex;
            ResetDamage();
            CallChanged();
        }

        // PORTED_RVA: 0x5eed300
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeCoords(writer);
            writer.NextValue();
            if (OnSerialize(writer))
            {
                writer.NextValue();
            }

            writer.WriteKeyValue("grade", _grade);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5eed580
        protected virtual bool OnSerialize(ISerializeWriter serializeWriter)
        {
            return false;
        }
    }
}
