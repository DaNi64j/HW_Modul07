using System;

namespace HW_Modul07
{
    public class AirConditioner
    {
        public void On()
        {
            Console.WriteLine("Кондиционер включен");
        }

        public void Off()
        {
            Console.WriteLine("Кондиционер выключен");
        }

        public void SetEcoMode()
        {
            Console.WriteLine("Кондиционер переведен в режим экономии энергии");
        }
    }
}