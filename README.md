# Controle de Medicamentos

**Trabalho 02 - [Academia do Programador](https://www.academiadoprogramador.net/inicio) 2026**

Aplicação de console em C# para cadastro e gerenciamento de:
- Fornecedores
- Pacientes
- Medicamentos
- Funcionários
- Requisições de estoque (entrada e saída)

O sistema salva os dados em JSON no computador do usuário para manter os registros entre execuções.

## Funcionalidades

- Cadastro, edição, exclusão e visualização de fornecedores, pacientes, medicamentos e funcionários
- Controle de estoque por requisições:
  - Entrada de medicamentos registrada por funconários
  - Saída de medicamentos para pacientes

## Persistência de Dados

Os dados são armazenados em arquivo JSON no caminho:

`%LocalAppData%/ControleDeMedicamentos/dadosSalvos.json`

## Como Executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

### Passos

1. Abra a pasta do repositório.
2. Restaure e compile (opcional):

```bash
dotnet build ControleDeMedicamentos.sln
```

3. Execute a aplicação:

```bash
dotnet run --project ControleDeMedicamentos.ConsoleApp
```
