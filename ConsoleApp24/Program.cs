using System;

namespace SmartHomeApp
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- Настройка пульта управления ---");
            Console.WriteLine();

            Light livingRoomLight = new Light("Гостиная");
            Stereo livingRoomStereo = new Stereo("Гостиная");

            ICommand lightOn = new LightOnCommand(livingRoomLight);
            ICommand lightOff = new LightOffCommand(livingRoomLight);
            ICommand stereoOnWithCD = new StereoOnWithCDCommand(livingRoomStereo, 10);
            ICommand stereoOff = new StereoOffCommand(livingRoomStereo);

            // Создаём пульт управления (Invoker)
            RemoteControl remote = new RemoteControl();


            // 1. Включаем свет
            Console.WriteLine("Программируем кнопку на включение света...");
            remote.SetCommand(lightOn);
            Console.WriteLine("Нажимаем кнопку...");
            remote.PressButton();
            Console.WriteLine();

            // 2. Включаем стереосистему с CD
            Console.WriteLine("Программируем кнопку на включение стереосистемы...");
            remote.SetCommand(stereoOnWithCD);
            Console.WriteLine("Нажимаем кнопку...");
            remote.PressButton();
            Console.WriteLine();

            // 3. Выключаем свет
            Console.WriteLine("Программируем кнопку на выключение света...");
            remote.SetCommand(lightOff);
            Console.WriteLine("Нажимаем кнопку...");
            remote.PressButton();
            Console.WriteLine();

            // 4. Выключаем стереосистему
            Console.WriteLine("Программируем кнопку на выключение стереосистемы...");
            remote.SetCommand(stereoOff);
            Console.WriteLine("Нажимаем кнопку...");
            remote.PressButton();

            Console.WriteLine();
            Console.WriteLine("--- Демонстрация завершена ---");

            Console.ReadKey();
        }
    }
}