// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SiegeModeRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class SiegeModeRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x4777a5c
        public string Mode { get; }

        // PORTED_RVA: 0x4777a64
        public SiegeModeRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Mode = global::Extensions.RawNodeExtension.GetString(descrNode, "mode", string.Empty);
        }

        // PORTED_RVA: 0x4777b14
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Users.LocationModel location = entity as global::Assets.Core.Models.Users.LocationModel
                ?? arguments?.GetEntity("location") as global::Assets.Core.Models.Users.LocationModel
                ?? entity.Context.Location;
            if (location == null)
            {
                return false;
            }
            return location.SiegeMode == Mode;
        }

        // PORTED_RVA: 0x4777cc8
        public override bool Validate(global::Client.Models.References.References references, global::Assets.Core.Models.ReferencesLogFunc logFunc, global::System.Collections.Generic.IDictionary<string, object> args)
        {
            foreach (global::Assets.Core.Models.Location.LocationDescription location in references.Locations.Values)
            {
                if (HasMode(location))
                {
                    return true;
                }
            }

            logFunc(this, "Siege mode '" + Mode + "' is not a default_siege_mode or a siege_modes mode of any location");
            return false;

            // PORTED_RVA: 0x4778088
            bool HasMode(global::Assets.Core.Models.Location.LocationDescription location)
            {
                if (location.DefaultSiegeMode == Mode)
                {
                    return true;
                }

                foreach (global::Assets.Core.Models.Location.SiegeModeDescription siegeMode in location.SiegeModes)
                {
                    if (siegeMode.Mode == Mode)
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}
