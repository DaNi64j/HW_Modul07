using System;

namespace HW_Modul07
{
    public class Light
    {
        private string location;

        public Light(string location)
        {
            this.location = location;
        }

        public void On()
        {
            Console.WriteLine($"Свет в {location} включен");
        }

        public void Off()
        {
            Console.WriteLine($"Свет в {location} выключен");
        }
    }
}