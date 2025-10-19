using Microsoft.AspNetCore.Mvc;
using SchurkoWebApp.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SchurkoWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private static List<TaskDto> _tasks = new List<TaskDto>()
        {

            new TaskDto(1, "Title 1", "Description 1", false, "/images/task1.jpg"),
            new TaskDto(2, "Title 2", "Description 2", true, "/images/task1.jpg"),
            new TaskDto(3, "Title 3", "Description 3", false, "/images/task1.jpg"),
            new TaskDto(4, "Title 4", "Description 4", false, "/images/task1.jpg"),
            new TaskDto(5, "Title 5", "Description 5", false, "/images/task1.jpg")
        };


        [Route("GetTask/{id?}")]
        [HttpGet()]
        public TaskDto Get(string? id = null)
        {
            if (id != null)
            {
                return _tasks.FirstOrDefault(cc => cc.Id == int.Parse(id));
            }

            throw new Exception(string.Format("Failed to find task using id: {0}", id));
        }

        [Route("GetTasks")]
        [HttpGet()]
        public IEnumerable<TaskDto> GetTask()
        {
            return _tasks.ToList();
        }

        [Route("GetFilteredTask/{searchTerm?}")]
        [HttpGet()]
        public IEnumerable<TaskDto> GetFilteredTask(string searchTerm)
        {
            if (searchTerm == null || searchTerm.Equals(""))
            {
                throw new Exception("Search term was not supplied as a parameter, requires searchTerm");
            }

            var TaskDtos = _tasks.Where(cc =>
                cc.Text.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase));
            
            return TaskDtos;

        }


        [Route("AddTask")]
        [HttpPost()]
        public TaskDto Post(TaskDto TaskDto)
        {
           
            if (TaskDto.Id == 0) TaskDto.Id = new Random().Next(1000, 999999);
            _tasks.Add(TaskDto);
            return TaskDto;
        }

        [Route("DeleteTask/{id}")]
        [HttpDelete()]
        public TaskDto Delete([FromRoute] string Id)
        {
            if (Id.Equals(string.Empty)) throw new Exception("Cannot Delete task due to missing Id parameter");

            var TaskDto = _tasks.FirstOrDefault(cc => cc.Id.Equals(int.Parse(Id)));
            
            _tasks.Remove(TaskDto);
            
            return TaskDto;


        }

        [Route("UpdateTask/{id}")]
        [HttpPut()]
        public TaskDto Update([FromRoute] string id, [FromBody] TaskDto TaskDto)
        {
            var entity = _tasks.FirstOrDefault(cc => cc.Id.Equals(int.Parse(id)));
            if (entity == null)
            {
                throw new Exception(string.Format($"TaskDto with id {0} not found", id ?? string.Empty));
            }
            
            entity.Id = TaskDto.Id;
            entity.Text = TaskDto.Text;
            entity.Description = TaskDto.Description;
            entity.ImagePath = TaskDto.ImagePath;
            entity.Completed = TaskDto.Completed;

            return entity;
        }
    }
}
