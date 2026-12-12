namespace OyunKafe.Entities
{
    public class PcMasa : Masa
    {
        public string EkranKarti { get; set; } = string.Empty;

        public override string TurAdi => "PC";

        public override string Ozellik => $"Ekran kartı: {EkranKarti}";
    }
}