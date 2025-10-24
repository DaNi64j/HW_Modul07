namespace HW_Modul07
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}