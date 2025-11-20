using PatienBSACalculator.Models;
using System.Collections.Generic;

namespace PatienBSACalculator.Assignments
{
    public static class MockData
    {
        public static readonly IList<Patient> patientList = new List<Patient>()
        {
            new Patient() { PatientId = 1, PatientName = "John", Age = 18, SiteID = 1 },
            new Patient() { PatientId = 2, PatientName = "Steve", Age = 21, SiteID = 1 },
            new Patient() { PatientId = 3, PatientName = "Bill", Age = 18, SiteID = 2 },
            new Patient() { PatientId = 4, PatientName = "Ram", Age = 20, SiteID = 2 },
            new Patient() { PatientId = 5, PatientName = "Ron", Age = 21, SiteID = 0 }
        };

        public static readonly IList<Site> siteList = new List<Site>()
        {
            new Site() { SiteID = 1, SiteName = "Site Number 1" },
            new Site() { SiteID = 2, SiteName = "Site Number 2" },
            new Site() { SiteID = 3, SiteName = "Site Number 3" }
        };
    }
}