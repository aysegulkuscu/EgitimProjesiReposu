using Egitim.WebApi.Data;
using Egitim.WebApi.Entitiy;
using Egitim.WebApi.Interface;

namespace Egitim.WebApi.Services
{
    public class Musteri : IMusteri
    {
        private readonly AppDbContext _context;
        public Musteri(AppDbContext context)
        {
            _context = context;
        }

        public void Create(DALMusteri musteri)
        {
            _context.Musteriler.Add(musteri);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var musteri = _context.Musteriler.Find(id);
            if (musteri != null)
            {
                _context.Musteriler.Remove(musteri);
                _context.SaveChanges();
            }
        }

        public List<DALMusteri> GetAll()
        {
            return _context.Musteriler.ToList();
        }

        public DALMusteri GetById(int id)
        {
            return _context.Musteriler.FirstOrDefault(c => c.Id == id);
        }

        public void Update(DALMusteri musteri)
        {
            var existing = _context.Musteriler.Find(musteri.Id);
            if ((existing != null))
            {
                existing.Ad = musteri.Ad;
                existing.Soyad = musteri.Soyad;
                existing.MusteriNo = musteri.MusteriNo;
                _context.SaveChanges();

            }


        }

    }
}

