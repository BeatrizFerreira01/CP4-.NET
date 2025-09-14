using System;

namespace GeoMasterApi.Models
{
    [Shape("esfera")]
    public class Esfera : ICalculos3D
    {
        public double Raio { get; set; }

        public double CalcularVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(Raio, 3);
        }

        public double CalcularAreaSuperficial()
        {
            return 4 * Math.PI * Math.Pow(Raio, 2);
        }
    }
}
