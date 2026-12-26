// PORTED_CLASS: LdoeClient.Models.Squad.SquadStartCheckModel
using Framework.Legacy.Resource.Renewable;

namespace LdoeClient.Models.Squad
{
    public class SquadStartCheckModel : ISquadStartCheckModel
    {
        private readonly ISquadModel _squadModel;
        private readonly ISquadMembersModel _squadMembersModel;
        private readonly IUserModel _userModel;

        // PORTED_RVA: 0x89621b0
        public bool IsStartAvailable => GetStartError() == SquadStartError.None;

        // PORTED_RVA: 0x89621c8
        public SquadStartError StartError => GetStartError();

        // PORTED_RVA: 0x8961b18
        public SquadStartCheckModel(ISquadModel squadModel, ISquadMembersModel squadMembersModel, IUserModel userModel)
        {
            _squadModel = squadModel;
            _squadMembersModel = squadMembersModel;
            _userModel = userModel;
        }

        // PORTED_RVA: 0x8961b78
        private SquadStartError GetStartError()
        {
            ISquadLocationModel hostLocation = _squadModel.HostLocation;
            int squadSize = _squadMembersModel.Count + 1;
            if (squadSize > hostLocation.Description.SquadSize)
            {
                return SquadStartError.SquadMembersOverflow;
            }

            if (_squadModel.HostLocation.Description.FullSquadRequired && squadSize < hostLocation.Description.SquadSize)
            {
                return SquadStartError.FullSquadRequired;
            }

            if (_userModel.Resources.Get<RenewableResource>("sync_energy").Amount < hostLocation.Description.EnergyPrice)
            {
                return SquadStartError.NotEnoughEnergy;
            }

            return SquadStartError.None;
        }
    }
}
