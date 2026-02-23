using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("Organization")]
    public class OrganizationEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrganizationId { get; set; }
        public string  OrganizationName { get; set; }
        public string  OrganizationEmail { get; set; }
        public string OrganizationPhone { get; set; }
        public string OrganizationContactPersonName { get; set; }
    }
}
