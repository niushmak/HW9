using composite.components;

namespace composite.client
{
    public class compositedemo
    {
        public static void run()
        {
            var doc = new directory("documents");
            var img = new directory("images");
            var root = new directory("root");

            var f1 = new file("notes.txt", 12);
            var f2 = new file("report.pdf", 45);
            var f3 = new file("cat.png", 30);
            var f4 = new file("dog.jpg", 28);

            doc.add(f1);
            doc.add(f2);
            img.add(f3);
            img.add(f4);

            root.add(doc);
            root.add(img);

            root.display(0);
        }
    }
}