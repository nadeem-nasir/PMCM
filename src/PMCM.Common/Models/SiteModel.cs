using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class SiteCreateModel
    {
        public int SiteID { get; set; }
        public string Name { get; set; }
        public int SiteImportUserId { get; set; }
        public int SiteOrganizationId { get; set; }
        public int SiteBuildingKeyId { get; set; }
        public int SitePassCodeId { get; set; }
        public int SiteOwnerId { get; set; }
        public int SiteTypeId { get; set; }
        public int SiteBidOwnerId { get; set; }
        public decimal LatitudeDecimal { get; set; }
        public decimal LongitudeDecimal { get; set; }
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public int SiteStatusId { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string SiteKey { get; set; }
        public string PropertyDesignation { get; set; }
        public char PropertyManagerPhone { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonPhone { get; set; }
        public string KeyCompany { get; set; }
        public string KeyPlace { get; set; }
        public string KeyCabinet { get; set; }
        public string KeyHook { get; set; }
        public char DoorLock { get; set; }
        public char Portcode { get; set; }
        public char Barrier { get; set; }
        public char Tower { get; set; }
        public char KeyTube { get; set; }
        public char SecurityTag { get; set; }
        public char Tag { get; set; }
        public char Code { get; set; }
        public DateTime CreationDateTime { get; set; }
        public char Year { get; set; }
        public char IsDeleted { get; set; }
        public DateTime ImportDate { get; set; }
        public string ExtraInfo { get; set; }
        public string DirectionDescription { get; set; }
        public string AccessDescription { get; set; }
    }

    public class SiteUpdateModel
    {
        public int SiteID { get; set; }
        public string Name { get; set; }
        public int SiteImportUserId { get; set; }
        public int SiteOrganizationId { get; set; }
        public int SiteBuildingKeyId { get; set; }
        public int SitePassCodeId { get; set; }
        public int SiteOwnerId { get; set; }
        public int SiteTypeId { get; set; }
        public int SiteBidOwnerId { get; set; }
        public decimal LatitudeDecimal { get; set; }
        public decimal LongitudeDecimal { get; set; }
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public int SiteStatusId { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string SiteKey { get; set; }
        public string PropertyDesignation { get; set; }
        public char PropertyManagerPhone { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonPhone { get; set; }
        public string KeyCompany { get; set; }
        public string KeyPlace { get; set; }
        public string KeyCabinet { get; set; }
        public string KeyHook { get; set; }
        public char DoorLock { get; set; }
        public char Portcode { get; set; }
        public char Barrier { get; set; }
        public char Tower { get; set; }
        public char KeyTube { get; set; }
        public char SecurityTag { get; set; }
        public char Tag { get; set; }
        public char Code { get; set; }
        public DateTime CreationDateTime { get; set; }
        public char Year { get; set; }
        public char IsDeleted { get; set; }
        public DateTime ImportDate { get; set; }
        public string ExtraInfo { get; set; }
        public string DirectionDescription { get; set; }
        public string AccessDescription { get; set; }
    }

    public class SiteViewModel
    {
        public int SiteID { get; set; }
        public string Name { get; set; }
        public int SiteImportUserId { get; set; }
        public int SiteOrganizationId { get; set; }
        public int SiteBuildingKeyId { get; set; }
        public int SitePassCodeId { get; set; }
        public int SiteOwnerId { get; set; }
        public int SiteTypeId { get; set; }
        public int SiteBidOwnerId { get; set; }
        public decimal LatitudeDecimal { get; set; }
        public decimal LongitudeDecimal { get; set; }
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public int SiteStatusId { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string SiteKey { get; set; }
        public string PropertyDesignation { get; set; }
        public char PropertyManagerPhone { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonPhone { get; set; }
        public string KeyCompany { get; set; }
        public string KeyPlace { get; set; }
        public string KeyCabinet { get; set; }
        public string KeyHook { get; set; }
        public char DoorLock { get; set; }
        public char Portcode { get; set; }
        public char Barrier { get; set; }
        public char Tower { get; set; }
        public char KeyTube { get; set; }
        public char SecurityTag { get; set; }
        public char Tag { get; set; }
        public char Code { get; set; }
        public DateTime CreationDateTime { get; set; }
        public char Year { get; set; }
        public char IsDeleted { get; set; }
        public DateTime ImportDate { get; set; }
        public string ExtraInfo { get; set; }
        public string DirectionDescription { get; set; }
        public string AccessDescription { get; set; }
    }

}
