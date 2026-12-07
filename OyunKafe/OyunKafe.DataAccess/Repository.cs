using Microsoft.EntityFrameworkCore;

namespace OyunKafe.DataAccess
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly OyunKafeContext _context;
        protected readonly DbSet<T> _tablo;

        public Repository(OyunKafeContext context)
        {
            _context = context;
            _tablo = context.Set<T>();
        }

        public virtual List<T> GetirHepsi()
        {
            return _tablo.ToList();
        }

        public virtual T? GetirId(int id)
        {
            return _tablo.Find(id);
        }

        public void Ekle(T varlik)
        {
            _tablo.Add(varlik);
            _context.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            _tablo.Update(varlik);
            _context.SaveChanges();
        }

        public void Sil(T varlik)
        {
            _tablo.Remove(varlik);
            _context.SaveChanges();
        }
    }
}
