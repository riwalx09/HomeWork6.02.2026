namespace SmartHomeApp
{

    public class StereoOnWithCDCommand : ICommand
    {
        private readonly Stereo _stereo;
        private readonly int _volume;

        public StereoOnWithCDCommand(Stereo stereo, int volume = 10)
        {
            _stereo = stereo;
            _volume = volume;
        }

        public void Execute()
        {
            _stereo.TurnOn();
            _stereo.SetCD();
            _stereo.SetVolume(_volume);
        }
    }
}