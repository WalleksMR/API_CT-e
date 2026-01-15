# 🚀 Quick Start Guide

## ⚡ Executar em 3 Passos

### 1. Configurar Certificado (opcional para testes iniciais)

Edite `src/Fiscal.Cte.Api/appsettings.json` e configure o caminho do seu certificado PFX:

```json
{
  "CTeWebService": {
    "Certificate": {
      "PfxPath": "/caminho/para/seu/certificado.pfx",
      "Password": "senha-do-certificado"
    }
  }
}
```

> ⚠️ **Nota**: Se você não tiver um certificado ainda, a API irá iniciar normalmente mas falhará ao fazer requisições SOAP. Configure o certificado antes de testar os endpoints.

### 2. Executar a API

```bash
cd src/Fiscal.Cte.Api
dotnet run
```

Você verá:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### 3. Acessar o Swagger

Abra seu navegador em: **http://localhost:5000** ou **https://localhost:5001**

Você verá a documentação interativa da API com todos os endpoints disponíveis.

## 📡 Testar os Endpoints

### Health Check (não requer certificado)

```http
GET http://localhost:5000/api/cte/health
```

**Resposta esperada:**

```json
{
  "status": "healthy",
  "timestamp": "2025-12-17T12:00:00Z",
  "service": "Fiscal.Cte.Api"
}
```

### Consultar Status do Serviço (requer certificado)

```http
GET http://localhost:5000/api/cte/status?ambiente=2&uf=RS
```

**Parâmetros:**

- `ambiente`: 1=Produção, 2=Homologação (padrão)
- `uf`: Sigla do estado (RS, SP, etc.)

**Resposta de sucesso (cStat = 107):**

```json
{
  "codigoStatus": "107",
  "motivo": "Serviço em Operação",
  "uf": "43",
  "ambiente": "2",
  "versaoApp": "RS20241210171448",
  "servicoOperacional": true
}
```

### Consultar CT-e (requer certificado)

```http
GET http://localhost:5000/api/cte/consulta/43211012345678901234567890123456789012345678?ambiente=2
```

**Parâmetros:**

- `chave`: Chave de 44 dígitos do CT-e
- `ambiente`: 1=Produção, 2=Homologação

## 🧪 Usando cURL

### Health Check

```bash
curl http://localhost:5000/api/cte/health
```

### Status do Serviço

```bash
curl "http://localhost:5000/api/cte/status?ambiente=2&uf=RS"
```

### Consulta CT-e

```bash
curl "http://localhost:5000/api/cte/consulta/43211012345678901234567890123456789012345678?ambiente=2"
```

## 🔧 Ambientes

### Homologação (padrão)

- Ambiente seguro para testes
- Não afeta dados reais
- Use `ambiente=2` nos endpoints

### Produção

- Dados reais
- Requer certificado válido em produção
- Use `ambiente=1` nos endpoints

## ❓ Problemas Comuns

### "Certificado não carregado"

✅ **Solução**: Configure o PFX e senha em `appsettings.json`

### "The SSL connection could not be established"

✅ **Solução**: Verifique se o certificado possui chave privada e é ICP-Brasil

### "Serviço paralisado" (cStat 108/109)

✅ **Solução**: A SEFAZ está em manutenção. Aguarde e tente novamente.

## 📚 Próximos Passos

1. ✅ Teste o endpoint `/health`
2. ✅ Configure seu certificado
3. ✅ Teste `/status` para validar integração SEFAZ
4. ✅ Teste `/consulta/{chave}` com uma chave válida
5. ✅ Leia o [README.md](../README.md) completo

## 🎯 Regra de Ouro

> **Sempre comece testando o status do serviço** antes de tentar consultar CT-es. Se o status retornar `107`, sua infraestrutura está 90% correta!

---

💡 **Dica**: Use o Swagger UI para testar interativamente todos os endpoints sem precisar escrever código!
