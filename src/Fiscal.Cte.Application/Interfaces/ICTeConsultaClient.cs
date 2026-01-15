using Fiscal.Cte.Application.DTOs;

namespace Fiscal.Cte.Application.Interfaces;

/// <summary>
/// Interface para cliente do serviço CTeConsulta
/// </summary>
public interface ICTeConsultaClient
{
  Task<CTeConsultaResponse> ConsultarCTeAsync(CTeConsultaRequest request);
}
