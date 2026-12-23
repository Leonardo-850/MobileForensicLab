namespace MFL.Domain.Entities;

public enum CaseStatus
{
    Draft,
    Active,
    Suspended,
    UnderReview,
    Closed
}

public sealed class ForensicCase
{
    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Purpose { get; private set; } = string.Empty;

    public string ResponsibleId { get; private set; } = string.Empty;

    public CaseStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    // Constructor requerido por Entity Framework.
    private ForensicCase()
    {
    }

    public ForensicCase(
        string code,
        string purpose,
        string responsibleId)
    {
        Id = Guid.NewGuid();

        Code = ValidateRequired(code, 40, nameof(code))
            .ToUpperInvariant();

        Purpose = ValidateRequired(
            purpose, 500, nameof(purpose));

        ResponsibleId = ValidateRequired(
            responsibleId, 128, nameof(responsibleId));

        Status = CaseStatus.Draft;

        CreatedAtUtc = DateTime.UtcNow;
    }

    private static string ValidateRequired(
        string value,
        int maxLength,
        string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "El campo es obligatorio.",
                fieldName);
        }

        string normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"La longitud maxima es de {maxLength} caracteres.",
                fieldName);
        }

        return normalized;
    }
}