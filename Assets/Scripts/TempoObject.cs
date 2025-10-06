using System.Data.Common;

namespace Metronome.Scripts
{
    [System.Serializable]
    public class TempoObject
    {
        public string Id;
        public string Title;
        public string Tempo;

        public TempoObject(string Id, string Title, string Tempo)
        {
            this.Id = Id;
            this.Title = Title;
            this.Tempo = Tempo;
        }
    }
}