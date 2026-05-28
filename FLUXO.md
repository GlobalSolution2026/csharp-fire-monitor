# Diagrama de Fluxo - Fire Monitor Brasil

```
┌─────────────────────────────────────────────────┐
│                    INICIO                        │
│   Carrega appsettings.json                      │
│   Configura DI container                        │
│   (IServicoNasa, ArmazenamentoDados)            │
└────────────────────┬────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│           ATUALIZA DADOS DA NASA                 │
│                                                  │
│   ServicoNasa.BuscarDadosAsync()                 │
│        │                                         │
│        ├── API responde? ─── Sim ──> Parse JSON  │
│        │                             ou CSV      │
│        │                             │           │
│        │                             ▼           │
│        │                     Retorna              │
│        │                     List<FocoIncendio>   │
│        │                                         │
│        └── API falhou? ─── Sim ──> Chave "demo"? │
│                                        │         │
│                                   Sim ──> Le     │
│                                   example-       │
│                                   response.json  │
│                                   (fallback)     │
│                                        │         │
│                                   Nao ──> Propaga│
│                                   excecao        │
│                                                  │
│   ArmazenamentoDados.AdicionarNovosAsync()       │
│        │                                         │
│        ├── Carrega focos.json existente          │
│        ├── Remove duplicados                     │
│        │   (mesma lat/lon/data/satelite)         │
│        ├── Atribui IDs sequenciais               │
│        └── Salva tudo em focos.json              │
└────────────────────┬────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│               LOOP PRINCIPAL                     │
│                                                  │
│   Exibe prompt "> "                              │
│   Aguarda entrada do usuario                     │
│        │                                         │
│        ▼                                         │
│   ┌──────────┐                                   │
│   │  "0"?    ├──→ Encerra programa               │
│   └────┬─────┘                                   │
│        │ Nao                                     │
│        ▼                                         │
│   ┌──────────────┐                               │
│   │ "listar"/    ├──→ EstadosBrasil.Todos        │
│   │ "lista"?     │     Exibe nome + sigla        │
│   └──────┬───────┘     Volta ao loop             │
│          │ Nao                                   │
│          ▼                                       │
│   ┌──────────────────────┐                       │
│   │ Busca estado por     │                       │
│   │ nome ou sigla        │                       │
│   └──────┬───────────────┘                       │
│          │                                       │
│          ▼                                       │
│   ┌──────────┐                                   │
│   │ Achou?   ├──→ "Estado nao encontrado"        │
│   └────┬─────┘     Volta ao loop                 │
│        │ Sim                                     │
│        ▼                                         │
│   ┌──────────────────────────────────────┐       │
│   │ Carrega focos.json                   │       │
│   │ Filtra por regiao do estado          │       │
│   │ (EstadosBrasil.EstaDentro)           │       │
│   │ Ordena por intensidade (decrescente) │       │
│   │ Exibe:                               │       │
│   │  - Total de focos                    │       │
│   │  - Intensidade media e maxima        │       │
│   │  - Contagem por nivel de risco       │       │
│   │  - Satelites envolvidos              │       │
│   │  - Tabela dos 50 maiores focos       │       │
│   │ Volta ao loop                        │       │
│   └──────────────────────────────────────┘       │
└─────────────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│                     FIM                          │
│   "Programa encerrado."                          │
└─────────────────────────────────────────────────┘
```

## Hierarquia de Classes

```
Satelite (abstract)
├── ViirsSNPP
├── NOAA20
└── Modis

Alerta (abstract)
└── AlertaIncendio
    └── AlertaCritico

CoordenadaGeografica (struct)

NivelRisco (enum): Baixo | Medio | Alto
```

## Fluxo de Dados (Arquivos)

```
appsettings.json
  └── ConfiguracaoNasa (chave da API, URL, parametros)
         │
         ▼
ServicoNasa.BuscarDadosAsync()
  │
  ├── Sucesso na API ──> Parse JSON/CSV ──> List<FocoIncendio>
  │
  └── Falha + chave "demo" ──> Le example-response.json ──> List<FocoIncendio>
         │
         ▼
ArmazenamentoDados.AdicionarNovosAsync()
  │
  ├── Le focos.json (se existir)
  ├── Mescla dados novos (remove duplicatas)
  └── Escreve focos.json
         │
         ▼
Program.cs
  ├── Le focos.json via CarregarTodosAsync()
  ├── Filtra por estado via EstadosBrasil.EstaDentro()
  └── Exibe resultados no console
```
