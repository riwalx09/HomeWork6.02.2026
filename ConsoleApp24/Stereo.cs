using System;

namespace SmartHomeApp
{

    public class Stereo
    {
        private readonly string _location;

        public Stereo(string location)
        {
            _location = location;
        }

        public void TurnOn()
        {
            Console.WriteLine($"Стереосистема включена.");
        }

        public void TurnOff()
        {
            Console.WriteLine($"Стереосистема выключена.");
        }

        public void SetCD()
        {
            Console.WriteLine($"Установлен режим CD.");
        }

        public void SetVolume(int volume)
        {
            Console.WriteLine($"Громкость установлена на {volume}.");
        }
    }
}