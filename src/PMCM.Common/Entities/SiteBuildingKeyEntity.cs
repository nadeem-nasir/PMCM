using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SiteBuildingKey")]
    public class SiteBuildingKeyEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SiteBuildingKeyId { get; set; }

        public int SiteId { get; set; }

        public int BuildingKeyId { get; set; }

        public string BuildingKeyName { get; set; }

    }

}
