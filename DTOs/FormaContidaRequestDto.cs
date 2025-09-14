using System.ComponentModel.DataAnnotations;

namespace GeoMasterApi.DTOs
{
    public class FormaContidaRequestDto
    {
        [Required] public ShapeRequestDto Externa { get; set; } = default!;
        [Required] public ShapeRequestDto Interna { get; set; } = default!;
    }
}
