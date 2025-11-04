namespace facade.subsystems
{
    public class tv
    {
        public void poweron()
        {
            Console.WriteLine("tv is on");
        }

        public void poweroff()
        {
            Console.WriteLine("tv is off");
        }

        public void setchannel(int number)
        {
            Console.WriteLine("tv channel set to " + number);
        }

        public void setaudioinput()
        {
            Console.WriteLine("tv audio input selected");
        }
    }
}