using Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Entities.Concrete
{
    public class QualityControl : BaseEntity
    {
        public string Section { get; set; }             
        public int OrderId { get; set; }
        public int WashingMachineId { get; set; }
        public int DryingMachineId { get; set; }
        public int SqueezingMachineId { get; set; }
        public int MachineOperatorId { get; set; }      
        public int SectionManagerId { get; set; }       
        public int TotalProductCount { get; set; }      
        public string TarpaulinNumber { get; set; }     
        public bool IsNightShift { get; set; }          
        public int DurationSeconds { get; set; }        

        [MaxLength(250)]
        public string ManagerEvaluation { get; set; }   

        public string Decision { get; set; }            
        public string ResultStatus { get; set; }        
        public bool IsFinished { get; set; }
    }
}