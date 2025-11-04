namespace facade.subsystems
{
    public class audiosystem
    {
        private int volume = 5;

        public void poweron()
        {
            Console.WriteLine("audio system is on");
        }

        public void poweroff()
        {
            Console.WriteLine("audio system is off");
        }

        public void setvolume(int level)
        {
            volume = level;
            Console.WriteLine("volume set to " + volume);
        }
    }
}