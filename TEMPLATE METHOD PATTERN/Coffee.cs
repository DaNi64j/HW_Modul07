using System;

namespace HW_Modul07
{
    public class Coffee : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Заваривание кофе...");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавление сахара и молока...");
        }
        protected override bool CustomerWantsCondiments()
        {
            while (true)
            {
                Console.Write("Добавить сахар и молоко? (y/n): ");
                string answer = Console.ReadLine();

                if (answer.ToLower().StartsWith("y"))
                {
                    return true;
                }
                
                if (answer.ToLower().StartsWith("n"))
                {
                    return false;
                }
                Console.WriteLine("Неверный ввод. Пожалуйста, введите 'y' или 'n'.");
            }
        }
    }
}