namespace Fiscal.Cte.Application.DTOs;

/// <summary>
/// Response da consulta de CT-e
/// </summary>
public sealed record CTeConsultaResponse
{
  /// <summary>
  /// Código do status
  /// </summary>
  public string CodigoStatus { get; init; } = string.Empty;

  /// <summary>
  /// Descrição do status
  /// </summary>
  public string Motivo { get; init; } = string.Empty;

  /// <summary>
  /// Chave do CT-e consultado
  /// </summary>
  public string Chave { get; init; } = string.Empty;

  /// <summary>
  /// Protocolo de autorização
  /// </summary>
  public string? Protocolo { get; init; }

  /// <summary>
  /// Situação do CT-e (Autorizado, Cancelado, etc)
  /// </summary>
  public string? Situacao { get; init; }

  /// <summary>
  /// XML completo da resposta
  /// </summary>
  public string XmlRetorno { get; init; } = string.Empty;

  /// <summary>
  /// Data/hora do processamento
  /// </summary>
  public DateTime DataHoraProcessamento { get; init; }
}
