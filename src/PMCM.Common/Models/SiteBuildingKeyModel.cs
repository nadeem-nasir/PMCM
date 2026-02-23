using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class SiteBuildingKeyCreateModel
    {
        public int SiteBuildingKeyId { get; set; }
        public int SiteId { get; set; }
        public int BuildingKeyId { get; set; }
        public string BuildingKeyName { get; set; }
    }

    public class SiteBuildingKeyUpdateModel
    {
        public int SiteBuildingKeyId { get; set; }
        public int SiteId { get; set; }
        public int BuildingKeyId { get; set; }
        public string BuildingKeyName { get; set; }
    }

    public class SiteBuildingKeyViewModel
    {
        public int SiteBuildingKeyId { get; set; }
        public int SiteId { get; set; }
        public int BuildingKeyId { get; set; }
        public string BuildingKeyName { get; set; }
    }

}
