using System;

namespace HW_Modul07
{
    public class AirConditionerOff : ICommand
    {
        private AirConditioner ac;

        public AirConditionerOff(AirConditioner ac)
        {
            this.ac = ac;
        }

        public void Execute()
        {
            ac.Off();
        }

        public void Undo()
        {
            ac.On();
        }
    }
}