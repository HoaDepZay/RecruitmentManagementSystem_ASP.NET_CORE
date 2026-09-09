using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Industries")]
    public class Industry
    {
        [Key]
        [StringLength(128)]
        public string IndustryId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        public virtual ICollection<Job> Jobs { get; set; }
    }
}
