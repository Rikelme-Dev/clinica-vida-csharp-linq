# Clínica Vida+ — Atividade IV - C# e LINQ

Projeto ASP.NET Core MVC com dados em memória para a atividade de estruturas de controle e coleções em C#.

## Requisitos implementados

- Quatro especialidades e seis médicos em `Models/ClinicaEmMemoria.cs`.
- `MedicosController.Index` com filtro opcional por `especialidadeId`, usando `Where` e `OrderBy`.
- `MedicosController.Details` com `404 Not Found` quando o médico não existe.
- Views tipadas de listagem e detalhes.
- Contagem de médicos por especialidade em `Dictionary<int, int>`.

## Execução local

Com o .NET 8 SDK instalado:

```bash
dotnet restore
dotnet run
```

Rotas de conferência:

- `/Medicos`
- `/Medicos?especialidadeId=1`
- `/Medicos/Details/999`
- `/Especialidades`

## Publicação exigida pela atividade

Este diretório foi preparado na branch local `feature/medicos-em-memoria`. Antes de entregar:

1. Crie um repositório **público** no GitHub.
2. Execute `git add .` e `git commit -m "Implementa médicos em memória com LINQ"`.
3. Adicione o remoto e publique: `git push -u origin feature/medicos-em-memoria`.
4. Abra o repositório em uma janela anônima e confirme que a branch está visível.
5. Cole no Classroom a URL do repositório público.
