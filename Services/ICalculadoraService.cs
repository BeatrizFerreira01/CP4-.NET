using GeoMasterApi.DTOs;
using GeoMasterApi.Models;

namespace GeoMasterApi.Services
{
    public interface ICalculadoraService
    {
        // Cria a forma concreta (via OCP) a partir do DTO validado
        IShape CreateShape(ShapeRequestDto dto);

        // Validação comum: garante dimensões > 0 (útil para testes/unidade)
        void ValidatePositiveDimensions(IShape shape);

        // Desafio final: checa se 'interna' cabe em 'externa'
        bool FormaContida(IShape externa, IShape interna);
    }
}
