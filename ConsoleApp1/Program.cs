using ConsoleApp1;
using System;
using System.Timers;
using System.Diagnostics;
Stopwatch sw = new Stopwatch();
int t = 100000;
int size = 1000;
Set[] sets = new Set[size];
Set[] sets2 = new Set[size];
for (int i = 0; i < size; i++)
{
    sets[i] = new Set(t);
    sets2[i] = new Set(t);
}

int[] N = new int[size];

for (int i = 0; i < size; i++)
{
    N[i] = new Random().Next(0, t * 64);
}
bool j;
sw.Start();
/*for (int i = 0; i < size; i++)
{
    j = sets[i].IsSubset(N[i]);
}*/
for (int i = 0; i < size; i++)
{
    sets[i].Union(sets2[i]);
}
sw.Stop();
Console.WriteLine($"{sw.ElapsedMilliseconds} мс");

sw.Start();
sw.Stop();
Console.ReadKey();