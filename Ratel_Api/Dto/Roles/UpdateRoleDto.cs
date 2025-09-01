using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Roles
{
    public class UpdateRoleDto
    {
        [Required, StringLength(256)]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
