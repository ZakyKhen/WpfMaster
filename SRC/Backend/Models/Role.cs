using Postgrest.Attributes;
using Postgrest.Models;

namespace WpfMaster.Api.Models
{
    [Table("roles")]
    public class Role : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("role_name")]
        public string RoleName { get; set; } = null!;
    }
}
