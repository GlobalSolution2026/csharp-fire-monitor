# Fire Monitor Brasil

Sistema de monitoramento de focos de incendio em territorio brasileiro utilizando dados da NASA FIRMS (Fire Information for Resource Management System).

## Motivação

O Brasil enfrenta desafios significativos no monitoramento e combate a queimadas, especialmente na Amazonia, Pantanal e Cerrado. Este projeto foi desenvolvido como parte da Global Solution da faculdade, com o objetivo de criar uma ferramenta simples que permite consultar focos de incendio detectados por satelites da NASA em cada estado brasileiro.

## Como funciona

1. O sistema consome a API pública da NASA FIRMS (satelites VIIRS S-NPP e NOAA-20)
2. Os dados de focos de incendio sao baixados e armazenados em arquivo JSON (`focos.json`)
3. O usuario digita o nome ou sigla de um estado e visualiza todos os focos detectados
4. E possivel listar todos os estados disponiveis com o comando `listar`

## Tecnologias

- .NET 8 (Console Application)
- Armazenamento em arquivo JSON
- API NASA FIRMS (VIIRS S-NPP NRT)
- Injeção de Dependencia (Microsoft.Extensions.DependencyInjection)

## Conceitos de POO implementados

| Conceito | Onde |
|---|---|
| Classe Abstrata | `Satellite` (Models/Satellite.cs), `Alert` (Models/Alert.cs) |
| Herança | `ViirsSNPP`, `NOAA20`, `Modis` herdam de `Satellite`; `FireAlert`, `CriticalAlert` herdam de `Alert` |
| Polimorfismo | `GetOrbitInfo()` e `GetAlertMessage()` sobrescritos em cada classe derivada |
| Interface | `INasaService` para desacoplamento do servico de API |
| Injeção de Dependencia | `INasaService` e `FireDataStore` registrados via DI container |
| Classe Estatica | `BrazilStates` com dados geograficos dos estados |
| Struct | `GeoCoordinate` (struct readonly) para representar coordenadas |
| Partial Class | `Program` dividido em `Program.cs` e `Program.Actions.cs` |
| Tratamento de Exceções | Try-catch em chamadas de API e parse de dados |

## Como executar

```bash
dotnet run --project FireMonitor/FireMonitor.csproj
```

### Comandos

- Digite o nome do estado (ex: `Sao Paulo` ou `SP`) para ver os focos
- Digite `listar` ou `lista` para ver todos os estados
- Digite `0` para sair

## Estrutura do projeto

```
FireMonitor/
├── Config/            - Configuracoes (NasaSettings)
├── Models/            - Entidades de dominio (FireSpot, Satellite, Alert, GeoCoordinate...)
├── Services/          - Logica de negocio (NasaService, FireDataStore, BrazilStates...)
├── Program.cs         - Entry point e configuracao DI
├── Program.Actions.cs - Metodos de UI (partial class)
├── appsettings.json   - Configuracao da API NASA
└── FireMonitor.csproj
```

## Evidencias de execução

### 1. Execução inicial com atualizacao de dados

### 2. Consulta de um estado com focos detectados

### 3. Comando `listar` exibindo todos os estados

## Fluxo do programa

Veja o diagrama de fluxo em [FLUXO.md](FLUXO.md).
