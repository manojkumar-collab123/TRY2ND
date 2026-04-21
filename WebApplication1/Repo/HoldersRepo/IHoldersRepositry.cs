using WebApplication1.Modal;

namespace WebApplication1.Repo.HoldersRepo
{
    public interface IHoldersRepositry
    {
        public void Post(Holder holder);
        public List<Holder> Get();
        public Holder GetById(int id);
        public void Update(Holder Input);
        public void Delete(int Id);
    }
}
