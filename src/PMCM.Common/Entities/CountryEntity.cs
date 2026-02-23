using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("Country")]
    public class CountryEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CountryId { get; set; }

        public string Name { get; set; }

        public string TwoLetterIsoCode { get; set; }

        public string ThreeLetterIsoCode { get; set; }

        public string NumericIsoCode { get; set; }

        public string SubjectToVat { get; set; }

        public DateTime Published { get; set; }

        public int SortOrder { get; set; }


    }

}
