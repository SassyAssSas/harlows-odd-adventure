namespace Violoncello.Harlow.Gameplay {
    public interface IAttackObjectState<T> {
        public abstract void Apply(T obj);
    }
}
