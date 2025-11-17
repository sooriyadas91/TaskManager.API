using TaskManager.Domain.Common;

namespace TaskManager.Domain.Entities
{
    public class Priority : BaseEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
