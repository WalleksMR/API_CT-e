using System.Net;
using System.Text;
using System.Xml;
using Fiscal.Cte.Application.DTOs;
using Fiscal.Cte.Application.Interfaces;
using Fiscal.Cte.Infrastructure.Certificates;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Fiscal.Cte.Infrastructure.SoapClients;

/// <summary>
/// Cliente SOAP para o serviço CTeConsultaV4 usando HttpClient
/// </summary>
public sealed class CTeConsultaClient : ICTeConsultaClient
{
  private readonly ILogger<CTeConsultaClient> _logger;
  private readonly CTeWebServiceOptions _options;
  private readonly CertificateService _certificateService;
  private readonly HttpClient _httpClient;

  public CTeConsultaClient(
      ILogger<CTeConsultaClient> logger,
      IOptions<CTeWebServiceOptions> options,
      CertificateService certificateService)
  {
    _logger = logger;
    _options = options.Value;
    _certificateService = certificateService;

    // Configurar HttpClient com certificado
    var handler = new HttpClientHandler();
    handler.ClientCertificateOptions = ClientCertificateOption.Manual;
    handler.SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13;

    try
    {
      handler.ClientCertificates.Add(_certificateService.GetCertificate());
    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, "Certificado não carregado no cliente. Configure antes de usar.");
    }

    _httpClient = new HttpClient(handler);
    _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
  }

  /// <summary>
  /// Consulta um CT-e pela chave de acesso
  /// </summary>
  public async Task<CTeConsultaResponse> ConsultarCTeAsync(CTeConsultaRequest request)
  {
    var isProducao = request.Ambiente == Domain.ValueObjects.Ambiente.Producao;
    var serviceUrl = _options.Urls.GetConsultaServiceUrl(isProducao);

    _logger.LogInformation(
        "Consultando CT-e. Chave: {Chave}, Ambiente: {Ambiente}, URL: {Url}",
        request.Chave,
        request.Ambiente,
        serviceUrl
    );

    var xmlEnvio = CriarXmlConsultaCTe(request);
    _logger.LogDebug("XML Enviado:\n{Xml}", xmlEnvio);

    var xmlRetorno = await EnviarRequisicaoSoapAsync(serviceUrl, xmlEnvio, "cteConsultaCT");
    _logger.LogDebug("XML Recebido:\n{Xml}", xmlRetorno);

    var response = ParsearResposta(xmlRetorno, request.Chave.Valor);

    _logger.LogInformation(
        "Consulta CT-e concluída - Código: {Codigo}, Motivo: {Motivo}",
        response.CodigoStatus,
        response.Motivo
    );

    return response;
  }

  /// <summary>
  /// Cria o XML de consulta de CT-e conforme layout CT-e 4.00
  /// </summary>
  private string CriarXmlConsultaCTe(CTeConsultaRequest request)
  {
    var xml = new StringBuilder();
    xml.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
    xml.AppendLine("<consSitCTe xmlns=\"http://www.portalfiscal.inf.br/cte\" versao=\"4.00\">");
    xml.AppendLine($"  <tpAmb>{(int)request.Ambiente}</tpAmb>");
    xml.AppendLine($"  <xServ>CONSULTAR</xServ>");
    xml.AppendLine($"  <chCTe>{request.Chave.Valor}</chCTe>");
    xml.AppendLine("</consSitCTe>");

    return xml.ToString();
  }

  /// <summary>
  /// Envia requisição SOAP para a SEFAZ com mTLS usando HttpClient
  /// </summary>
  private async Task<string> EnviarRequisicaoSoapAsync(string serviceUrl, string xmlBody, string soapAction)
  {
    try
    {
      var soapEnvelope = CriarEnvelopeSOAP(xmlBody);

      var request = new HttpRequestMessage(HttpMethod.Post, serviceUrl);
      request.Headers.Add("SOAPAction", $"http://www.portalfiscal.inf.br/cte/wsdl/CTeConsultaV4/{soapAction}");
      request.Content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml");

      var response = await _httpClient.SendAsync(request);
      response.EnsureSuccessStatusCode();

      var responseContent = await response.Content.ReadAsStringAsync();

      // Extrair XML do envelope SOAP
      return ExtrairXmlResposta(responseContent);
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, "Erro HTTP ao enviar requisição SOAP para {Url}. Status: {StatusCode}",
          serviceUrl, ex.StatusCode);
      throw;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Erro ao enviar requisição SOAP para {Url}", serviceUrl);
      throw;
    }
  }

  /// <summary>
  /// Cria envelope SOAP 1.1
  /// </summary>
  private string CriarEnvelopeSOAP(string xmlBody)
  {
    var envelope = new StringBuilder();
    envelope.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
    envelope.AppendLine("<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">");
    envelope.AppendLine("  <soap:Body>");
    envelope.AppendLine("    <cteDadosMsg xmlns=\"http://www.portalfiscal.inf.br/cte/wsdl/CTeConsultaV4\">");
    envelope.AppendLine(xmlBody);
    envelope.AppendLine("    </cteDadosMsg>");
    envelope.AppendLine("  </soap:Body>");
    envelope.AppendLine("</soap:Envelope>");

    return envelope.ToString();
  }

  /// <summary>
  /// Extrai XML de resposta do envelope SOAP
  /// </summary>
  private string ExtrairXmlResposta(string soapResponse)
  {
    var xmlDoc = new XmlDocument();
    xmlDoc.LoadXml(soapResponse);

    var nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
    nsManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
    nsManager.AddNamespace("cte", "http://www.portalfiscal.inf.br/cte");

    // Tentar encontrar o nó de retorno
    var retornoNode = xmlDoc.SelectSingleNode("//cte:retConsSitCTe", nsManager);

    if (retornoNode != null)
    {
      return retornoNode.OuterXml;
    }

    // Se não encontrou, retornar o body inteiro
    var bodyNode = xmlDoc.SelectSingleNode("//soap:Body", nsManager);
    return bodyNode?.InnerXml ?? soapResponse;
  }

  /// <summary>
  /// Faz o parsing da resposta XML da consulta de CT-e
  /// </summary>
  private CTeConsultaResponse ParsearResposta(string xmlRetorno, string chave)
  {
    var xmlDoc = new XmlDocument();
    xmlDoc.LoadXml(xmlRetorno);

    var nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
    nsManager.AddNamespace("cte", "http://www.portalfiscal.inf.br/cte");

    var codigoStatus = xmlDoc.SelectSingleNode("//cte:cStat", nsManager)?.InnerText ?? string.Empty;
    var motivo = xmlDoc.SelectSingleNode("//cte:xMotivo", nsManager)?.InnerText ?? string.Empty;
    var protocolo = xmlDoc.SelectSingleNode("//cte:nProt", nsManager)?.InnerText;
    var dhRecbto = xmlDoc.SelectSingleNode("//cte:dhRecbto", nsManager)?.InnerText;

    // Determina situação baseada no código de status
    string? situacao = codigoStatus switch
    {
      "100" => "Autorizado",
      "101" => "Cancelado",
      "110" => "Uso Denegado",
      "205" => "Rejeição",
      _ => null
    };

    return new CTeConsultaResponse
    {
      CodigoStatus = codigoStatus,
      Motivo = motivo,
      Chave = chave,
      Protocolo = protocolo,
      Situacao = situacao,
      DataHoraProcessamento = DateTime.TryParse(dhRecbto, out var dt) ? dt : DateTime.Now,
      XmlRetorno = xmlRetorno
    };
  }
}
