namespace CineRate.Domain.Entities
{
    public abstract class BaseEntity
    {
        #region Properties

        public int Id { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }

        #endregion
    }
}
