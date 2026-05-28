# Diagrama de Fluxo - Fire Monitor Brasil

```
┌─────────────────────────────────────────────────┐
│                 INICIO                           │
│   Carrega configuracao (appsettings.json)        │
│   Configura DI container                         │
└────────────────────┬────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│         ATUALIZA DADOS DA NASA FIRMS             │
│                                                  │
│   ┌──────────┐    ┌──────────────────────┐       │
│   │ Sucesso? ├──→│ Salva em focos.json   │       │
│   └────┬─────┘    │ (formato JSON)        │       │
│        │          └──────────────────────┘       │
│        │ Não                                      │
│        ▼                                          │
│   ┌──────────────────────┐                        │
│   │ Usa focos.json       │                        │
│   │ existente            │                        │
│   └──────────────────────┘                        │
└────────────────────┬────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│         ATUALIZA DADOS DA NASA FIRMS             │
│                                                  │
│   ┌──────────┐    ┌──────────────────────┐       │
│   │ Sucesso? ├───→│ Salva novos registros│       │
│   └────┬─────┘    │ no banco SQLite       │       │
│        │          └──────────────────────┘       │
│        │ Não                                      │
│        ▼                                          │
│   ┌──────────────────────┐                        │
│   │ Usa dados existentes │                        │
│   └──────────────────────┘                        │
└────────────────────┬────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│              LOOP PRINCIPAL                      │
│                                                  │
│   Exibe prompt "> "                              │
│   Aguarda entrada do usuario                     │
│        │                                         │
│        ▼                                         │
│   ┌──────────┐                                   │
│   │  "0"?    ├──→ Encerra programa               │
│   └────┬─────┘                                   │
│        │ Não                                     │
│        ▼                                         │
│   ┌──────────────┐                               │
│   │ "listar"/    ├──→ Lista estados (nome+sigla) │
│   │ "lista"?     │     Volta ao loop             │
│   └──────┬───────┘                               │
│          │ Não                                   │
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
│   │ Busca focos no arquivo para o estado  │       │
│   │ Exibe: total, intensidade, risco,    │       │
│   │        satelites, lista de focos     │       │
│   │ Volta ao loop                        │       │
│   └──────────────────────────────────────┘       │
│                                                  │
└─────────────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────┐
│                 FIM                              │
│   "Programa encerrado."                          │
└─────────────────────────────────────────────────┘
```

## Fluxo de Atualizacao de Dados

```
Programa inicia
       │
       ▼
Chama NasaService.FetchFireDataAsync()
       │
       ├──── API responde? ──── Sim ───> Parse JSON/CSV
       │                                         │
       │                                         ▼
       │                                  Cria FireSpot objects
       │                                         │
       │                                         ▼
       │                                  Retorna lista de FireSpot
       │
       └──── API falhou? ──── Sim ───> Chave "demo"?
                                              │
                                         Sim ──> Carrega example-response.json
                                         Nao ──> Propaga excecao
       │
       ▼
FireDataStore.AddNewAsync():
  ├── Carrega focos.json existente
  ├── Remove duplicados (mesma lat/lon/data/satelite)
  ├── Atribui IDs sequenciais
  └── Salva tudo em focos.json
```

## Hierarquia de Classes (POO)

```
Satellite (abstract)
├── ViirsSNPP
├── NOAA20
└── Modis

Alert (abstract)
└── FireAlert
    └── CriticalAlert

GeoCoordinate (struct)
```
