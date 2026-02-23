using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class SiteOwnerCreateModel
    {
        public int SiteOwnerId { get; set; }
        public string SiteOwnerName { get; set; }
        public string SiteOwnerEmail { get; set; }
        public string SiteOwnerPhoneNumber { get; set; }
        public string SiteOwnerContactPersonName { get; set; }
        public byte[] Logo { get; set; }
    }

    public class SiteOwnerUpdateModel
    {
        public int SiteOwnerId { get; set; }
        public string SiteOwnerName { get; set; }
        public string SiteOwnerEmail { get; set; }
        public string SiteOwnerPhoneNumber { get; set; }
        public string SiteOwnerContactPersonName { get; set; }
        public byte[] Logo { get; set; }
    }

    public class SiteOwnerViewModel
    {
        public int SiteOwnerId { get; set; }
        public string SiteOwnerName { get; set; }
        public string SiteOwnerEmail { get; set; }
        public string SiteOwnerPhoneNumber { get; set; }
        public string SiteOwnerContactPersonName { get; set; }
        public byte[] Logo { get; set; }
    }

}
