using System.ComponentModel.DataAnnotations;

namespace GeoMasterApi.DTOs
{
    public class ShapeRequestDto : IValidatableObject
    {
        [Required, MinLength(3)]
        public string Type { get; set; } = default!; // "circulo" | "retangulo" | "esfera"

        [Range(0.01, double.MaxValue, ErrorMessage = "Raio deve ser > 0")]
        public double? Raio { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Largura deve ser > 0")]
        public double? Largura { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Altura deve ser > 0")]
        public double? Altura { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            var t = Type?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(t))
                yield return new ValidationResult("Type é obrigatório.", new[] { nameof(Type) });

            switch (t)
            {
                case "circulo":
                case "esfera":
                    if (!Raio.HasValue)
                        yield return new ValidationResult("Informe 'raio' para a forma selecionada.", new[] { nameof(Raio) });
                    break;

                case "retangulo":
                    if (!Largura.HasValue)
                        yield return new ValidationResult("Informe 'largura' para retângulo.", new[] { nameof(Largura) });
                    if (!Altura.HasValue)
                        yield return new ValidationResult("Informe 'altura' para retângulo.", new[] { nameof(Altura) });
                    break;
            }
        }
    }
}
