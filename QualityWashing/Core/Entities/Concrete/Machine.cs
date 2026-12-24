using Core.Entities;

namespace Entities.Concrete
{
    public class Machine : BaseEntity
    {
        public string MachineName { get; set; }
        public string MachineType { get; set; } 
    }
}