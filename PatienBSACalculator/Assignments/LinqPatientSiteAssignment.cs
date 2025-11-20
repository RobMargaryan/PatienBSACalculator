using PatienBSACalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PatienBSACalculator.Assignments
{
    public static class LinqPatientSiteAssignment
    {
        // ----------------------------------------------------------
        // TASK 1: Patients > 18 years old AND SiteID > 0
        // ----------------------------------------------------------
        public static IEnumerable<Patient> GetPatientsOlderThan18WithSite()
        {
            return MockData.patientList
                .Where(p => p.Age > 18 && p.SiteID > 0)
                .ToList();
        }

        // ----------------------------------------------------------
        // TASK 2: Group patients by SiteID (including SiteID = 0)
        // ----------------------------------------------------------
        public static IDictionary<int, List<string>> GroupPatientsBySiteID()
        {
            return MockData.patientList
                .GroupBy(p => p.SiteID)
                .OrderBy(g => g.Key)  // keeps output in order: 0,1,2
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(p => p.PatientName).ToList()
                );
        }
    }
}
