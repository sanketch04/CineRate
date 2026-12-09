
namespace CineRate.Domain.Entities
{
    public class Role : BaseEntity
    {
        #region Properties

        public string Name { get; set; } = string.Empty;

        #endregion

        #region Navigation Properties

        public ICollection<ApplicationUser> Users { get; set; }
            = new List<ApplicationUser>();

        #endregion
    }
}
