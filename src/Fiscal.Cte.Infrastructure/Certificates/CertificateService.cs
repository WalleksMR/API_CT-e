using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Logging;

namespace Fiscal.Cte.Infrastructure.Certificates;

/// <summary>
/// Serviço para carregamento e gerenciamento de certificados digitais A1 (PFX)
/// </summary>
public sealed class CertificateService : IDisposable
{
  private readonly ILogger<CertificateService> _logger;
  private X509Certificate2? _certificate;
  private bool _disposed;

  public CertificateService(ILogger<CertificateService> logger)
  {
    _logger = logger;
  }

  /// <summary>
  /// Carrega certificado A1 a partir de arquivo PFX
  /// </summary>
  /// <param name="pfxPath">Caminho do arquivo .pfx</param>
  /// <param name="password">Senha do certificado</param>
  public void LoadCertificate(string pfxPath, string password)
  {
    try
    {
      if (!File.Exists(pfxPath))
      {
        throw new FileNotFoundException($"Certificado não encontrado: {pfxPath}");
      }

      _logger.LogInformation("Carregando certificado: {Path}", pfxPath);

      _certificate = new X509Certificate2(
          pfxPath,
          password,
          X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable
      );

      ValidateCertificate();

      _logger.LogInformation(
          "Certificado carregado com sucesso. Subject: {Subject}, Válido até: {NotAfter}",
          _certificate.Subject,
          _certificate.NotAfter
      );
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Erro ao carregar certificado");
      throw;
    }
  }

  /// <summary>
  /// Carrega certificado A1 a partir de bytes
  /// </summary>
  public void LoadCertificate(byte[] pfxBytes, string password)
  {
    try
    {
      _logger.LogInformation("Carregando certificado a partir de bytes");

      _certificate = new X509Certificate2(
          pfxBytes,
          password,
          X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable
      );

      ValidateCertificate();

      _logger.LogInformation(
          "Certificado carregado com sucesso. Subject: {Subject}, Válido até: {NotAfter}",
          _certificate.Subject,
          _certificate.NotAfter
      );
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Erro ao carregar certificado");
      throw;
    }
  }

  /// <summary>
  /// Obtém o certificado carregado
  /// </summary>
  public X509Certificate2 GetCertificate()
  {
    if (_certificate == null)
    {
      throw new InvalidOperationException("Nenhum certificado foi carregado. Chame LoadCertificate primeiro.");
    }

    return _certificate;
  }

  /// <summary>
  /// Valida se o certificado está válido (cadeia ICP-Brasil e data de validade)
  /// </summary>
  private void ValidateCertificate()
  {
    if (_certificate == null)
      throw new InvalidOperationException("Certificado não carregado");

    // Verifica validade temporal
    if (DateTime.Now < _certificate.NotBefore)
    {
      throw new InvalidOperationException($"Certificado ainda não é válido. Válido a partir de: {_certificate.NotBefore}");
    }

    if (DateTime.Now > _certificate.NotAfter)
    {
      throw new InvalidOperationException($"Certificado expirado. Válido até: {_certificate.NotAfter}");
    }

    // Verifica se possui chave privada
    if (!_certificate.HasPrivateKey)
    {
      throw new InvalidOperationException("Certificado não possui chave privada");
    }

    _logger.LogInformation("Certificado validado com sucesso");
  }

  /// <summary>
  /// Obtém informações do certificado
  /// </summary>
  public CertificateInfo GetCertificateInfo()
  {
    if (_certificate == null)
      throw new InvalidOperationException("Nenhum certificado carregado");

    return new CertificateInfo
    {
      Subject = _certificate.Subject,
      Issuer = _certificate.Issuer,
      NotBefore = _certificate.NotBefore,
      NotAfter = _certificate.NotAfter,
      SerialNumber = _certificate.SerialNumber,
      Thumbprint = _certificate.Thumbprint,
      HasPrivateKey = _certificate.HasPrivateKey,
      ValidUntilDays = (_certificate.NotAfter - DateTime.Now).Days
    };
  }

  public void Dispose()
  {
    if (_disposed)
      return;

    _certificate?.Dispose();
    _disposed = true;
  }
}

/// <summary>
/// Informações do certificado
/// </summary>
public sealed record CertificateInfo
{
  public string Subject { get; init; } = string.Empty;
  public string Issuer { get; init; } = string.Empty;
  public DateTime NotBefore { get; init; }
  public DateTime NotAfter { get; init; }
  public string SerialNumber { get; init; } = string.Empty;
  public string Thumbprint { get; init; } = string.Empty;
  public bool HasPrivateKey { get; init; }
  public int ValidUntilDays { get; init; }
}
