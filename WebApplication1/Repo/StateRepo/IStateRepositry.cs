using System.Diagnostics.Metrics;
using WebApplication1.Modal;

namespace WebApplication1.Repo.StateRepo
{
    public interface IStateRepositry
    {
        public void Post(State state);
        public List<State> Get();
        public State GetById(int Id);
        public void Update(State Input);
        public void Delete(int Id);
    }
}
