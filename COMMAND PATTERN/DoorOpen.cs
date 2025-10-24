namespace HW_Modul07
{
    public class DoorOpen : ICommand
    {
        private Door door;

        public DoorOpen(Door door)
        {
            this.door = door;
        }

        public void Execute()
        {
            door.Open();
        }

        public void Undo()
        {
            door.Close();
        }
    }
}