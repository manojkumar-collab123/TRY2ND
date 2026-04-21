using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Modal;
using WebApplication1.Repo.BankRepo;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankController : ControllerBase
    {
        private readonly IBankRepositry _bankRepositry;

        public BankController(IBankRepositry bankRepositry)
        {
            _bankRepositry = bankRepositry;
        }
        [HttpPost]
        public void Post(Bank bank)
        {
            _bankRepositry.Post(bank);
        }
        [HttpGet]
        public List<Bank> Get()
        {   
              return _bankRepositry.Get();
        }
        [HttpGet("Id")]
        public Bank GetById(int Id)
        {
            return _bankRepositry.GetById(Id);
        }

        [HttpDelete]
        public void Delte(int Id)
        {
            _bankRepositry.Delte(Id);
        }
        [HttpPut]
        public void Put(Bank bank)
        {
            _bankRepositry.Update(bank);
        }

    }
}
