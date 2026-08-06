extern alias study;
using System;
using study::System.Collections.Generic;

var pq = new PriorityQueue<string, int>();
pq.Enqueue("low", 3);
pq.Enqueue("high", 1);
pq.Enqueue("mid", 2);
while (pq.Count > 0)
    Console.WriteLine(pq.Dequeue());

var od = new OrderedDictionary<string, int>();
od["b"] = 2;
od["a"] = 1;
foreach (var kvp in od)
    Console.WriteLine($"{kvp.Key}={kvp.Value}");

var ss = new SortedSet<int> { 5, 1, 3 };
Console.WriteLine(string.Join(",", ss));
