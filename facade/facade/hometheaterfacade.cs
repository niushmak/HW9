using facade.subsystems;

namespace facade.facade
{
    public class hometheaterfacade
    {
        private tv screen;
        private audiosystem sound;
        private dvdplayer disc;
        private gameconsole box;

        public hometheaterfacade(tv t, audiosystem a, dvdplayer d, gameconsole g)
        {
            screen = t;
            sound = a;
            disc = d;
            box = g;
        }

        public void watchmovie()
        {
            screen.poweron();
            sound.poweron();
            sound.setvolume(7);
            disc.play();
        }

        public void endmovie()
        {
            disc.stop();
            sound.poweroff();
            screen.poweroff();
        }

        public void playgame()
        {
            screen.poweron();
            sound.poweron();
            box.poweron();
            box.startgame();
        }

        public void listenmusic()
        {
            screen.poweron();
            sound.poweron();
            screen.setaudioinput();
            sound.setvolume(6);
        }

        public void setvolume(int level)
        {
            sound.setvolume(level);
        }
    }
}