
using System;
using System.Collections.Generic;

namespace _Project.Core
{
    public static class HashSetExtensions
    {
        public static int FirstFree(this HashSet<int> hashSet)
        {
            return hashSet.GetCustomFirstFree(0, Int32.MaxValue);
        }
        
        public static int FirstFreeByMin(this HashSet<int> hashSet)
        {
            return hashSet.GetCustomFirstFree(int.MinValue, int.MaxValue);
        }

        public static int GetCustomFirstFree(this HashSet<int> hashSet, int min, int max)
        {
            for (int i = min; i < max; i++)
            {
                if (hashSet.Contains(i) == false)
                    return i;
            }

            return 0;
        }
    }
}