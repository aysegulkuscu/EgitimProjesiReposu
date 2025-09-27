using Egitim.WebApi.Data;
using Egitim.WebApi.Entitiy;

namespace Egitim.WebApi.Interface
{
    public interface IMusteri
    {
        List<DALMusteri> GetAll();
        DALMusteri GetById(int id);
        void Delete(int id);
        void Create(DALMusteri musteri);
        void Update(DALMusteri musteri);
    }
}
