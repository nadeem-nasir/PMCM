using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("County")]
    public class CountyEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CountyId { get; set; }

        public char CountryId { get; set; }

        public string CountyName { get; set; }

        public string CountryOrgCode { get; set; }

        public string CountyCityName { get; set; }

    }

}
