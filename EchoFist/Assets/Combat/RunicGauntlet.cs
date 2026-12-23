namespace EchoFist.Combat
{
    public sealed class RunicGauntlet
    {
        readonly ThrustDetector detector = new ThrustDetector();
        float readyAt = float.NegativeInfinity;

        public void TrackingLost() => detector.Reset();

        // Always update hand state during cooldown to avoid queuing a held pose.
        public bool TryCast(float reach, float time)
        {
            if (!detector.Sample(reach, time) || time < readyAt) return false;
            readyAt = time + 0.6f;
            return true;
        }
    }
}
