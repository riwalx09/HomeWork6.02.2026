using System;

namespace SmartHomeApp
{

    public class Light
    {
        private readonly string _location;

        public Light(string location)
        {
            _location = location;
        }

        public void TurnOn()
        {
            Console.WriteLine($"Свет включен.");
        }

        public void TurnOff()
        {
            Console.WriteLine($"Свет выключен.");
        }
    }
}