using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("Commune")]
    public class CommuneEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommuneId { get; set; }

        public int CountyId { get; set; }

        public string CommuneCode { get; set; }

        public string CommuneCityName { get; set; }

        public int CommuneCountyId { get; set; }

    }

}
