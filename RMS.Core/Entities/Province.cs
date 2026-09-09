using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Provinces")]
    public class Province
    {
        [Key]
        [StringLength(128)]
        public string ProvinceId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        public virtual ICollection<Job> Jobs { get; set; }
    }
}
