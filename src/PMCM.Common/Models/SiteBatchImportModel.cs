using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class SiteBatchImportMasterCreateModel
    {
        public int SiteBatchImportId { get; set; }
        public string Name { get; set; }
        public DateTime ImportedDateTime { get; set; }
        public int ImportedUserId { get; set; }
        public string ImportResult { get; set; }
    }

    public class SiteBatchImportDetailCreateModel
    {
        
        public int SiteBatchImportId { get; set; }      
        public int SiteId { get; set; }
    }


    public class SiteBatchImportMasterUpdateModel
    {
        public int SiteBatchImportId { get; set; }
        public string Name { get; set; }
        public DateTime ImportedDateTime { get; set; }
        public int ImportedUserId { get; set; }
        public string ImportResult { get; set; }
    }

    public class SiteBatchImportDetailUpdateModel
    {
        public int SiteBatchImportId { get; set; }
        public int SiteId { get; set; }
    }


    public class SiteBatchImportMasterViewModel
    {
        public int SiteBatchImportId { get; set; }
        public string Name { get; set; }
        public DateTime ImportedDateTime { get; set; }
        public int ImportedUserId { get; set; }
        public string ImportResult { get; set; }
    }

    public class SiteBatchImportDetailViewModel
    {
        public int SiteBatchImportId { get; set; }
        public int SiteId { get; set; }
    }
}
