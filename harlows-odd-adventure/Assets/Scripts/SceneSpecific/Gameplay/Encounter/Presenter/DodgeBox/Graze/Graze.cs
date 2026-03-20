namespace Violoncello.Harlow.Gameplay {
    public abstract class Graze : PixelPerfectMonobehaviour {
        public abstract bool IsEnabled { get; set; }
        public abstract void TryGraze();
    }
}
