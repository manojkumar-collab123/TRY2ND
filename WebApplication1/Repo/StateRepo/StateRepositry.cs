using WebApplication1.Data;
using WebApplication1.Modal;

namespace WebApplication1.Repo.StateRepo
{
    public class StateRepositry : IStateRepositry
    {
        private readonly DataContext _dataContext;

        public StateRepositry(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
         
        public void Post(State state)
        {
            _dataContext.states.Add(state);
            _dataContext.SaveChanges();
        }
        public List<State> Get()
        {
            return _dataContext.states.ToList();
        }

        public State GetById(int Id)
        {
            return _dataContext.states.Find(Id);
        }
        public void Update(State Input)
        {
            var state = _dataContext.states.Find(Input.Id);
            if(state != null)
            {
                state.StateName = Input.StateName;
                _dataContext.states.Update(state);
                _dataContext.SaveChanges();
            }
        }


        public void Delete(int Id)
        {
            var state = _dataContext.states.Find(Id);
            if(state!= null)
            {
                _dataContext.states.Remove(state);
                _dataContext.SaveChanges();
            }
        }

    }
}
