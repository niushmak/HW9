using composite.base;

namespace composite.components
{
    public class file : filesystemcomponent
    {
        private string label;
        private int size;

        public file(string label, int size)
        {
            this.label = label;
            this.size = size;
        }

        public override string name => label;

        public override int getsize()
        {
            return size;
        }

        public override void display(int depth)
        {
            Console.WriteLine(new string('-', depth) + label + " (" + size + "kb)");
        }
    }
}