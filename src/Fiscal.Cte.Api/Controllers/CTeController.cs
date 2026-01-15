using Fiscal.Cte.Application.DTOs;
using Fiscal.Cte.Application.Services;
using Fiscal.Cte.Domain.ValueObjects;
using Fiscal.Cte.Infrastructure.Certificates;
using Microsoft.AspNetCore.Mvc;

namespace Fiscal.Cte.Api.Controllers;

/// <summary>
/// Controller para operações de CT-e
/// </summary>
[ApiController]
[Route("api/cte")]
[Produces("application/json")]
public class CTeController : ControllerBase
{
  private readonly ILogger<CTeController> _logger;
  private readonly CTeService _cteService;
  private readonly CertificateService _certificateService;

  public CTeController(ILogger<CTeController> logger, CTeService cteService, CertificateService certificateService)
  {
    _logger = logger;
    _cteService = cteService;
    _certificateService = certificateService;
  }

  /// <summary>
  /// Consulta o status do serviço CT-e na SEFAZ
  /// </summary>
  /// <param name="ambiente">1=Produção, 2=Homologação</param>
  /// <param name="uf">Sigla do estado (ex: RS, SP)</param>
  /// <returns>Status do serviço</returns>
  [HttpGet("status")]
  [ProducesResponseType(typeof(CTeStatusServicoResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult<CTeStatusServicoResponse>> ConsultarStatus(
      [FromQuery] int ambiente = 2,
      [FromQuery] string uf = "RS")
  {
    try
    {
      var request = new CTeStatusServicoRequest
      {
        Ambiente = (Ambiente)ambiente,
        UF = uf.ToUpper()
      };

      var response = await _cteService.ConsultarStatusServicoAsync(request);
      return Ok(response);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Erro ao consultar status do serviço CT-e");
      return StatusCode(500, new { error = "Erro ao consultar status", message = ex.Message });
    }
  }

  /// <summary>
  /// Consulta um CT-e pela chave de acesso
  /// </summary>
  /// <param name="chave">Chave de acesso do CT-e (44 dígitos)</param>
  /// <param name="ambiente">1=Produção, 2=Homologação</param>
  /// <returns>Dados do CT-e</returns>
  [HttpGet("consulta/{chave}")]
  [ProducesResponseType(typeof(CTeConsultaResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult<CTeConsultaResponse>> ConsultarCTe(
      string chave,
      [FromQuery] int ambiente = 2)
  {
    try
    {
      var chaveCTe = ChaveCTe.Criar(chave);

      var request = new CTeConsultaRequest
      {
        Chave = chaveCTe,
        Ambiente = (Ambiente)ambiente
      };

      var response = await _cteService.ConsultarCTeAsync(request);
      return Ok(response);
    }
    catch (ArgumentException ex)
    {
      _logger.LogWarning(ex, "Chave de CT-e inválida: {Chave}", chave);
      return BadRequest(new { error = "Chave inválida", message = ex.Message });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Erro ao consultar CT-e: {Chave}", chave);
      return StatusCode(500, new { error = "Erro ao consultar CT-e", message = ex.Message });
    }
  }

  /// <summary>
  /// Obtém informações do certificado digital carregado
  /// </summary>
  [HttpGet("certificate-info")]
  [ProducesResponseType(typeof(CertificateInfo), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public IActionResult GetCertificateInfo()
  {
    try
    {
      var info = _certificateService.GetCertificateInfo();
      return Ok(info);
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { error = "Certificado não carregado", message = ex.Message });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Erro ao obter informações do certificado");
      return StatusCode(500, new { error = "Erro interno", message = ex.Message });
    }
  }

  /// <summary>
  /// Endpoint de health check
  /// </summary>
  [HttpGet("health")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  public IActionResult Health()
  {
    return Ok(new
    {
      status = "healthy",
      timestamp = DateTime.UtcNow,
      service = "Fiscal.Cte.Api"
    });
  }
}