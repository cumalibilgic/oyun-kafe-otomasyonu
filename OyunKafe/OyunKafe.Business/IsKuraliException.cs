namespace OyunKafe.Business
{
    // Kullaniciya gosterilecek "is kurali" hatalari icin ozel istisna sinifi.
    // Ornek: dolu masaya yeni oturum acmak, stokta olmayan urunu satmak.
    public class IsKuraliException : Exception
    {
        public IsKuraliException(string mesaj) : base(mesaj)
        {
        }
    }
}
