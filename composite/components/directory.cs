using composite.base;

namespace composite.components
{
    public class directory : filesystemcomponent
    {
        private string label;
        private List<filesystemcomponent> items = new();

        public directory(string label)
        {
            this.label = label;
        }

        public override string name => label;

        public override int getsize()
        {
            return items.Sum(x => x.getsize());
        }

        public override void display(int depth)
        {
            Console.WriteLine(new string('-', depth) + label + " [" + getsize() + "kb]");
            foreach (var item in items)
            {
                item.display(depth + 2);
            }
        }

        public void add(filesystemcomponent item)
        {
            if (!items.Contains(item))
            {
                items.Add(item);
            }
        }

        public void remove(filesystemcomponent item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
            }
        }
    }
}