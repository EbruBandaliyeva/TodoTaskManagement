using Microsoft.AspNetCore.Mvc;
using Todo.Domain.Entities;
using Todo.Domain.Interfaces;

namespace Todo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoTaskController : ControllerBase
    {
        private readonly ITodoTaskRepository _repository;

        public TodoTaskController(ITodoTaskRepository repository)
        {
            _repository = repository;
        }
        // POST: api/todotasks
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TodoTask todo)
        {
            await _repository.AddAsync(todo);
            return Ok(todo);
        }
        // GET: api/todotasks
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var todos = await _repository.GetAllAsync();
            return Ok(todos);
        }
    }
}
