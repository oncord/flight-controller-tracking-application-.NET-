namespace FlightControllerTracker.Models
{
    public class AHRSData
    {
        public float Roll { get; set; }
        public float Pitch { get; set; }
        public float Yaw { get; set; }
        public float Altitude { get; set; }

        public float TargetRoll { get; set; }
        public float TargetPitch { get; set; }
        public float TargetYaw { get; set; }

        public override string ToString()
        {
            return $"Roll: {Roll}, Pitch: {Pitch}, Yaw: {Yaw}, Alt: {Altitude}, TgtRoll: {TargetRoll}, TgtPitch: {TargetPitch}, TgtYaw: {TargetYaw}";
        }
    }
}