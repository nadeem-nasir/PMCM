using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SitePlanningYear")]
    public class SitePlanningYearEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SitePlanningYearId { get; set; }

        public int SiteId { get; set; }

        public string PlanningYear { get; set; }

    }

}
