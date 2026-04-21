using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Modal;

namespace WebApplication1.Repo.BankRepo
{
    public class BankRepositry: IBankRepositry
       
    {
        private readonly DataContext _dataContext;

        public BankRepositry(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public void Post(Bank bank)
        {
            _dataContext.banks.Add(bank);
            _dataContext.SaveChanges();
        }
        public List<Bank> Get()
        {
            return _dataContext.banks.Include(x => x.State).ToList();
        }
        public Bank GetById(int Id)
        {
            return _dataContext.banks.Include(x => x.State).FirstOrDefault(x => x.Id==Id);
        }
        public void Update(Bank input)
        {
            var bank = _dataContext.banks.Find(input.Id);
            if(bank!= null)
            {
                bank.BankName = input.BankName;
                _dataContext.banks.Update(bank);
                _dataContext.SaveChanges();
            }
        }
        public void Delte(int Id)
        {
            var bank = _dataContext.banks.Find(Id);
            if(bank != null)
            {
                _dataContext.banks.Remove(bank);
                _dataContext.SaveChanges();
            }
        }


    }
}
