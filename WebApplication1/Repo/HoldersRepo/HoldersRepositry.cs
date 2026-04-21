using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Modal;

namespace WebApplication1.Repo.HoldersRepo
{
    public class HoldersRepositry : IHoldersRepositry
    {
        private readonly DataContext _dataContext;

        public HoldersRepositry(DataContext dataContext)
        {
            _dataContext = dataContext;

        }

        public void Post(Holder holder)
        {
            _dataContext.holders.Add(holder);
            _dataContext.SaveChanges();
        }
        public List<Holder> Get()
        {
            return _dataContext.holders.Include(x => x.Bank).ThenInclude(s => s.State).ToList();
        }

        public Holder GetById(int id)
        {
            return _dataContext.holders.Include(x => x.Bank).ThenInclude(s => s.State).FirstOrDefault(n => n.Id == id);
        }
        public void Update(Holder Input)
        {
            var holder = _dataContext.holders.Find(Input.Id);
            if (holder != null)
            {
                holder.HolerName = Input.HolerName;
                holder.AccountStatus = Input.AccountStatus; 
                _dataContext.holders.Update(holder);
                _dataContext.SaveChanges();
            }
        }


        public void Delete(int Id)
        {
            var holder = _dataContext.holders.Find(Id);
            if (holder != null)
            {
                
                _dataContext.holders.Remove(holder);
                _dataContext.SaveChanges();
            }
        }






    }
}
