using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using System.Text;

namespace CalcDistance.Models
{
    public class Car // Modellklass för att representera en bil med märke, förbrukning och bränsletyp
    {
        public string brand { get; set; } = "";
        public double consumption { get; set; }
        public string fuel_type { get; set; }

        public string DisplayName => $"{brand} {fuel_type}";

        public override string ToString() => DisplayName;

        public string DisplayConsumption
        {
            get
            {
                // Polestar -> visa kwh/mil
                if (brand.Contains("Polestar", StringComparison.OrdinalIgnoreCase))
                {
                    double kWhPerMil = consumption / 10;
                    return $"{kWhPerMil:F1} kWh/mil";
                }

                //Annars visa liter/mil
                return $"{consumption:F1} l/mil";
            }
        }
    }
}


