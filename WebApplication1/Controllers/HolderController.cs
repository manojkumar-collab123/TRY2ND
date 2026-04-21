using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Modal;
using WebApplication1.Repo.HoldersRepo;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolderController : ControllerBase
    {
        private readonly IHoldersRepositry _holdersRepositry;

        public HolderController( IHoldersRepositry holdersRepositry)
        {
            _holdersRepositry = holdersRepositry;
        }

        [HttpPost]
        public void Post(Holder holder)
        {
            _holdersRepositry.Post(holder);
        }
        [HttpGet]
        public List<Holder> Get()
        {
            return _holdersRepositry.Get();
        }
        [HttpGet("Id")]
        public Holder GetById(int id)
        {
            return _holdersRepositry.GetById(id);
        }
        [HttpPut]
        public void Update(Holder Input)
        {
            _holdersRepositry.Update(Input);
        }
        [HttpDelete]
        public void Delete(int Id)
        {
            _holdersRepositry.Delete(Id);
        }


    }
}
