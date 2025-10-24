using System;

namespace HW_Modul07
{
    public class AudioSystem
    {
        private int volume = 5;

        public void On()
        {
            Console.WriteLine("Аудиосистема включена");
        }

        public void Off()
        {
            Console.WriteLine("Аудиосистема выключена");
        }

        public void VolumeUp()
        {
            volume++;
            Console.WriteLine($"Громкость увеличена до {volume}");
        }
        
        public void VolumeDown()
        {
            volume--;
            Console.WriteLine($"Громкость уменьшена до {volume}");
        }
    }
}