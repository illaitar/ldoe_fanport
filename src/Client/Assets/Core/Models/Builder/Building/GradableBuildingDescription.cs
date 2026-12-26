// PORTED_CLASS: Assets.Core.Models.Builder.Building.GradableBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building.ServerIntegration;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class GradableBuildingDescription : Models.Description.Description, IGradableBuildingDescription, IDescription, IIdentified
    {
        private readonly IList<IGradeDescription> _grades;
        private readonly IRequirement _gradeUpRequirement;

        // PORTED_RVA: 0x5eed588
        public IList<IGradeDescription> Grades => _grades;

        // PORTED_RVA: 0x5eed590
        public IRequirement GradeUpRequirement => _gradeUpRequirement;

        // PORTED_RVA: 0x5eed598
        public IServerBuildingAdapter ServerBuildingAdapter => _grades[0].ServerBuildingAdapter;

        // PORTED_RVA: 0x5eed6b4
        public GradableBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _grades = new List<IGradeDescription>();
            foreach (string gradeId in descrNode.GetStringList("grades"))
            {
                _grades.Add(References.Instance.Grades[gradeId]);
            }

            _gradeUpRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("grade_up_requirement"));
        }
    }
}
