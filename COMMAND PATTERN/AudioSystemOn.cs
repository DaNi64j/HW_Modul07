namespace HW_Modul07
{
    public class AudioSystemOn : ICommand
    {
        private AudioSystem audio;

        public AudioSystemOn(AudioSystem audio)
        {
            this.audio = audio;
        }

        public void Execute()
        {
            audio.On();
        }

        public void Undo()
        {
            audio.Off();
        }
    }
}