using System;
using System.Collections.Generic;
using System.Text;

namespace CalcDistance.Models
{
     public class Location // Modellklass för att representera en plats med namn, latitud och longitud
    {
        public string name { get; set; } = "";
        public double lat { get; set; }
        public double lng { get; set; }

        public override string ToString() => name;
    }
}
