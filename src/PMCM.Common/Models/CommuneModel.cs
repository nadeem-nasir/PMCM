using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class CommuneCreateModel
    {
        public int CommuneId { get; set; }
        public int CountyId { get; set; }
        public string CommuneCode { get; set; }
        public string CommuneCityName { get; set; }
        public int CommuneCountyId { get; set; }
    }

    public class CommuneUpdateModel
    {
        public int CommuneId { get; set; }
        public int CountyId { get; set; }
        public string CommuneCode { get; set; }
        public string CommuneCityName { get; set; }
        public int CommuneCountyId { get; set; }
    }

    public class CommuneViewModel
    {
        public int CommuneId { get; set; }
        public int CountyId { get; set; }
        public string CommuneCode { get; set; }
        public string CommuneCityName { get; set; }
        public int CommuneCountyId { get; set; }
    }

}
