using facade.subsystems;
using facade.facade;

namespace facade.client
{
    public class facadedemo
    {
        public static void run()
        {
            var t = new tv();
            var a = new audiosystem();
            var d = new dvdplayer();
            var g = new gameconsole();

            var center = new hometheaterfacade(t, a, d, g);

            center.watchmovie();
            center.setvolume(9);
            center.endmovie();

            Console.WriteLine();

            center.playgame();

            Console.WriteLine();

            center.listenmusic();
        }
    }
}