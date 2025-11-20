using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatienBSACalculator.Models
{
   public class Patient
   {
       public int PatientId { get; set; }
       public decimal HeightCm { get; set; }
       public decimal WeightKg { get; set; }
       public string Gender { get; set; }
       public int Age { get; set; }
       public string BsaFormulaType { get; set; }
       public decimal BSA { get; set; }
       public string PatientName { get; set; } //Used for Linq exercise
       public int SiteID { get; set; } //Used for Linq exercise

    }

}
