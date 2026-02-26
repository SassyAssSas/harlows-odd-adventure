namespace Violoncello.Harlow.Gameplay.Encounters {
    public class TimeBank {
        public float Time { get; private set; }
        public bool HasTimeLeft => Time > 0;

        public TimeBank(float time) {
            Time = time;
        }

        public float ExtractInterpolationValue(float time) {
            if (time <= Time) {
                Time -= time;
                return 1f;
            }

            var t = Time / time;
            Time = 0f;
            return t;
        }
    }
}
