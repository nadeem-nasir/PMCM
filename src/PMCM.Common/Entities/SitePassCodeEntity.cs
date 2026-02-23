using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SitePassCode")]
    public class SitePassCodeEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PassCodeId { get; set; }

        public string PassCodeValue { get; set; }

        public string PassCodeName { get; set; }

        public int SiteId { get; set; }

        public string SitePassCode { get; set; }

    }

}
