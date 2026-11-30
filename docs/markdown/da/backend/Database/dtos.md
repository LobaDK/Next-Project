# Vejledning til database-DTO'er

Data Transfer Objects (DTO'er) i Database-projektet definerer strukturen for dataudveksling mellem lag. De adskiller interne databasemodeller fra eksterne API-kontrakter og sikrer dataintegritet og -sikkerhed.

## Oversigt

DTO'er er organiseret efter domæneområde og tjener forskellige formål:

- **Anmodnings-DTO'er**: Definerer inputdatastrukturen for API-operationer
- **Svar-DTO'er**: Definerer outputdatastrukturen for API-svar
- **Interne DTO'er**: Bruges til kommunikation mellem applikationens lag

## Eksisterende DTO-kategorier

### Bruger-DTO'er (`Database.DTO.User`)

- **`UserBase`**: Grundlæggende brugeroplysninger uden følsomme data
- **`FullUser`**: Fuldstændige brugeroplysninger, herunder roller og tilladelser
- **`Add`**: Struktur for anmodning om oprettelse af bruger

### ActiveQuestionnaire-DTO'er (`Database.DTO.ActiveQuestionnaire`)

- **`ActiveQuestionnaireBase`**: Væsentlige oplysninger om spørgeskemaet
- **`ActiveQuestionnaire`**: Komplet spørgeskema med spørgsmål og svarmuligheder
- **`Add`**: Anmodningsstruktur til aktivering af spørgeskema
- **`Answer`** / **`AnswerSubmission`**: Strukturer til håndtering af svar
- **`UserSpecificActiveQuestionnaire`**: Rollespecifikke visninger af spørgeskemaer

### QuestionnaireTemplate-DTO'er (`Database.DTO.QuestionnaireTemplate`)

- **`TemplateBase`**: Grundlæggende oplysninger om skabelonen
- **`Template`**: Komplet skabelon med spørgsmål
- **`Add`** / **`Update`** / **`Patch`**: Strukturer til ændring af skabeloner

### ApplicationLog-DTO'er (`Database.DTO.ApplicationLog`)

- **`ApplicationLog`**: Struktur for logposter til overvågning og fejlsøgning

## Oprettelse af DTO'er

### Grundlæggende DTO-struktur

```csharp
namespace Database.DTO.YourDomain;

/// <summary>
/// Represents basic information about your entity.
/// Used for list displays and summary views.
/// </summary>
public record class YourEntityBase
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required DateTime CreatedAt { get; set; }
}

/// <summary>
/// Represents complete information about your entity.
/// Extends the base DTO with additional details.
/// </summary>
public record class YourEntity : YourEntityBase
{
    public string? Description { get; set; }
    public required EntityStatus Status { get; set; }
    public DateTime? LastUpdated { get; set; }
    public List<RelatedItemDto> RelatedItems { get; set; } = [];
}
```

### Anmodnings-DTO'er

```csharp
/// <summary>
/// Request structure for creating a new entity.
/// Contains only the data required for creation.
/// </summary>
public record class AddYourEntity
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public required EntityStatus Status { get; set; }

    public List<Guid> RelatedItemIds { get; set; } = [];
}

/// <summary>
/// Request structure for updating an existing entity.
/// Contains all updatable fields.
/// </summary>
public record class UpdateYourEntity
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public required EntityStatus Status { get; set; }
}

/// <summary>
/// Request structure for partial updates (PATCH operations).
/// All fields are optional.
/// </summary>
public record class PatchYourEntity
{
    [MaxLength(100)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public EntityStatus? Status { get; set; }
}
```

### Svar-DTO'er med sideinddeling

```csharp
/// <summary>
/// Paginated response structure for entity lists.
/// </summary>
public record class YourEntityPagedResponse
{
    public required List<YourEntityBase> Items { get; set; }
    public required int TotalCount { get; set; }
    public required int PageNumber { get; set; }
    public required int PageSize { get; set; }
    public required bool HasNextPage { get; set; }
    public required bool HasPreviousPage { get; set; }
}

/// <summary>
/// Keyset pagination response for efficient large dataset handling.
/// </summary>
public record class YourEntityKeysetResponse
{
    public required List<YourEntity> Items { get; set; }
    public required int Count { get; set; }
    public Guid? NextPageKey { get; set; }
    public Guid? PreviousPageKey { get; set; }
}
```

### Indlejrede og komplekse DTO'er

```csharp
/// <summary>
/// Complex DTO that includes related entity information.
/// </summary>
public record class YourEntityWithDetails : YourEntity
{
    public UserBase? CreatedBy { get; set; }
    public UserBase? LastModifiedBy { get; set; }
    public List<CommentDto> Comments { get; set; } = [];
    public List<AttachmentDto> Attachments { get; set; } = [];
    public AuditTrailDto? AuditTrail { get; set; }
}

/// <summary>
/// Aggregated data DTO for reporting and analytics.
/// </summary>
public record class YourEntitySummary
{
    public required int TotalCount { get; set; }
    public required int ActiveCount { get; set; }
    public required int InactiveCount { get; set; }
    public required DateTime LastCreated { get; set; }
    public required Dictionary<string, int> StatusBreakdown { get; set; }
}
```

## DTO-designmønstre

### Arvehierarki

```csharp
// Base DTO with common properties
public record class EntityBase
{
    public required Guid Id { get; set; }
    public required DateTime CreatedAt { get; set; }
}

// Specific entity DTOs inherit from base
public record class UserDto : EntityBase
{
    public required string UserName { get; set; }
    public required string FullName { get; set; }
}

public record class QuestionnaireDto : EntityBase
{
    public required string Title { get; set; }
    public string? Description { get; set; }
}
```

### Kompositionsmønster

```csharp
// Shared components
public record class AuditInfo
{
    public required DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public required Guid CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public record class MetadataInfo
{
    public Dictionary<string, string> Tags { get; set; } = [];
    public string? Notes { get; set; }
}

// DTOs using composition
public record class DocumentDto
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public required AuditInfo Audit { get; set; }
    public MetadataInfo? Metadata { get; set; }
}
```

### Rollespecifikke DTO'er

```csharp
/// <summary>
/// User information visible to all authenticated users.
/// </summary>
public record class PublicUserDto
{
    public required string UserName { get; set; }
    public required string FullName { get; set; }
}

/// <summary>
/// User information visible only to the user themselves.
/// </summary>
public record class PrivateUserDto : PublicUserDto
{
    public required string Email { get; set; }
    public required UserPermissions Permissions { get; set; }
    public DateTime LastLoginAt { get; set; }
}

/// <summary>
/// User information visible to administrators.
/// </summary>
public record class AdminUserDto : PrivateUserDto
{
    public required Guid Guid { get; set; }
    public required UserRoles PrimaryRole { get; set; }
    public bool IsLocked { get; set; }
    public List<string> LoginHistory { get; set; } = [];
}
```

## Validering og attributter

```csharp
using System.ComponentModel.DataAnnotations;

public record class CreateProductDto
{
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public required string Name { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999,999.99")]
    public required decimal Price { get; set; }

    [EmailAddress(ErrorMessage = "Please provide a valid email address")]
    public string? ContactEmail { get; set; }

    [Url(ErrorMessage = "Please provide a valid URL")]
    public string? WebsiteUrl { get; set; }

    [RegularExpression(@"^[A-Z]{3}-\d{4}$", ErrorMessage = "SKU must be in format: ABC-1234")]
    public string? SKU { get; set; }
}
```

## Bedste praksis

### DTO-design

1. **Brug records**: Foretræk `record class` for uforanderlighed og værdibaseret semantik
2. **Påkrævede egenskaber**: Brug nøgleordet `required` til obligatoriske felter
3. **Meningsfulde navne**: Brug tydelige, beskrivende navne, der angiver formålet
4. **Adskil ansvarsområder**: Opret forskellige DTO'er til forskellige anvendelser (liste kontra detaljer)

### Retningslinjer for egenskaber

1. **Brug nullable korrekt**: Gør kun egenskaber nullable, når de reelt kan være null
2. **Samlinger**: Initialiser samlinger som tomme lister for at undgå null-referenceproblemer
3. **Valideringsattributter**: Tilføj passende validering til API-DTO'er
4. **Dokumentation**: Medtag XML-dokumentation for alle offentlige DTO'er

### Ydeevneovervejelser

1. **Minimale DTO'er**: Medtag kun nødvendige egenskaber for at reducere serialiseringsbelastningen
2. **Undgå cirkulære referencer**: Vær forsigtig med indlejrede DTO'er for at undgå serialiseringsproblemer
3. **Overvej udfladning**: Flade DTO'er kan nogle gange yde bedre end dybt indlejrede DTO'er

### Eksempel: Komplet DTO-sæt

```csharp
namespace Database.DTO.Course;

public record class CourseBase
{
    public required int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
}

public record class Course : CourseBase
{
    public string? Description { get; set; }
    public required DateTime CreatedAt { get; set; }
    public int StudentCount { get; set; }
    public int TeacherCount { get; set; }
}

public record class CourseDetail : Course
{
    public List<UserBase> Students { get; set; } = [];
    public List<UserBase> Teachers { get; set; } = [];
    public List<AssignmentBase> Assignments { get; set; } = [];
}

public record class AddCourse
{
    [Required, StringLength(10)]
    public required string Code { get; set; }
    
    [Required, StringLength(200)]
    public required string Name { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
}
```

DTO'er giver en tydelig kontrakt for dataudveksling, beskytter interne modelstrukturer og gør det muligt at videreudvikle API'et uden brudændringer.
