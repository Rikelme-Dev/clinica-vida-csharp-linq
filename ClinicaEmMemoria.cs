namespace ClinicaVida.Web.Models;

public static class ClinicaEmMemoria
{
    public static IReadOnlyList<Especialidade> Especialidades { get; } =
    [
        new() { Id = 1, Nome = "Cardiologia" },
        new() { Id = 2, Nome = "Dermatologia" },
        new() { Id = 3, Nome = "Ortopedia" },
        new() { Id = 4, Nome = "Pediatria" }
    ];

    public static IReadOnlyList<Medico> Medicos { get; } =
    [
        new() { Id = 1, Nome = "Ana Beatriz Souza", CRM = "CRM 10001", EspecialidadeId = 1 },
        new() { Id = 2, Nome = "Bruno Henrique Lima", CRM = "CRM 10002", EspecialidadeId = 2 },
        new() { Id = 3, Nome = "Carla Mendes Oliveira", CRM = "CRM 10003", EspecialidadeId = 3 },
        new() { Id = 4, Nome = "Daniel Ferreira Costa", CRM = "CRM 10004", EspecialidadeId = 1 },
        new() { Id = 5, Nome = "Eduarda Martins Alves", CRM = "CRM 10005", EspecialidadeId = 4 },
        new() { Id = 6, Nome = "Felipe Santos Rocha", CRM = "CRM 10006", EspecialidadeId = 2 }
    ];

    public static IEnumerable<Medico> MedicosComEspecialidade() =>
        Medicos.Select(m =>
        {
            m.Especialidade = Especialidades.FirstOrDefault(e => e.Id == m.EspecialidadeId);
            return m;
        });
}
