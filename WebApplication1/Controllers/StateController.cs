using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using WebApplication1.Modal;
using WebApplication1.Repo.StateRepo;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepositry _stateRepositry;

        public StateController(IStateRepositry stateRepositry)
        {
            _stateRepositry = stateRepositry;
        }
        [HttpPost]
        public void Post(State state)
        {
            _stateRepositry.Post(state);
        }


        [HttpGet]
        public List<State> Get()
        {
            return _stateRepositry.Get();
        }
        [HttpGet("Id")]
        public State Get (int Id)
        {
            return _stateRepositry.GetById(Id);
        }
        [HttpDelete]
        public void Delete(int Id)
        {
            _stateRepositry.Delete(Id);
        }
        [HttpPut]
        public void update(State input)
        {
            _stateRepositry.Update(input);
        }
    }
}
