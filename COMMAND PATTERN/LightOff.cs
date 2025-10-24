namespace HW_Modul07
{
    public class LightOff : ICommand
    {
        private Light light;

        public LightOff(Light light)
        {
            this.light = light;
        }

        public void Execute()
        {
            light.Off();
        }

        public void Undo()
        {
            light.On();
        }
    }
}