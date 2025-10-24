namespace HW_Modul07
{
    public class AudioSystemOff : ICommand
    {
        private AudioSystem audio;

        public AudioSystemOff(AudioSystem audio)
        {
            this.audio = audio;
        }

        public void Execute()
        {
            audio.Off();
        }

        public void Undo()
        {
            audio.On();
        }
    }
}