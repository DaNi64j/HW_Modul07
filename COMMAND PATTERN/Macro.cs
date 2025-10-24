using System;
using System.Collections.Generic;

namespace HW_Modul07
{
    public class Macro : ICommand
    {
        private ICommand[] commands;

        public Macro(ICommand[] commands)
        {
            this.commands = commands;
        }

        public void Execute()
        {
            Console.WriteLine("--- ВЫПОЛНЕНИЕ МАКРОСА ---");
            foreach (var command in commands)
            {
                command.Execute();
            }
            Console.WriteLine("--------------------------");
        }

        public void Undo()
        {
            Console.WriteLine("--- ОТМЕНА МАКРОСА ---");
            for (int i = commands.Length - 1; i >= 0; i--)
            {
                commands[i].Undo();
            }
            Console.WriteLine("-----------------------");
        }
    }
}