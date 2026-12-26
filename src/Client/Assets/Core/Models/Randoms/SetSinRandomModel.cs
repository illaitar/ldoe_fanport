// PORTED_CLASS: Assets.Core.Models.Randoms.SetSinRandomModel
namespace Assets.Core.Models.Randoms
{
    public class SetSinRandomModel : RandomModel
    {
        private int _tempSeed;

        // PORTED_RVA: 0x5c4bbfc
        public SetSinRandomModel(string id, int seed) : base(id, seed)
        {
            _tempSeed = Seed;
        }

        // PORTED_RVA: 0x5c4bc18
        public override void ActivateTempState()
        {
        }

        // PORTED_RVA: 0x5c4bc1c
        protected override int GetActiveSeed()
        {
            return _tempSeed;
        }

        // PORTED_RVA: 0x5c4bc24
        public override void DeactivateTempState(bool saveSeedIsRequired)
        {
            if (saveSeedIsRequired)
            {
                SetSeed(_tempSeed);
            }
            else
            {
                _tempSeed = Seed;
            }
        }

        // PORTED_RVA: 0x5c4bc3c
        protected override void NextSeed()
        {
            _tempSeed++;
        }
    }
}
