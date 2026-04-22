using DesignHitCounter.Console;

HitCounter hitCounter = new HitCounter();
hitCounter.Hit(1);                          // hit at timestamp 1.
hitCounter.Hit(2);                          // hit at timestamp 2.
hitCounter.Hit(3);                          // hit at timestamp 3.
Console.WriteLine(hitCounter.GetHits(4));   // get hits at timestamp 4, return 3.
hitCounter.Hit(300);                        // hit at timestamp 300.
Console.WriteLine(hitCounter.GetHits(300)); // get hits at timestamp 300, return 4.
Console.WriteLine(hitCounter.GetHits(301)); // get hits at timestamp 301, return 3.