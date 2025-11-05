using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    //this is to now the center settings like the daily memorization full mark, review full mark etc 
    public class CenterSetting
    {
        [Key]
        public int Id { get; set; }
        public string SettingName { get; set; } = null!;
        public decimal Value { get; set; }
    }
}
