# Fiscal CT-e - Integração SOAP com SEFAZ

Microserviço .NET para consulta de CT-e (Conhecimento de Transporte Eletrônico) via Web Services SOAP da SEFAZ.

## 🎯 Objetivo

Consumir os Web Services oficiais de CT-e em homologação/produção:

- ✅ **CTeStatusServico** - Verificar status do serviço SEFAZ
- ✅ **CTeConsulta** - Consultar CT-e por chave de acesso (44 dígitos)

## 🏗️ Arquitetura

```
┌─────────────────┐
│  App Principal  │
└────────┬────────┘
         │ REST
         ▼
┌─────────────────┐
│ Fiscal.Cte.Api  │  (ASP.NET Core Web API)
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  Application    │  (Serviços, DTOs)
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│ Infrastructure  │  (SOAP Clients, Certificado, XML)
└────────┬────────┘
         │ SOAP + mTLS
         ▼
┌─────────────────┐
│  SEFAZ / SPED   │
└─────────────────┘
```

## 📁 Estrutura do Projeto

```
/Fiscal.Cte
├── src/
│   ├── Fiscal.Cte.Domain          # Entidades e Value Objects
│   │   └── ValueObjects/
│   │       ├── ChaveCTe.cs
│   │       └── Ambiente.cs
│   │
│   ├── Fiscal.Cte.Application     # Casos de uso e DTOs
│   │   ├── Services/
│   │   │   └── CTeService.cs
│   │   └── DTOs/
│   │       ├── CTeStatusServicoRequest.cs
│   │       ├── CTeStatusServicoResponse.cs
│   │       ├── CTeConsultaRequest.cs
│   │       └── CTeConsultaResponse.cs
│   │
│   ├── Fiscal.Cte.Infrastructure  # SOAP, Certificado, XML
│   │   ├── Certificates/
│   │   │   └── CertificateService.cs
│   │   ├── SoapClients/
│   │   │   ├── CTeStatusServicoClient.cs
│   │   │   └── CTeConsultaClient.cs
│   │   ├── CTeWebServiceOptions.cs
│   │   └── Xml/
│   │
│   └── Fiscal.Cte.Api             # REST API
│       ├── Controllers/
│       │   └── CTeController.cs
│       ├── Program.cs
│       └── appsettings.json
│
├── Fiscal.Cte.sln
└── README.md
```

## 🚀 Como Executar

### 1. Pré-requisitos

- ✅ .NET 9.0 SDK
- ✅ Certificado digital A1 (PFX) válido
- ✅ Credenciamento CT-e na SEFAZ
- ✅ CNPJ e Inscrição Estadual ativos

### 2. Configurar Certificado

Edite `src/Fiscal.Cte.Api/appsettings.json`:

```json
{
  "CTeWebService": {
    "Certificate": {
      "PfxPath": "/caminho/para/certificado.pfx",
      "Password": "senha_do_certificado"
    }
  }
}
```

### 3. Build e Run

```bash
# Restaurar dependências
dotnet restore

# Build
dotnet build

# Executar API
cd src/Fiscal.Cte.Api
dotnet run
```

A API estará disponível em: `https://localhost:7000` (ou porta configurada)

### 4. Acessar Swagger

Abra o navegador em: `https://localhost:7000`

Você verá a documentação interativa da API com todos os endpoints disponíveis.

## 📡 Endpoints Disponíveis

### 1. Health Check

```http
GET /api/cte/health
```

**Response:**

```json
{
  "status": "healthy",
  "timestamp": "2025-12-17T12:00:00Z",
  "service": "Fiscal.Cte.Api"
}
```

### 2. Consultar Status do Serviço

```http
GET /api/cte/status?ambiente=2&uf=RS
```

**Parâmetros:**

- `ambiente`: 1=Produção, 2=Homologação (padrão: 2)
- `uf`: Sigla do estado (padrão: RS)

**Response (Sucesso - cStat 107):**

```json
{
  "codigoStatus": "107",
  "motivo": "Serviço em Operação",
  "uf": "43",
  "ambiente": "2",
  "versaoApp": "RS20241210171448",
  "dataHoraRecebimento": "2025-12-17T12:00:00",
  "tempoMedio": "1",
  "xmlRetorno": "<?xml version=\"1.0\"?>...",
  "servicoOperacional": true
}
```

### 3. Consultar CT-e por Chave

```http
GET /api/cte/consulta/{chave}?ambiente=2
```

**Parâmetros:**

- `chave`: Chave de acesso do CT-e (44 dígitos)
- `ambiente`: 1=Produção, 2=Homologação (padrão: 2)

**Exemplo:**

```http
GET /api/cte/consulta/43211012345678901234567890123456789012345678?ambiente=2
```

**Response:**

```json
{
  "codigoStatus": "100",
  "motivo": "Autorizado o uso do CT-e",
  "chave": "43211012345678901234567890123456789012345678",
  "protocolo": "943210000123456",
  "situacao": "Autorizado",
  "dataHoraProcessamento": "2025-12-17T12:00:00",
  "xmlRetorno": "<?xml version=\"1.0\"?>..."
}
```

## 🔧 Configuração Avançada

### Alterar Ambiente Padrão

```json
{
  "CTeWebService": {
    "AmbientePadrao": "Producao", // ou "Homologacao"
    "TimeoutSeconds": 60
  }
}
```

### URLs Personalizadas

```json
{
  "CTeWebService": {
    "Urls": {
      "BaseUrlHomologacao": "https://cte.svrs.rs.gov.br/ws",
      "BaseUrlProducao": "https://cte.svrs.rs.gov.br/ws"
    }
  }
}
```

## 🐛 Troubleshooting

### Erro: "Certificado não carregado"

**Solução:**

1. Verifique se o caminho do PFX está correto
2. Confirme a senha do certificado
3. Verifique a data de validade do certificado

```bash
# Ver informações do certificado (Linux/Mac)
openssl pkcs12 -info -in certificado.pfx -noout
```

### Erro: "The SSL connection could not be established"

**Solução:**

- Certifique-se de que o certificado possui chave privada
- Verifique se o certificado é da cadeia ICP-Brasil
- Confirme que TLS 1.2+ está habilitado

### Erro: cStat != 107

**Códigos comuns:**

- `108` - Serviço paralisado momentaneamente
- `109` - Serviço paralisado sem previsão
- `656` - Reject: CNPJ não credenciado

## 📊 Logs Fiscais

Todos os logs incluem:

- ✅ XML enviado (request)
- ✅ XML recebido (response)
- ✅ Timestamp
- ✅ Ambiente (homologação/produção)
- ✅ Status codes

**Exemplo de log:**

```
info: Fiscal.Cte.Infrastructure.SoapClients.CTeStatusServicoClient[0]
      Consultando status do serviço CT-e. Ambiente: Homologacao, UF: RS

dbug: Fiscal.Cte.Infrastructure.SoapClients.CTeStatusServicoClient[0]
      XML Enviado:
      <?xml version="1.0" encoding="utf-8"?>
      <consStatServCTe xmlns="http://www.portalfiscal.inf.br/cte" versao="4.00">
        <tpAmb>2</tpAmb>
        <xServ>STATUS</xServ>
      </consStatServCTe>

info: Fiscal.Cte.Infrastructure.SoapClients.CTeStatusServicoClient[0]
      Status recebido - Código: 107, Motivo: Serviço em Operação
```

## 📚 Documentação Oficial

- [Layout CT-e 4.00](https://www.nfe.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=Iy/5qol1YbE=)
- [Manual de Integração CT-e](https://www.cte.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=/fwLvLUSmU8=)
- [Códigos de Status SEFAZ](https://www.nfe.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=7VgsRAHqB/U=)

## 🎓 Próximos Passos

Após validar Status e Consulta:

1. ✅ Implementar eventos (Cancelamento, Carta de Correção)
2. ✅ Implementar emissão de CT-e
3. ✅ Adicionar retry policies e circuit breakers
4. ✅ Implementar cache de consultas
5. ✅ Adicionar testes unitários e de integração

## 📝 Licença

Este projeto é um exemplo educacional para integração com CT-e SEFAZ.

---

**🎯 Regra de Ouro:**

> Sempre comece perguntando à SEFAZ se ela está viva (Status). Nunca comece emitindo CT-e.
