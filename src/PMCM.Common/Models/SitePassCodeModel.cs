using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{

    public class SitePassCodeCreateModel
    {
        public int PassCodeId { get; set; }
        public string PassCodeValue { get; set; }
        public string PassCodeName { get; set; }
        public int SiteId { get; set; }
        public string SitePassCode { get; set; }
    }


    public class SitePassCodeUpdateModel
    {
        public int PassCodeId { get; set; }
        public string PassCodeValue { get; set; }
        public string PassCodeName { get; set; }
        public int SiteId { get; set; }
        public string SitePassCode { get; set; }
    }

    public class SitePassCodeViewModel
    {
        public int PassCodeId { get; set; }
        public string PassCodeValue { get; set; }
        public string PassCodeName { get; set; }
        public int SiteId { get; set; }
        public string SitePassCode { get; set; }
    }

}
