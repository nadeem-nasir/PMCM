using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SiteOwner")]
    public class SiteOwnerEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SiteOwnerId { get; set; }

        public string SiteOwnerName { get; set; }

        public string SiteOwnerEmail { get; set; }

        public string SiteOwnerPhoneNumber { get; set; }

        public string SiteOwnerContactPersonName { get; set; }

        public byte[] Logo { get; set; }

    }

}
