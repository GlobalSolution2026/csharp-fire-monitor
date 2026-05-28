Glauco Heitor - RM 555978

Victor Freire - RM 556191

Enrico Ricarte - RM 558571

Pedro Gaspar - RM 554887

Pedro Henrique - RM 556278

# Orbita Alerta Brasil

Sistema de monitoramento de focos de incendio em territorio brasileiro utilizando dados da NASA FIRMS (Fire Information for Resource Management System).

## Motivação

O Brasil enfrenta desafios significativos no monitoramento e combate a queimadas, especialmente na Amazonia, Pantanal e Cerrado. Este projeto foi desenvolvido como parte da Global Solution da faculdade, com o objetivo de criar uma ferramenta simples que permite consultar focos de incendio detectados por satelites da NASA em cada estado brasileiro.

## Como funciona

1. O sistema consome a API pública da NASA FIRMS (satelites VIIRS S-NPP e NOAA-20)
2. Os dados de focos de incendio sao baixados e armazenados em arquivo JSON (`focos.json`)
3. O usuario digita o nome ou sigla de um estado e visualiza todos os focos detectados
4. E possivel listar todos os estados disponiveis com o comando `listar`

## Documentos

- Veja o diagrama de fluxo em [FLUXO.md](FLUXO.md).
- [NASA FIRMS API](https://firms.modaps.eosdis.nasa.gov/api/)  
  API da NASA utilizada para obter dados de queimadas e focos de incêndio em tempo real via satélite.
  
## Tecnologias

- .NET 8 (Console Application)
- Armazenamento em arquivo JSON (manipulacao de arquivos)
- API NASA FIRMS (VIIRS S-NPP NRT)

## Conceitos de POO implementados

| Conceito | Onde |
|---|---|
| Classe Abstrata | `Satelite` (Models/Satelite.cs), `Alerta` (Models/Alerta.cs) |
| Herança | `ViirsSNPP`, `NOAA20`, `Modis` herdam de `Satelite`; `AlertaCritico` herda de `AlertaIncendio` que herda de `Alerta` |
| Polimorfismo | `GetInfoOrbita()` e `GetMensagem()` sobrescritos em cada classe derivada |
| Interface | `IServicoNasa` para desacoplamento do servico de API |
| Injeção de Dependencia | `IServicoNasa` registrado via `AddHttpClient` no DI container |
| Classe Estatica | `EstadosBrasil` com dados geograficos, `FabricaSatelite`, `FabricaAlerta` |
| Struct | `CoordenadaGeografica` (struct readonly) para representar coordenadas |
| Manipulacao de Arquivos | `ArmazenamentoDados` le/escreve `focos.json`; `ServicoNasa` le `example-response.json` como fallback |
| Tratamento de Exceções | Try-catch em chamadas de API e parse de dados |

### Comandos

- Digite o nome do estado (ex: `Sao Paulo` ou `SP`) para ver os focos
- Digite `listar` ou `lista` para ver todos os estados
- Digite `0` para sair

## Estrutura do projeto

```
FireMonitor/
├── Models/                 - Entidades de dominio
│   ├── Alerta.cs           - (abstrata + AlertaIncendio + AlertaCritico)
│   ├── CoordenadaGeografica.cs  - (struct)
│   ├── FocoIncendio.cs     - Entidade principal
│   ├── NivelRisco.cs       - (enum)
│   └── Satelite.cs         - (abstrata + ViirsSNPP + NOAA20 + Modis)
├── Services/               - Logica de negocio
│   ├── ArmazenamentoDados.cs   - Leitura/escrita JSON
│   ├── EstadosBrasil.cs        - Dados geograficos dos estados
│   ├── IServicoNasa.cs         - Interface da API
│   └── ServicoNasa.cs          - Consumo da API NASA
├── ConfiguracaoNasa.cs         - Configuracoes da API
├── Program.cs                  - Entry point
├── appsettings.json            - Chave e parametros da API
├── example-response.json       - Dados de fallback
└── focos.json                  - Gerado em execucao
```

## Evidencias de execução

*Inicializacao do programa com atualizacao de dados*

![Startup](Assets/StartUp.png)

*Comando `listar` exibindo todos os estados*

![Listar estados](Assets/Listar.png)

*Consulta de focos de incendio no estado de Sao Paulo*

![Consulta Sao Paulo](Assets/SaoPaulo.png)

*Consulta de focos de incendio no estado de Santa Catarina*

![Consulta Santa Catarina](Assets/SantaCatarina.png)
