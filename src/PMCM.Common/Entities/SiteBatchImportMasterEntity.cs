using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SiteBatchImportMaster")]
    public class SiteBatchImportMasterEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SiteBatchImportId { get; set; }
        public string Name { get; set; }
        public DateTime ImportedDateTime { get; set; }
        public int ImportedUserId { get; set; }
        public string ImportResult { get; set; }
    }
}
