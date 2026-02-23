using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class OrganizationCreateModel
    {
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationEmail { get; set; }
        public string OrganizationPhone { get; set; }
        public string OrganizationContactPersonName { get; set; }
    }

    public class OrganizationUpdateModel
    {
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationEmail { get; set; }
        public string OrganizationPhone { get; set; }
        public string OrganizationContactPersonName { get; set; }
    }

    public class OrganizationViewModel
    {
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationEmail { get; set; }
        public string OrganizationPhone { get; set; }
        public string OrganizationContactPersonName { get; set; }
    }

}
