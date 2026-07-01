using System;

namespace VBMG.Core
{
    public sealed class DeterministicRandom
    {
        private readonly Random _random;
        public int Seed { get; }

        public DeterministicRandom(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
        public float Next01() => (float)_random.NextDouble();
        public bool Chance(float probability) => Next01() < Math.Clamp(probability, 0f, 1f);
    }
}
