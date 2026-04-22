namespace DesignHitCounter.Console
{
    internal class HitCounter
    {
        private const int FiveMinutesInSeconds = 300;

        private readonly int[] _hitTimes = new int[FiveMinutesInSeconds];
        private readonly int[] _hitCounts = new int[FiveMinutesInSeconds];

        public void Hit(int timestamp)
        {
            var index = timestamp % FiveMinutesInSeconds;
            if (_hitTimes[index] != timestamp)
            {
                _hitTimes[index] = timestamp;
                _hitCounts[index] = 1;
            }
            else
            {
                _hitCounts[index]++;
            }
        }

        public int GetHits(int timestamp)
        {
            var hitCount = 0;
            for (var i = 0; i < FiveMinutesInSeconds; i++)
            {
                if (timestamp - _hitTimes[i] < FiveMinutesInSeconds)
                {
                    hitCount += _hitCounts[i];
                }
            }
            return hitCount;
        }
    }
}
