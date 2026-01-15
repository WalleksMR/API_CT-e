namespace Fiscal.Cte.Infrastructure;

/// <summary>
/// Configurações dos Web Services CT-e
/// </summary>
public sealed class CTeWebServiceOptions
{
  public const string SectionName = "CTeWebService";

  /// <summary>
  /// Ambiente padrão (Homologacao ou Producao)
  /// </summary>
  public string AmbientePadrao { get; set; } = "Homologacao";

  /// <summary>
  /// Configurações de certificado
  /// </summary>
  public CertificateOptions Certificate { get; set; } = new();

  /// <summary>
  /// URLs dos Web Services
  /// </summary>
  public WebServiceUrls Urls { get; set; } = new();

  /// <summary>
  /// Timeout das requisições em segundos
  /// </summary>
  public int TimeoutSeconds { get; set; } = 30;
}

public sealed class CertificateOptions
{
  /// <summary>
  /// Caminho do arquivo PFX
  /// </summary>
  public string PfxPath { get; set; } = string.Empty;

  /// <summary>
  /// Senha do certificado
  /// </summary>
  public string Password { get; set; } = string.Empty;
}

public sealed class WebServiceUrls
{
  /// <summary>
  /// URL base do SVRS Homologação
  /// </summary>
  public string BaseUrlHomologacao { get; set; } = "https://cte.svrs.rs.gov.br/ws";

  /// <summary>
  /// URL base do SVRS Produção
  /// </summary>
  public string BaseUrlProducao { get; set; } = "https://cte.svrs.rs.gov.br/ws";

  /// <summary>
  /// URL do CTeStatusServicoV4
  /// </summary>
  public string CTeStatusServicoV4 { get; set; } = "/CTeStatusServicoV4/CTeStatusServicoV4.asmx";

  /// <summary>
  /// URL do CTeConsultaV4
  /// </summary>
  public string CTeConsultaV4 { get; set; } = "/CTeConsultaV4/CTeConsultaV4.asmx";

  /// <summary>
  /// Obtém URL completa do serviço de status
  /// </summary>
  public string GetStatusServiceUrl(bool isProducao) =>
      (isProducao ? BaseUrlProducao : BaseUrlHomologacao) + CTeStatusServicoV4;

  /// <summary>
  /// Obtém URL completa do serviço de consulta
  /// </summary>
  public string GetConsultaServiceUrl(bool isProducao) =>
      (isProducao ? BaseUrlProducao : BaseUrlHomologacao) + CTeConsultaV4;
}
