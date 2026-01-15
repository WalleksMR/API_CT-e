using Fiscal.Cte.Application.DTOs;

namespace Fiscal.Cte.Application.Interfaces;

/// <summary>
/// Interface para cliente do serviço CTeStatusServico
/// </summary>
public interface ICTeStatusServicoClient
{
  Task<CTeStatusServicoResponse> ConsultarStatusAsync(CTeStatusServicoRequest request);
}
