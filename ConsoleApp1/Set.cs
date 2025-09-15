using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Set
    {
        Random rnd = new Random();
        private ulong[] set;
        public Set(int t)
        {
            set = new ulong[t];
            for (int i = 0; i < t; i++)
            {
                set[i] = ((ulong)rnd.Next(0, int.MaxValue) << 33) + ((ulong)rnd.Next(0, int.MaxValue) << 2) + (ulong)rnd.Next(0, 4);
            }
        }
        
        public void Print()
        {
            foreach (var i in set)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();
        }

        public void Insert(int N)
        {
            int i = N & 63;
            int j = N >> 6;
            set[j] = set[j] | (1UL << i);
        }
        public void Delete(int N)
        {
            int i = N & 63;
            int j = N >> 6;
            set[j] = set[j] & ~(1UL << i);
        }

        public bool Search(int N)
        {
            int i = N & 63;
            int j = N >> 6;
            return (set[j] & (1UL << i)) != 0;
        }
        public void Clear()
        {
            for (int i = 0; i < set.Length; i++)
            {
                set[i] = 0;
            }
        }

        public void Union(Set set2)
        {
            ulong[] Set = new ulong[Math.Max(set.Length, set2.set.Length)];
            for (int i = 0; i < Set.Length; i++)
            {
                Set[i] = set[i];
            }
            for (int i = 0; i < set2.set.Length; i++)
            {
                Set[i] = Set[i] | set2.set[i];
            }
            set = Set;
        }
        public void Intersection(Set set2)
        {
            ulong[] Set = new ulong[Math.Max(set.Length, set2.set.Length)];
            for (int i = 0; i < Set.Length; i++)
            {
                Set[i] = set[i];
            }
            for (int i = 0; i < set2.set.Length; i++)
            {
                Set[i] = Set[i] & set2.set[i];
            }
            set = Set;
        }
        public void SetDifference(Set set2)
        {
            ulong[] Set = new ulong[Math.Max(set.Length, set2.set.Length)];
            for (int i = 0; i < Set.Length; i++)
            {
                Set[i] = set[i];
            }
            for (int i = 0; i < set2.set.Length; i++)
            {
                Set[i] = Set[i] & ~set2.set[i];
            }
            set = Set;
        }


        public void SymDifference(Set set2)
        {
            ulong[] Set = new ulong[Math.Max(set.Length, set2.set.Length)];
            for (int i = 0; i < Set.Length; i++)
            {
                Set[i] = set[i];
            }
            for (int i = 0; i < set2.set.Length; i++)
            {
                Set[i] = Set[i] ^ set2.set[i];
            }
            set = Set;
        }

        public bool IsSubset(Set set2)
        {
            for (int i = 0; i < set.Length; i++)
            {
                if ((set[i] & set2.set[i]) != set[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
