using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class SitePlanningYearCreateModel
    {
        public int SitePlanningYearId { get; set; }
        public int SiteId { get; set; }
        public string PlanningYear { get; set; }
    }


    public class SitePlanningYearUpdateModel
    {
        public int SitePlanningYearId { get; set; }
        public int SiteId { get; set; }
        public string PlanningYear { get; set; }
    }

    public class SitePlanningYearViewModel
    {
        public int SitePlanningYearId { get; set; }
        public int SiteId { get; set; }
        public string PlanningYear { get; set; }
    }
}
