using System;
using System.Text.Json.Serialization;

namespace GeoMasterApi.Models
{
    [Shape("circulo")]
    public class Circulo : ICalculos2D
    {
        public double Raio { get; set; }

        public double CalcularArea()
        {
            return Math.PI * Math.Pow(Raio, 2);
        }

        public double CalcularPerimetro()
        {
            return 2 * Math.PI * Raio;
        }
    }
}
