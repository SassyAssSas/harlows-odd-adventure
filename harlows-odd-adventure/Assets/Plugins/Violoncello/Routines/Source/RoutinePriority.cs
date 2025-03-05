namespace Violoncello.Routines {
    public readonly struct RoutinePriority {
        internal readonly bool InsertLast { get; }
        internal readonly bool InsertFirst { get; }
        internal readonly int Index { get; }

        public static RoutinePriority First => new(true, false, default);
        public static RoutinePriority Last => new(false, true, default);

        public RoutinePriority(int index) {
            InsertFirst = false;
            InsertLast = false;
            Index = index;
        }

        internal RoutinePriority(bool insertFirst, bool insertLast, int index) {
            InsertFirst = insertFirst;
            InsertLast = insertLast;
            Index = index;
        }
    }
}
