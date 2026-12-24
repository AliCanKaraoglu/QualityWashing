using Core.Entities;

namespace Entities.Concrete
{
    public class Defect : BaseEntity
    {
        public string DefectName { get; set; }
        public bool IsDefect { get; set; }      
        public int SortOrder { get; set; }      
        public string Section { get; set; }     
        public string ColorCode { get; set; }   
    }
}