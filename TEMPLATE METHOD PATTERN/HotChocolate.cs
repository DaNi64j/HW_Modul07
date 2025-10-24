using System;

namespace HW_Modul07
{
    public class HotChocolate : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Смешивание какао-порошка...");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавление зефира...");
        }
    }
}