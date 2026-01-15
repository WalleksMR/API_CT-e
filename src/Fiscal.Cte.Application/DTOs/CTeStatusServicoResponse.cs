namespace Fiscal.Cte.Application.DTOs;

/// <summary>
/// Response da consulta de status do serviço CT-e
/// </summary>
public sealed record CTeStatusServicoResponse
{
  /// <summary>
  /// Código do status (107 = Serviço em Operação)
  /// </summary>
  public string CodigoStatus { get; init; } = string.Empty;

  /// <summary>
  /// Descrição do status
  /// </summary>
  public string Motivo { get; init; } = string.Empty;

  /// <summary>
  /// UF consultada
  /// </summary>
  public string UF { get; init; } = string.Empty;

  /// <summary>
  /// Ambiente consultado (1=Produção, 2=Homologação)
  /// </summary>
  public string Ambiente { get; init; } = string.Empty;

  /// <summary>
  /// Versão do aplicativo
  /// </summary>
  public string VersaoApp { get; init; } = string.Empty;

  /// <summary>
  /// Data/hora da consulta
  /// </summary>
  public DateTime DataHoraRecebimento { get; init; }

  /// <summary>
  /// Tempo médio de resposta do serviço
  /// </summary>
  public string? TempoMedio { get; init; }

  /// <summary>
  /// XML completo da resposta
  /// </summary>
  public string XmlRetorno { get; init; } = string.Empty;

  /// <summary>
  /// Indica se o serviço está operacional (cStat = 107)
  /// </summary>
  public bool ServicoOperacional => CodigoStatus == "107";
}
