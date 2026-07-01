using System;

namespace Vbmg.InSet.Core
{
    public sealed class DeterministicRandom
    {
        readonly Random random;
        public int Seed { get; }
        public DeterministicRandom(int seed){Seed=seed;random=new Random(seed);}
        public DeterministicRandom(string seed):this(StableHash(seed)){ }
        public int Range(int minInclusive,int maxExclusive)=>random.Next(minInclusive,maxExclusive);
        public int Next(int minInclusive,int maxExclusive)=>random.Next(minInclusive,maxExclusive);
        public float Next01()=>(float)random.NextDouble();
        public bool Chance(float probability)=>Next01()<Math.Clamp(probability,0f,1f);
        static int StableHash(string value){unchecked{var hash=17;foreach(var c in value??string.Empty)hash=hash*31+c;return hash;}}
    }
}
