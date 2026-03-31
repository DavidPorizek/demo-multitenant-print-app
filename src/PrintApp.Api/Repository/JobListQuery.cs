using PrintApp.Api.Domain;

namespace PrintApp.Api.Repository;

public sealed record JobListQuery(
    JobStatus? Status,
    long? UserId,
    long? PrinterId,
    int Page,
    int Size);
