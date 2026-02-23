using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class CountyCreateModel
    {
        public int CountyId { get; set; }
        public char CountryId { get; set; }
        public string CountyName { get; set; }
        public string CountryOrgCode { get; set; }
        public string CountyCityName { get; set; }
    }

    public class CountyUpdateModel
    {
        public int CountyId { get; set; }
        public char CountryId { get; set; }
        public string CountyName { get; set; }
        public string CountryOrgCode { get; set; }
        public string CountyCityName { get; set; }
    }

    public class CountyViewModel
    {
        public int CountyId { get; set; }
        public char CountryId { get; set; }
        public string CountyName { get; set; }
        public string CountryOrgCode { get; set; }
        public string CountyCityName { get; set; }
    }

}
