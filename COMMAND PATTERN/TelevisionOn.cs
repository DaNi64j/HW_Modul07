namespace HW_Modul07
{
    public class TelevisionOn : ICommand
    {
        private Television tv;

        public TelevisionOn(Television tv)
        {
            this.tv = tv;
        }

        public void Execute()
        {
            tv.On();
        }

        public void Undo()
        {
            tv.Off();
        }
    }
}