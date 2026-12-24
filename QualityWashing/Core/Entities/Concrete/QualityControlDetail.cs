using Core.Entities;

namespace Entities.Concrete
{
    public class QualityControlDetail : BaseEntity
    {
        public int QualityControlId { get; set; }
        public int DefectId { get; set; }
    }
}