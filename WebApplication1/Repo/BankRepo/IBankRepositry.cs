using WebApplication1.Modal;

namespace WebApplication1.Repo.BankRepo
{
    public interface IBankRepositry
    {

        public void Post(Bank bank);
        public List<Bank> Get();
        public Bank GetById(int Id);
        public void Update(Bank input);
        public void Delte(int Id);
    }
}
