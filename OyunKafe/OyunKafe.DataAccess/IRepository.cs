namespace OyunKafe.DataAccess
{
    public interface IRepository<T> where T : class
    {
        List<T> GetirHepsi();
        T? GetirId(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(T varlik);
    }
}
