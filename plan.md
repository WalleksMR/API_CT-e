Sefaz Virtual Rio Grande do Sul - (SVRS) e Sefaz Virtual de Contingência do RS (SVC-RS)
Serviço Versão URL
qrcode 4.00 https://dfe-portal.svrs.rs.gov.br/cte/qrCode
CteStatusServicoV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeStatusServicoV4/CTeStatusServicoV4.asmx
CteConsultaV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeConsultaV4/CTeConsultaV4.asmx
CteRecepcaoEventoV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeRecepcaoEventoV4/CTeRecepcaoEventoV4.asmx
CTeRecepcaoOSV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeRecepcaoOSV4/CTeRecepcaoOSV4.asmx
CTeRecepcaoSincV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeRecepcaoSincV4/CTeRecepcaoSincV4.asmx
CTeRecepcaoGTVeV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeRecepcaoGTVeV4/CTeRecepcaoGTVeV4.asmx
CTeRecepcaoSimpV4 4.00 https://cte.svrs.rs.gov.br/ws/CTeRecepcaoSimpV4/CTeRecepcaoSimpV4.asmx

🧭 Plano de Ação — Integração CT-e via SOAP
🎯 Objetivo

Consumir com sucesso os Web Services oficiais de CT-e (consulta, status e eventos), em homologação, com arquitetura pronta para produção.

FASE 0 — Decisão de Arquitetura (obrigatória)
0.1 Linguagem e stack

✔ Backend fiscal em .NET / C#
✔ Projeto isolado (microserviço fiscal)

[App principal]
↓ REST
[Microserviço Fiscal .NET]
↓ SOAP
[SEFAZ / SPED]

Motivo: SOAP + XML + certificado = .NET é o padrão do mercado fiscal.

0.2 Escopo inicial (NÃO tente tudo)

Começar somente com:

CTeStatusServico

CTeConsulta

❌ Não emitir CT-e ainda
❌ Não eventos
❌ Não MDF-e

FASE 1 — Pré-requisitos legais e técnicos
1.1 Empresa e SEFAZ

CNPJ ativo

Inscrição Estadual válida

Credenciamento CT-e na
Secretaria da Fazenda

1.2 Certificado digital

Tipo: A1 (PFX)

Associado ao CNPJ emissor

Cadeia ICP-Brasil válida

ICP-Brasil

Checklist:

Senha correta

Data de validade

Testado localmente

1.3 Ambiente

Homologação

URLs corretas por estado

WSDLs oficiais

FASE 2 — Preparação técnica
2.1 Documentação oficial

Estudar:

Layout CT-e 4.00

XSDs

Namespaces

Tipos de retorno e rejeições

Tudo pertencente ao
SPED

2.2 Infraestrutura

Garantir:

TLS 1.2+

mTLS habilitado

Relógio sincronizado (NTP)

UTF-8

FASE 3 — Projeto base (.NET)
3.1 Estrutura sugerida
/Fiscal.Cte
├─ Application
│ ├─ Services
│ └─ DTOs
├─ Infrastructure
│ ├─ SoapClients
│ ├─ Certificates
│ └─ Xml
├─ Domain
│ └─ ValueObjects
└─ Api (opcional)

3.2 Responsabilidades claras

Certificates → carregar A1

SoapClients → comunicação SEFAZ

Xml → serialização, assinatura

Services → regras fiscais

FASE 4 — Primeira chamada oficial (Hello World fiscal)
4.1 Implementar CTeStatusServico

Objetivo:

Validar:

Certificado

SOAP

Endpoint

Parsing da resposta

Critério de sucesso:

cStat = 107
xMotivo = Serviço em Operação

📌 Se isso funcionar, 90% da infra está correta.

4.2 Logs fiscais

Desde o primeiro dia:

XML enviado

XML recebido

Data/hora

Ambiente

FASE 5 — Consulta de CT-e
5.1 Implementar CTeConsulta

Entrada: chave de 44 dígitos

Retorno: status, protocolo, situação

5.2 Validações

CT-e existente

CT-e cancelado

CT-e inexistente

Ambiente errado

FASE 6 — Preparação para produção
6.1 Checklist final

Separação clara:

homologação

produção

Certificados distintos

Logs seguros

Timezone correto

Retentativas controladas

6.2 Go-Live

Somente após:

Status OK

Consulta OK

Logs validados

Certificado válido

🧠 Regra de ouro

Nunca comece emitindo CT-e.
Sempre comece perguntando à SEFAZ se ela está viva.

Próximo passo

No próximo passo posso:

Montar o projeto base em .NET

Implementar CTeStatusServicoV4 passo a passo

Mostrar configuração real do certificado A1

Simular erros comuns e como debugar
