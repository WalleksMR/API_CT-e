namespace Fiscal.Cte.Domain.ValueObjects;

/// <summary>
/// Value Object representando a Chave de Acesso do CT-e (44 dígitos)
/// </summary>
public sealed class ChaveCTe
{
  public string Valor { get; }

  private ChaveCTe(string valor)
  {
    Valor = valor;
  }

  public static ChaveCTe Criar(string chave)
  {
    if (string.IsNullOrWhiteSpace(chave))
      throw new ArgumentException("Chave do CT-e não pode ser vazia.", nameof(chave));

    var chaveLimpa = chave.Replace(" ", "").Replace("-", "");

    if (chaveLimpa.Length != 44)
      throw new ArgumentException("Chave do CT-e deve conter exatamente 44 dígitos.", nameof(chave));

    if (!long.TryParse(chaveLimpa, out _))
      throw new ArgumentException("Chave do CT-e deve conter apenas números.", nameof(chave));

    return new ChaveCTe(chaveLimpa);
  }

  public override string ToString() => Valor;

  public override bool Equals(object? obj) =>
      obj is ChaveCTe other && Valor == other.Valor;

  public override int GetHashCode() => Valor.GetHashCode();
}
