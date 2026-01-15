namespace Fiscal.Cte.Domain.ValueObjects;

/// <summary>
/// Ambiente de operação (Homologação ou Produção)
/// </summary>
public enum Ambiente
{
  /// <summary>
  /// Homologação (testes)
  /// </summary>
  Homologacao = 2,

  /// <summary>
  /// Produção
  /// </summary>
  Producao = 1
}
