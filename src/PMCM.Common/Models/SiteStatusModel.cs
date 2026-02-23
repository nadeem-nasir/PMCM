using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
        public class SiteStatusCreateModel
        {
            public int SiteStatusId { get; set; }
            public string SiteStatusName { get; set; }
        }
    public class SiteStatusUpdateModel
    {
        public int SiteStatusId { get; set; }
        public string SiteStatusName { get; set; }
    }
    public class SiteStatusViewModel
    {
        public int SiteStatusId { get; set; }
        public string SiteStatusName { get; set; }
    }

}
