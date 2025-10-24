namespace HW_Modul07
{
    public class TelevisionOff : ICommand
    {
        private Television tv;

        public TelevisionOff(Television tv)
        {
            this.tv = tv;
        }

        public void Execute()
        {
            tv.Off();
        }

        public void Undo()
        {
            tv.On();
        }
    }
}