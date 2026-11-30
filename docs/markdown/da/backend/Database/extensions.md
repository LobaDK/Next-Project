# Vejledning til databaseudvidelser

Udvidelserne i Database-projektet indeholder hjælpefunktioner og mappings, der udvider eksisterende klassers funktionalitet. De håndterer primært datatransformation mellem modeller og DTO'er, forespørgsler og objektmapping.

## Oversigt

Mappen Extensions indeholder flere kategorier af udvidelsesmetoder:

- **Mapper-udvidelser**: Konverter mellem databasemodeller og DTO'er
- **Forespørgselsudvidelser**: Forbedrer LINQ-forespørgsler
- **Hjælpeudvidelser**: Leverer almindelige handlinger og transformationer

## Typer af udvidelser

### Mappings fra model til DTO

Disse udvidelser håndterer konverteringen fra Entity Framework-modeller til Data Transfer Objects (DTO'er):

- **`UserBaseModelMapper`**: Mapper brugermodeller til bruger-DTO'er
- **`UserMapper`** / **`UserAddMapper`**: Håndterer fuld mapping af brugere
- **`ActiveQuestionnaireMapper`**: Mapper spørgeskemamodeller til DTO'er
- **`QuestionnaireTemplateMapper`** / **`QuestionnaireTemplateModelMapper`**: Konvertering af skabeloner
- **`ApplicationLogsModelMapper`**: Mapping af logposter

### Forespørgselsudvidelser

- **`IQueryableExtensions`**: Udvider LINQ-forespørgsler med brugerdefinerede handlinger
- **`GetQueryMethod`**: Leverer dynamisk opslag af forespørgselsmetoder

## Oprettelse af mapper-udvidelser

### Grundlæggende mapper-mønster

```csharp
using Database.DTO.YourEntity;
using Database.Models;

namespace Database.Extensions;

/// <summary>
/// Provides extension methods for mapping YourEntity database models to DTOs.
/// </summary>
public static class YourEntityModelMapper
{
    /// <summary>
    /// Converts a YourEntityModel to a basic DTO.
    /// </summary>
    /// <param name="entity">The entity model from the database.</param>
    /// <returns>A DTO containing essential entity information.</returns>
    public static YourEntityDto ToDto(this YourEntityModel entity)
    {
        return new YourEntityDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt,
            Status = entity.Status
        };
    }

    /// <summary>
    /// Converts a YourEntityModel to a detailed DTO with related data.
    /// </summary>
    /// <param name="entity">The entity model with included related data.</param>
    /// <returns>A comprehensive DTO with all related information.</returns>
    public static YourEntityDetailDto ToDetailDto(this YourEntityModel entity)
    {
        return new YourEntityDetailDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt,
            Status = entity.Status,
            RelatedItems = entity.RelatedEntities?.Select(r => r.ToDto()).ToList() ?? []
        };
    }

    /// <summary>
    /// Converts a list of entities to DTOs efficiently.
    /// </summary>
    /// <param name="entities">The list of entity models.</param>
    /// <returns>A list of DTOs.</returns>
    public static List<YourEntityDto> ToDtoList(this IEnumerable<YourEntityModel> entities)
    {
        return entities.Select(e => e.ToDto()).ToList();
    }
}
```

### Avanceret mapping med betinget logik

```csharp
public static YourEntityDto ToDto(this YourEntityModel entity, bool includeDetails = false)
{
    var dto = new YourEntityDto
    {
        Id = entity.Id,
        Name = entity.Name,
        Status = entity.Status
    };

    if (includeDetails)
    {
        dto.Description = entity.Description;
        dto.AdditionalInfo = entity.CalculateAdditionalInfo();
    }

    return dto;
}
```

## Oprettelse af forespørgselsudvidelser

### Grundlæggende forespørgselsudvidelse

```csharp
using System.Linq.Expressions;

namespace Database.Extensions;

/// <summary>
/// Provides extension methods for enhanced LINQ querying.
/// </summary>
public static class YourEntityQueryExtensions
{
    /// <summary>
    /// Filters entities by active status.
    /// </summary>
    public static IQueryable<TEntity> WhereActive<TEntity>(this IQueryable<TEntity> query) 
        where TEntity : IHasStatus
    {
        return query.Where(e => e.Status == EntityStatus.Active);
    }

    /// <summary>
    /// Filters entities created within a date range.
    /// </summary>
    public static IQueryable<TEntity> WhereCreatedBetween<TEntity>(
        this IQueryable<TEntity> query, 
        DateTime startDate, 
        DateTime endDate) 
        where TEntity : IHasCreatedDate
    {
        return query.Where(e => e.CreatedAt >= startDate && e.CreatedAt <= endDate);
    }

    /// <summary>
    /// Applies standard ordering for pagination.
    /// </summary>
    public static IQueryable<TEntity> OrderByStandard<TEntity>(this IQueryable<TEntity> query) 
        where TEntity : IHasCreatedDate
    {
        return query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
    }
}
```

## Bedste praksis

### Mapper-udvidelser

1. **Hold mappings enkle**: Fokuser på tildeling af egenskaber uden kompleks logik
2. **Håndter null-værdier**: Kontrollér altid for null-referencer
3. **Brug passende DTO-typer**: Opret forskellige DTO'er til forskellige sammenhænge (liste, detaljer, oprettelse, opdatering)
4. **Medtag dokumentation**: Forklar, hvornår hver mappingmetode skal bruges

### Forespørgselsudvidelser

1. **Generiske, hvor det er muligt**: Brug generiske begrænsninger, så metoderne kan anvendes på flere entitetstyper
2. **Sammensættelige metoder**: Sørg for, at udvidelser kan kædes sammen
3. **Ydeevne**: Undgå at materialisere forespørgsler, medmindre det er nødvendigt
4. **Ensartet navngivning**: Brug tydelige, beskrivende metodenavne

### Eksempel: Komplet udvidelsesfil

```csharp
using Database.DTO.Course;
using Database.Models;

namespace Database.Extensions;

/// <summary>
/// Provides extension methods for mapping Course database models to DTOs.
/// </summary>
public static class CourseModelMapper
{
    /// <summary>
    /// Converts a CourseModel to a basic CourseDto.
    /// </summary>
    public static CourseDto ToDto(this CourseModel course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Code = course.Code,
            Name = course.Name,
            Description = course.Description,
            CreatedAt = course.CreatedAt
        };
    }

    /// <summary>
    /// Converts a CourseModel to a detailed DTO with student and teacher counts.
    /// </summary>
    public static CourseDetailDto ToDetailDto(this CourseModel course)
    {
        return new CourseDetailDto
        {
            Id = course.Id,
            Code = course.Code,
            Name = course.Name,
            Description = course.Description,
            CreatedAt = course.CreatedAt,
            StudentCount = course.Students?.Count ?? 0,
            TeacherCount = course.Teachers?.Count ?? 0,
            Students = course.Students?.Select(s => s.ToBaseDto()).ToList() ?? [],
            Teachers = course.Teachers?.Select(t => t.ToBaseDto()).ToList() ?? []
        };
    }
}
```

Udvidelser giver en ren og vedligeholdelsesvenlig måde at håndtere datatransformation og forespørgsler på, samtidig med at kernemodellerne kan fokusere på deres primære ansvarsområder.
