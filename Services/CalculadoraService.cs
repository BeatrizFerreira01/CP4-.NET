using System.Reflection;
using GeoMasterApi.DTOs;
using GeoMasterApi.Models;

namespace GeoMasterApi.Services
{
    public class CalculadoraService : ICalculadoraService
    {
        private readonly Assembly _assembly;

        public CalculadoraService()
        {
            _assembly = Assembly.GetExecutingAssembly();
        }

        // ---- FÁBRICA: cria IShape a partir do DTO, mantendo OCP ----
        public IShape CreateShape(ShapeRequestDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            var key = dto.Type?.Trim().ToLowerInvariant()
                      ?? throw new ArgumentException("Type é obrigatório.");

            // Descobre dinamicamente o tipo que implementa IShape e possui o ShapeAttribute
            var shapeType = _assembly.GetTypes()
                .FirstOrDefault(t =>
                    typeof(IShape).IsAssignableFrom(t) &&
                    !t.IsInterface && !t.IsAbstract &&
                    MatchesShapeKey(t, key))
                ?? throw new ArgumentException($"Forma '{key}' não suportada.");

            var shape = (IShape)Activator.CreateInstance(shapeType)!;

            // Mapeia propriedades do DTO -> Shape por nome (Raio, Largura, Altura)
            var props = shapeType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            void SetIf(string name, double? value)
            {
                if (value.HasValue)
                {
                    var p = props.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                    p?.SetValue(shape, value.Value);
                }
            }

            SetIf(nameof(Circulo.Raio),   dto.Raio);
            SetIf(nameof(Retangulo.Largura), dto.Largura);
            SetIf(nameof(Retangulo.Altura),  dto.Altura);

            // Validação comum
            ValidatePositiveDimensions(shape);

            return shape;
        }

        // Tenta casar a chave informada com o atributo [ShapeAttribute] (Name/Key) ou com o nome da classe
        private static bool MatchesShapeKey(Type t, string key)
        {
            var attr = t.GetCustomAttribute<ShapeAttribute>();
            var fromAttr =
                (attr?.Name != null && string.Equals(attr.Name, key, StringComparison.OrdinalIgnoreCase)) ||
                // se seu atributo tiver "Key" em vez de "Name", também suporta:
                (attr?.GetType().GetProperty("Key")?.GetValue(attr) is string k &&
                 string.Equals(k, key, StringComparison.OrdinalIgnoreCase));

            var fromTypeName = string.Equals(t.Name, key, StringComparison.OrdinalIgnoreCase);

            return fromAttr || fromTypeName;
        }

        // ---- Validação genérica das dimensões (> 0) ----
        public void ValidatePositiveDimensions(IShape shape)
        {
            var numProps = shape.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(double) ||
                            p.PropertyType == typeof(float) ||
                            p.PropertyType == typeof(int));

            foreach (var p in numProps)
            {
                var val = Convert.ToDouble(p.GetValue(shape) ?? 0);
                if (val <= 0)
                    throw new ArgumentException($"Propriedade '{p.Name}' deve ser maior que zero.");
            }
        }

        // ---- Desafio final: verificação de contenção entre formas já instanciadas ----
        public bool FormaContida(IShape externa, IShape interna)
        {
            // círculo dentro de retângulo
            if (externa is Retangulo rect && interna is Circulo circ)
            {
                return (2 * circ.Raio) <= Math.Min(rect.Largura, rect.Altura);
            }

            // círculo dentro de círculo
            if (externa is Circulo cExt && interna is Circulo cInt)
            {
                return cInt.Raio <= cExt.Raio;
            }

            // retângulo dentro de retângulo (considera rotação simples)
            if (externa is Retangulo re && interna is Retangulo ri)
            {
                bool noRotate = ri.Largura <= re.Largura && ri.Altura <= re.Altura;
                bool rotated  = ri.Altura  <= re.Largura && ri.Largura <= re.Altura;
                return noRotate || rotated;
            }

            // retângulo dentro de círculo (meia-diagonal <= raio)
            if (externa is Circulo cOuter && interna is Retangulo rInner)
            {
                var halfDiag = Math.Sqrt(Math.Pow(rInner.Largura / 2.0, 2) + Math.Pow(rInner.Altura / 2.0, 2));
                return halfDiag <= cOuter.Raio;
            }

            // esfera dentro de esfera
            if (externa is Esfera eExt && interna is Esfera eInt)
            {
                return eInt.Raio <= eExt.Raio;
            }

            // não implementado para outras combinações
            throw new ArgumentException("Verificação de contenção para esse par de formas não está implementada.");
        }
    }
}
