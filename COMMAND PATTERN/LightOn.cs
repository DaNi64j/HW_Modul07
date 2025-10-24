namespace HW_Modul07
{
    public class LightOn : ICommand
    {
        private Light light;

        public LightOn(Light light)
        {
            this.light = light;
        }

        public void Execute()
        {
            light.On();
        }

        public void Undo()
        {
            light.Off();
        }
    }
}