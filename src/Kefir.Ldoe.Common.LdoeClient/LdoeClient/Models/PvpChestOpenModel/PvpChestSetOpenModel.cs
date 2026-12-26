// PORTED_CLASS: LdoeClient.Models.PvpChestOpenModel.PvpChestSetOpenModel
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle;

namespace LdoeClient.Models.PvpChestOpenModel
{
    public class PvpChestSetOpenModel : IPvpChestOpenModel, IPvpChestSetOpenModel
    {
        private readonly IWorldBattleCharactersModel _model;
        private readonly INow _now;
        private IClientTagModel _openTag;
        private long _openTs;

        // PORTED_RVA: 0x8977af0
        public IClientTagModel OpenTag => _openTag;

        // PORTED_RVA: 0x8977af8
        public long OpenTs => _openTs;

        // PORTED_RVA: 0x89778a4
        public PvpChestSetOpenModel(IWorldBattleCharactersModel model, INow now)
        {
            _model = model;
            _now = now;
        }

        // PORTED_RVA: 0x89778e8
        public void SetOpenEntityIndex(int index)
        {
            if (!_model.TryGetCharacter(index.ToString(), out var character))
            {
                _openTag = null;
                _openTs = 0L;
                return;
            }

            _openTag = character.TagModel;
            _openTs = (long)_now.Get;
        }
    }
}
