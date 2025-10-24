namespace HW_Modul07
{
    public class DoorClose : ICommand
    {
        private Door door;

        public DoorClose(Door door)
        {
            this.door = door;
        }

        public void Execute()
        {
            door.Close();
        }

        public void Undo()
        {
            door.Open();
        }
    }
}