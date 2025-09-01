using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Roles
{
    public class AddRoleDto
    {
        [Required, StringLength(256)]
        public string Name { get; set; }
    }
}
