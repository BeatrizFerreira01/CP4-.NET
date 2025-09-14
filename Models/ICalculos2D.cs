namespace GeoMasterApi.Models
{
    public interface ICalculos2D : IShape
    {
        double CalcularArea();
        double CalcularPerimetro();
    }
}
