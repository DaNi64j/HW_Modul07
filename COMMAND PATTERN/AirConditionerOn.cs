using System;

namespace HW_Modul07
{
    public class AirConditionerOn : ICommand
    {
        private AirConditioner ac;

        public AirConditionerOn(AirConditioner ac)
        {
            this.ac = ac;
        }

        public void Execute()
        {
            ac.On();
        }

        public void Undo()
        {
            ac.Off();
        }
    }
}