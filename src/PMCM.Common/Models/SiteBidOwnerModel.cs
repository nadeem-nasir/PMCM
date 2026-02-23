using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class SiteBidOwnerCreateModel
    {
        public int SiteBidOwnerId { get; set; }
        public string SiteBidOwnerName { get; set; }
    }

    public class SiteBidOwnerUpdateModel
    {
        public int SiteBidOwnerId { get; set; }
        public string SiteBidOwnerName { get; set; }
    }

    public class SiteBidOwnerViewModel
    {
        public int SiteBidOwnerId { get; set; }
        public string SiteBidOwnerName { get; set; }
    }

}
