using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class CountryCreateModel
    {
        public int CountryId { get; set; }
        public string Name { get; set; }
        public string TwoLetterIsoCode { get; set; }
        public string ThreeLetterIsoCode { get; set; }
        public string NumericIsoCode { get; set; }
        public string SubjectToVat { get; set; }
        public DateTime Published { get; set; }
        public int SortOrder { get; set; }
    }

    public class CountryUpdateModel
    {
        public int CountryId { get; set; }
        public string Name { get; set; }
        public string TwoLetterIsoCode { get; set; }
        public string ThreeLetterIsoCode { get; set; }
        public string NumericIsoCode { get; set; }
        public string SubjectToVat { get; set; }
        public DateTime Published { get; set; }
        public int SortOrder { get; set; }
    }

    public class CountryViewModel
    {
        public int CountryId { get; set; }
        public string Name { get; set; }
        public string TwoLetterIsoCode { get; set; }
        public string ThreeLetterIsoCode { get; set; }
        public string NumericIsoCode { get; set; }
        public string SubjectToVat { get; set; }
        public DateTime Published { get; set; }
        public int SortOrder { get; set; }
    }

}
