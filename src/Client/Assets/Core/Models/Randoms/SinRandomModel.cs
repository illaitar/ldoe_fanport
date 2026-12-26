// PORTED_CLASS: Assets.Core.Models.Randoms.SinRandomModel
namespace Assets.Core.Models.Randoms
{
    public class SinRandomModel : RandomModel
    {
        private bool _isTempState;
        private int _tempSeed;

        // PORTED_RVA: 0x5c4bc4c
        public SinRandomModel(string id, int seed) : base(id, seed)
        {
            _tempSeed = Seed;
        }

        // PORTED_RVA: 0x5c4bc68
        public override void ActivateTempState()
        {
            _isTempState = true;
            _tempSeed = Seed;
        }

        // PORTED_RVA: 0x5c4bc7c
        protected override int GetActiveSeed()
        {
            return _isTempState ? _tempSeed : Seed;
        }

        // PORTED_RVA: 0x5c4bc98
        public override void DeactivateTempState(bool saveSeedIsRequired)
        {
            _isTempState = false;
            if (saveSeedIsRequired)
            {
                SetSeed(_tempSeed);
            }
        }

        // PORTED_RVA: 0x5c4bcac
        protected override void NextSeed()
        {
            if (_isTempState)
            {
                _tempSeed++;
            }
            else
            {
                SetSeed(Seed + 1);
            }
        }
    }
}
