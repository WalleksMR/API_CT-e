using Fiscal.Cte.Domain.ValueObjects;

namespace Fiscal.Cte.Application.DTOs;

/// <summary>
/// Request para consulta de status do serviço CT-e
/// </summary>
public sealed record CTeStatusServicoRequest
{
  /// <summary>
  /// Ambiente de operação (1=Produção, 2=Homologação)
  /// </summary>
  public Ambiente Ambiente { get; init; }

  /// <summary>
  /// UF do emissor
  /// </summary>
  public string UF { get; init; } = string.Empty;
}
