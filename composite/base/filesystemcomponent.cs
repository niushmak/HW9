namespace composite.base
{
    public abstract class filesystemcomponent
    {
        public abstract string name { get; }
        public abstract int getsize();
        public abstract void display(int depth);
    }
}