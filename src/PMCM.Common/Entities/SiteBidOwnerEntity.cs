using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SiteBidOwner")]
    public class SiteBidOwnerEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SiteBidOwnerId { get; set; }

        public string SiteBidOwnerName { get; set; }
    }

}
