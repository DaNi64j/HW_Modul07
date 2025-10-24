using System;

namespace HW_Modul07
{
    public class Door
    {
        private string location;

        public Door(string location)
        {
            this.location = location;
        }

        public void Open()
        {
            Console.WriteLine($"Дверь в {location} открыта");
        }

        public void Close()
        {
            Console.WriteLine($"Дверь в {location} закрыта");
        }
    }
}