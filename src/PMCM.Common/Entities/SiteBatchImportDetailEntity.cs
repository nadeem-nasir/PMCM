using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMCM.Common.Entities
{
    [Table("SiteBatchImportDetail")]
    public  class SiteBatchImportDetailEntity : BaseEntity
    {
        [ForeignKey("SiteBatchImportId")]
        public int SiteBatchImportId { get; set; }
        [ForeignKey("SiteId")]
        public int SiteId { get; set; }
    }
}
