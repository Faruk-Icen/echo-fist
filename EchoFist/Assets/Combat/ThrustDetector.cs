namespace EchoFist.Combat
{
    // Input is forward reach in metres relative to the headset.
    public sealed class ThrustDetector
    {
        const float Travel = 0.16f;
        const float Window = 0.25f;
        float start, startedAt, previousTime, peak;
        bool tracking, extended;

        public void Reset() => tracking = extended = false;

        public bool Sample(float reach, float time)
        {
            if (!float.IsFinite(reach) || !float.IsFinite(time))
            {
                Reset();
                return false;
            }
            if (!tracking || time < previousTime || time - previousTime > Window)
            {
                tracking = true;
                extended = false;
                start = reach;
                startedAt = previousTime = time;
                return false;
            }
            if (time == previousTime) return false;
            previousTime = time;
            if (extended)
            {
                if (reach > peak) peak = reach;
                if (peak - reach < 0.10f) return false;
                extended = false;
                start = reach;
                startedAt = time;
                return false;
            }
            if (reach <= start || time - startedAt > Window)
            {
                start = reach;
                startedAt = time;
                return false;
            }
            if (reach - start < Travel) return false;
            peak = reach;
            extended = true;
            return true;
        }
    }
}
