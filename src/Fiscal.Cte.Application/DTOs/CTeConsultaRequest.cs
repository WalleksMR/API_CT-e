using Fiscal.Cte.Domain.ValueObjects;

namespace Fiscal.Cte.Application.DTOs;

/// <summary>
/// Request para consulta de CT-e
/// </summary>
public sealed record CTeConsultaRequest
{
  /// <summary>
  /// Chave de acesso do CT-e (44 dígitos)
  /// </summary>
  public ChaveCTe Chave { get; init; } = null!;

  /// <summary>
  /// Ambiente de operação (1=Produção, 2=Homologação)
  /// </summary>
  public Ambiente Ambiente { get; init; }
}
