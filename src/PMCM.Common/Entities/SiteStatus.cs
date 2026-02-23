using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SiteStatus")]
    public class SiteStatusEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SiteStatusId { get; set; }

        public string SiteStatusName { get; set; }

    }

}
