// PORTED_CLASS: LdoeClient.Models.Squad.SquadLocationsModel
using System.Collections.Generic;
using System.Linq;
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.Autopass.AutopassLocationDescription;
using Models.Model.SquadLocationDescription;

namespace LdoeClient.Models.Squad
{
    public class SquadLocationsModel : ISquadLocationsModel
    {
        private readonly List<ISquadLocationModel> _locations;

        // PORTED_RVA: 0x895c120
        public IList<ISquadLocationModel> Locations => _locations.ToList();

        // PORTED_RVA: 0x895ba7c
        public SquadLocationsModel(IUpdater<IBattleCharacterEntity> updater, IBusinessMinimapModel businessMinimapModel, BusinessModel businessModel, Framework.Legacy.Core.Collection.IReadOnlyCollection<IAutopassLocationDescription> autopassLocationDescriptions)
        {
            _locations = new List<ISquadLocationModel>();
            foreach (ISquadLocationDescription squadLocation in updater.Entity.Context.References.Get<ISquadLocationDescription>("squad_locations"))
            {
                IAutopassLocationDescription autopass = autopassLocationDescriptions.FirstOrDefault(a => a.SquadLocation == squadLocation);
                _locations.Add(new SquadLocationModel(squadLocation, businessMinimapModel, autopass, businessModel));
            }
        }

        // PORTED_RVA: 0x895c168
        public void AddListeners()
        {
            foreach (ISquadLocationModel location in _locations)
            {
                ((SquadLocationModel)location).AddListeners();
            }
        }

        // PORTED_RVA: 0x895c2e4
        public void RemoveListeners()
        {
            foreach (ISquadLocationModel location in _locations)
            {
                ((SquadLocationModel)location).RemoveListeners();
            }
        }
    }
}
