namespace OyunKafe.Entities
{
    public class PcMasa : Masa
    {
        public string EkranKarti { get; set; } = string.Empty;

        public override string TurAdi => "PC";
    }
}