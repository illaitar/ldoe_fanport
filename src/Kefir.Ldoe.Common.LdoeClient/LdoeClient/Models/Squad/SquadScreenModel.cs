// PORTED_CLASS: LdoeClient.Models.Squad.SquadScreenModel
using System;

namespace LdoeClient.Models.Squad
{
    public class SquadScreenModel : ISquadScreenModel
    {
        private SquadScreenPage _currentPage;

        // PORTED_RVA: 0x89619a4
        public event Action PageChanged;

        // PORTED_RVA: 0x8961b08
        public SquadScreenPage CurrentPage => _currentPage;

        // PORTED_RVA: 0x8961adc
        public void SetPage(SquadScreenPage page)
        {
            SquadScreenPage prev = _currentPage;
            _currentPage = page;
            if (prev != page)
            {
                PageChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8961b10
        public SquadScreenModel()
        {
        }
    }
}
