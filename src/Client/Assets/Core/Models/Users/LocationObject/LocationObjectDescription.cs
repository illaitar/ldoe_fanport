// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationObjectDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.ObjectComponents;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationObjectDescription : TypedDescription
    {
        // PORTED_RVA: 0x607940c
        public List<string> EnterResolversIds { get; }

        // PORTED_RVA: 0x6079414
        public List<string> ExitResolversIds { get; }

        // PORTED_RVA: 0x607941c
        public List<string> UseResolverIds { get; }

        // PORTED_RVA: 0x6079424
        public List<string> AttackResolverIds { get; }

        // PORTED_RVA: 0x607942c
        public List<string> AttackSelectCheckers { get; }

        // PORTED_RVA: 0x6079434
        public List<string> AttackCheckers { get; }

        // PORTED_RVA: 0x607943c
        public List<string> UseSelectCheckers { get; }

        // PORTED_RVA: 0x6079444
        public float UsePriority { get; }

        // PORTED_RVA: 0x607944c
        public string DistanceChecker { get; }

        // PORTED_RVA: 0x6079454
        public float ImpactDamageModifier { get; }

        // PORTED_RVA: 0x607945c
        public List<string> PreEnterResolversIds { get; }

        // PORTED_RVA: 0x6079464
        public List<string> StayResolversIds { get; }

        // PORTED_RVA: 0x607946c
        public Descriptions<IObjectComponentDescription> Components { get; }

        // PORTED_RVA: 0x6079474
        public bool PutOnTheGround { get; }

        // PORTED_RVA: 0x6074f90
        public LocationObjectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EnterResolversIds = descrNode.GetStringList("enter");
            PreEnterResolversIds = descrNode.GetStringList("pre_enter");
            StayResolversIds = descrNode.GetStringList("stay");
            ExitResolversIds = descrNode.GetStringList("exit");
            UseResolverIds = descrNode.GetStringList("use");
            AttackResolverIds = descrNode.GetStringList("attack");
            UseSelectCheckers = descrNode.GetStringList("use_select_checkers");
            UsePriority = descrNode.GetFloat("use_priority", 1f);
            AttackCheckers = descrNode.GetStringList("attack_checkers");
            AttackSelectCheckers = descrNode.GetStringList("attack_select_checkers");
            DistanceChecker = descrNode.GetString("distance_checker", "distance_move_to_bounds");
            ImpactDamageModifier = descrNode.GetFloat("impact_damage_modifier", 1f);
            Components = CreateComponentDescriptions(descrNode.TryGetNode("components"));
            PutOnTheGround = descrNode.GetBool("put_on_the_ground", false);
        }

        // PORTED_RVA: 0x607947c
        private static Descriptions<IObjectComponentDescription> CreateComponentDescriptions(IDictionary<string, object> descrNode)
        {
            Descriptions<IObjectComponentDescription> descriptions = new Descriptions<IObjectComponentDescription>();
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                string componentId = pair.Value.ToString();
                descriptions.Add(pair.Key, References.Instance.LocationObjectComponents[componentId]);
            }

            return descriptions;
        }
    }
}
