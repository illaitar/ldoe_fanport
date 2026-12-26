// PORTED_CLASS: Assets.Core.Models.Randoms.RandomModel
using System;
using Assets.Core.Manager;

namespace Assets.Core.Models.Randoms
{
    public abstract class RandomModel : IRandomModel
    {
        private int _seed;

        // PORTED_RVA: 0x5c4ad58
        public string Id { get; }

        // PORTED_RVA: 0x5c4ad60
        public int Seed => _seed;

        // PORTED_RVA: 0x5c4ad68
        protected RandomModel(string id, int seed)
        {
            Id = id;
            if (seed == 0)
            {
                seed = UnityEngine.Random.Range(1, 50000);
            }
            _seed = seed;
        }

        public abstract void ActivateTempState();

        protected abstract int GetActiveSeed();

        protected abstract void NextSeed();

        // PORTED_RVA: 0x5c4adbc
        protected void SetSeed(int seed)
        {
            _seed = seed;
            CryptoManager.SetDirty();
        }

        public abstract void DeactivateTempState(bool saveSeedIsRequired);

        // PORTED_RVA: 0x5c4ae98
        public float GetValue01()
        {
            return (float)GetDouble(true) + 0f;
        }

        // PORTED_RVA: 0x5c4aeec
        public int FromRange(int min, int max, bool incSeed = true)
        {
            return GetInt(max - min, incSeed) + min;
        }

        // PORTED_RVA: 0x5c4afd4
        public double FromRange(double min, double max, bool incSeed = true)
        {
            return (max - min) * GetDouble(incSeed) + min;
        }

        // PORTED_RVA: 0x5c4aeb8
        public float FromRange(float min, float max, bool incSeed = true)
        {
            return (float)(GetDouble(incSeed) * (max - min)) + min;
        }

        // PORTED_RVA: 0x5c4b000
        private double GetDouble(bool incSeed = false)
        {
            if (incSeed)
            {
                NextSeed();
            }
            return ((long)(Math.Sin(GetActiveSeed()) * 4294967296.0) & 0xffff) / 65536.0;
        }

        // PORTED_RVA: 0x5c4af0c
        private int GetInt(int max, bool incSeed = false)
        {
            if (max < 0)
            {
                throw new ArgumentOutOfRangeException("max", max, "max must be >= 0");
            }
            return (int)(GetDouble(incSeed) * max);
        }
    }
}
