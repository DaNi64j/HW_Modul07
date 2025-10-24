using System;

namespace HW_Modul07
{
    public class AirConditionerEco : ICommand
    {
        private AirConditioner ac;

        public AirConditionerEco(AirConditioner ac)
        {
            this.ac = ac;
        }

        public void Execute()
        {
            ac.SetEcoMode();
        }

        public void Undo()
        {
            Console.WriteLine("Отмена режима экономии");
        }
    }
}