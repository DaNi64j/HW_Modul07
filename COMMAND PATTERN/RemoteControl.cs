using System;
using System.Collections.Generic;

namespace HW_Modul07
{
    public class RemoteControl
    {
        private Stack<ICommand> commandHistory;

        public RemoteControl()
        {
            commandHistory = new Stack<ICommand>();
        }

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            commandHistory.Push(command);
        }

        public void PressUndo()
        {
            if (commandHistory.Count > 0)
            {
                ICommand lastCommand = commandHistory.Pop();
                lastCommand.Undo();
            }
            else
            {
                Console.WriteLine("Ошибка: нет команд для отмены.");
            }
        }
    }
}