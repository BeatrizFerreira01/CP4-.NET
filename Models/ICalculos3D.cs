namespace GeoMasterApi.Models
{
    public interface ICalculos3D : IShape
    {
        double CalcularVolume();
        double CalcularAreaSuperficial();
    }
}
