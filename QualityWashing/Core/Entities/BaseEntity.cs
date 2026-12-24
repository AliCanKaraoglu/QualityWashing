using System;

namespace Core.Entities
{
    public class BaseEntity : BaseEntity<int> { }

    public class BaseEntity<T> : IEntity
    {
        public virtual T Id { get; set; }
        public int CreatedUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int LastUpdatedUserId { get; set; }
        public DateTime LastUpdatedDate { get; set; } = DateTime.Now;
        public bool Status { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}