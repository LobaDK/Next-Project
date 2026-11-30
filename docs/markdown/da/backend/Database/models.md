# Vejledning til databasemodeller

Denne vejledning dokumenterer omfattende, hvordan Entity Framework-modeller oprettes, konfigureres og vedligeholdes i Backend-projektet.

## Oversigt

Database-projektet bruger Entity Framework Core med en Code First-tilgang til at administrere applikationens datamodel. Modeller defineres som C#-klasser med attributter og Fluent API-konfigurationer, der beskriver databaseskemaet.

## Eksisterende modeller

### Brugermodeller (Table Per Hierarchy)

Brugersystemet implementerer et Table Per Hierarchy-arvemønster (TPH):

- **`UserBaseModel`**: Basisklasse med fælles brugeregenskaber
  - Indeholder grundlæggende egenskaber som `Id`, `Guid`, `UserName`, `FullName`
  - Omfatter håndtering af roller og tilladelser via `PrimaryRole` og `Permissions`
  - Har navigationsegenskaber til relaterede entiteter som `ActiveQuestionnaires` og `TrackedRefreshTokens`

- **`StudentModel`**: Nedarver fra `UserBaseModel`
  - Indeholder aktuelt ingen yderligere egenskaber
  - Repræsenterer studerende brugere i systemet

- **`TeacherModel`**: Nedarver fra `UserBaseModel`
  - Indeholder aktuelt ingen yderligere egenskaber
  - Repræsenterer lærerbrugere i systemet

### Spørgeskemamodeller

- **`QuestionnaireTemplateModel`**: Definerer genanvendelige spørgeskemaskabeloner
  - Indeholder skabelonmetadata som `Title`, `Description`, `CreatedAt`
  - Har en beregnet `IsLocked`-egenskab, der forhindrer ændringer, når skabelonen er aktiv
  - Er relateret til spørgsmål og aktive spørgeskemaer

- **`QuestionnaireQuestionModel`**: Enkeltstående spørgsmål i skabeloner
  - Knyttes til skabeloner og indeholder svarmuligheder

- **`QuestionnaireOptionModel`**: Svarmuligheder til spørgsmål

- **`ActiveQuestionnaireModel`**: Aktive instanser af spørgeskemaskabeloner
  - Oprettes, når skabeloner aktiveres for par af studerende og lærere
  - Sporer færdiggørelsesstatus for begge deltagere

### Svarmodeller

- **`ActiveQuestionnaireResponseBaseModel`**: Basisklasse for svar
- **`ActiveQuestionnaireStudentResponseModel`**: Studentspecifikke svar
- **`ActiveQuestionnaireTeacherResponseModel`**: Lærerspecifikke svar

### Hjælpemodeller

- **`TrackedRefreshTokenModel`**: Håndterer JWT-refresh-tokens til godkendelse
- **`ApplicationLogsModel`**: Gemmer oplysninger om applikationslogning

## Oprettelse af en ny model

### Grundlæggende modelstruktur

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Database.Models;

/// <summary>
/// Represents a sample entity in the system.
/// </summary>
/// <remarks>
/// Detailed description of the model's purpose and usage.
/// </remarks>
[Table("SampleEntity")]
[Index(nameof(Name), IsUnique = true)]
public class SampleEntityModel
{
    /// <summary>
    /// Gets or sets the unique identifier for this entity.
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the entity.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }
    
    /// <summary>
    /// Gets or sets the optional description.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }
    
    /// <summary>
    /// Gets or sets when this entity was created.
    /// </summary>
    [Required]
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<RelatedModel> RelatedEntities { get; set; } = [];
}
```

### Oprettelse af en model med TPH-arv

Når du skal oprette modeller med fælles egenskaber, men specifik adfærd:

```csharp
// Base model
[Table("Vehicle")]
public abstract class VehicleBaseModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public required string Make { get; set; }
    
    [Required]
    [MaxLength(50)]
    public required string Model { get; set; }
    
    [Required]
    public int Year { get; set; }
}

// Derived models
public class CarModel : VehicleBaseModel
{
    public int NumberOfDoors { get; set; }
    public bool HasSunroof { get; set; }
}

public class TruckModel : VehicleBaseModel
{
    public decimal PayloadCapacity { get; set; }
    public bool HasTrailerHitch { get; set; }
}
```

## Almindelige attributter

### Attributter på klasseniveau

- **`[Table("TableName")]`**: Angiver databasetabellens navn
- **`[Index(nameof(Property), IsUnique = true)]`**: Opretter databaseindeks
- **`[Index(nameof(Prop1), nameof(Prop2), IsDescending = [false, true])]`**: Indeks med flere kolonner og sorteringsrækkefølge

### Attributter på egenskabsniveau

#### Valideringsattributter
- **`[Key]`**: Markerer primærnøglen
- **`[Required]`**: Gør egenskaben non-nullable
- **`[MaxLength(100)]`**: Angiver maksimal strenglængde
- **`[MinLength(5)]`**: Angiver minimal strenglængde
- **`[Range(1, 100)]`**: Validerer numeriske intervaller

#### Attributter til databasemapping
- **`[Column("ColumnName")]`**: Angiver databasens kolonnenavn
- **`[ForeignKey("PropertyName")]`**: Definerer eksplicit fremmednøgler
- **`[NotMapped]`**: Udelader egenskaben fra databasemapping
- **`[DatabaseGenerated(DatabaseGeneratedOption.Identity)]`**: Automatisk genererede værdier

#### Eksempel med flere attributter
```csharp
[Required]
[MaxLength(150)]
[Column("product_name")]
public required string ProductName { get; set; }

[Range(0.01, 99999.99)]
[Column(TypeName = "decimal(18,2)")]
public decimal Price { get; set; }

[NotMapped]
public string DisplayName => $"{ProductName} - ${Price:F2}";
```

## Tilføjelse af modeller til konteksten

Når du har oprettet en model, skal den føjes til filen `Context.cs`:

### 1. Tilføj DbSet-egenskab

```csharp
public class Context : DbContext
{
    // ... existing DbSets ...
    
    internal DbSet<SampleEntityModel> SampleEntities { get; set; }
    internal DbSet<VehicleBaseModel> Vehicles { get; set; }
    internal DbSet<CarModel> Cars { get; set; }
    internal DbSet<TruckModel> Trucks { get; set; }
}
```

### 2. Konfigurer i OnModelCreating (hvis nødvendigt)

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Configure SampleEntity
    modelBuilder.Entity<SampleEntityModel>(e => {
        e.Property(s => s.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        
        // Configure relationships
        e.HasMany(s => s.RelatedEntities)
         .WithOne(r => r.SampleEntity)
         .HasForeignKey(r => r.SampleEntityId)
         .OnDelete(DeleteBehavior.Cascade);
    });
    
    // Configure TPH inheritance
    modelBuilder.Entity<VehicleBaseModel>()
        .HasDiscriminator<string>("VehicleType")
        .HasValue<CarModel>("Car")
        .HasValue<TruckModel>("Truck");
    
    // ... rest of configuration
}
```

## Fluent API-konfiguration

Fluent API giver mere avancerede konfigurationsmuligheder end attributter:

### Konfiguration af egenskaber

```csharp
modelBuilder.Entity<SampleEntityModel>(e => {
    // Primary key
    e.HasKey(s => s.Id);
    
    // Property constraints
    e.Property(s => s.Name)
     .IsRequired()
     .HasMaxLength(100)
     .HasColumnName("entity_name");
    
    // Default values
    e.Property(s => s.CreatedAt)
     .HasDefaultValueSql("SYSUTCDATETIME()");
    
    // Computed columns
    e.Property(s => s.FullDescription)
     .HasComputedColumnSql("[Name] + ' - ' + [Description]");
    
    // Data type specification
    e.Property(s => s.Price)
     .HasColumnType("decimal(18,2)");
    
    // Enum configuration
    e.Property(s => s.Status)
     .HasConversion<string>();
});
```

### Konfiguration af relationer

```csharp
// One-to-Many
modelBuilder.Entity<QuestionnaireTemplateModel>(e => {
    e.HasMany(q => q.Questions)
     .WithOne(q => q.QuestionnaireTemplate)
     .HasPrincipalKey(q => q.Id)
     .HasForeignKey(q => q.QuestionnaireTemplateFK)
     .OnDelete(DeleteBehavior.Cascade);
});

// Many-to-Many
modelBuilder.Entity<StudentModel>()
    .HasMany(s => s.ActiveQuestionnaires)
    .WithMany(aq => aq.Students)
    .UsingEntity<Dictionary<string, object>>(
        "StudentActiveQuestionnaire",
        j => j.HasOne<ActiveQuestionnaireModel>().WithMany().HasForeignKey("ActiveQuestionnaireId"),
        j => j.HasOne<StudentModel>().WithMany().HasForeignKey("StudentId")
    );

// One-to-One
modelBuilder.Entity<UserModel>()
    .HasOne(u => u.Profile)
    .WithOne(p => p.User)
    .HasForeignKey<ProfileModel>(p => p.UserId);
```

### Konfiguration af indeks

```csharp
modelBuilder.Entity<SampleEntityModel>(e => {
    // Simple index
    e.HasIndex(s => s.Name).IsUnique();
    
    // Composite index
    e.HasIndex(s => new { s.Name, s.Category });
    
    // Filtered index
    e.HasIndex(s => s.Email)
     .IsUnique()
     .HasFilter("[Email] IS NOT NULL");
    
    // Index with included columns (SQL Server)
    e.HasIndex(s => s.CategoryId)
     .IncludeProperties(s => new { s.Name, s.Description });
});
```

### Eksempler på avanceret konfiguration

#### Opsætning af Table Per Hierarchy (TPH)
```csharp
// Configure discriminator
modelBuilder.Entity<UserBaseModel>()
    .HasDiscriminator<string>("UserType")
    .HasValue<StudentModel>("Student")
    .HasValue<TeacherModel>("Teacher")
    .HasValue<AdminModel>("Admin");

// Configure shared properties
modelBuilder.Entity<UserBaseModel>(e => {
    e.Property(u => u.PrimaryRole).HasConversion<string>();
    e.HasIndex(u => u.UserName).IsUnique();
    e.HasIndex(u => u.Guid).IsUnique();
});
```

#### Konfiguration af soft delete
```csharp
modelBuilder.Entity<SampleEntityModel>(e => {
    e.Property(s => s.IsDeleted).HasDefaultValue(false);
    e.HasQueryFilter(s => !s.IsDeleted);
    e.HasIndex(s => s.IsDeleted);
});
```

#### Globale forespørgselsfiltre
```csharp
// Apply to all entities implementing ISoftDelete
foreach (var entityType in modelBuilder.Model.GetEntityTypes())
{
    if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
    {
        var parameter = Expression.Parameter(entityType.ClrType, "e");
        var body = Expression.Equal(
            Expression.Property(parameter, nameof(ISoftDelete.IsDeleted)),
            Expression.Constant(false));
        modelBuilder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(body, parameter));
    }
}
```

## Bedste praksis

### Modeldesign
1. Brug meningsfulde, beskrivende navne til modeller og egenskaber
2. Medtag omfattende XML-dokumentation
3. Brug passende datatyper og begrænsninger
4. Overvej relationernes betydning for ydeevnen
5. Implementer grænseflader til almindelig adfærd (f.eks. `IAuditable`, `ISoftDelete`)

### Attributter kontra Fluent API
- Brug **attributter** til enkle, egenskabsspecifikke konfigurationer
- Brug **Fluent API** til komplekse relationer, avanceret konfiguration og globale indstillinger
- Foretræk Fluent API til konfiguration, der kan variere efter miljø

### Ydeevneovervejelser
1. Tilføj indeks på egenskaber, der ofte indgår i forespørgsler
2. Brug passende `DeleteBehavior` for relationer
3. Overvej konsekvenserne af lazy loading med virtuelle egenskaber
4. Brug `[NotMapped]` til beregnede egenskaber, der ikke skal gemmes i databasen

### Migrationsstrategi
1. Test først modelændringer i udviklingsmiljøet
2. Gennemgå genererede migrationer, før de anvendes
3. Overvej datamigrationsscripts ved komplekse ændringer
4. Brug tydelige migrationsnavne, der beskriver ændringen

## Eksempel: Komplet modelimplementering

Her er et komplet eksempel på en ny `CourseModel` med korrekt konfiguration:

```csharp
// Models/CourseModel.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Database.Models;

/// <summary>
/// Represents a course that can be assigned to students and managed by teachers.
/// </summary>
[Table("Course")]
[Index(nameof(Code), IsUnique = true)]
[Index(nameof(Name))]
public class CourseModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(10)]
    public required string Code { get; set; }
    
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    public DateTime CreatedAt { get; set; }
    
    [Required]
    public DateTime LastUpdated { get; set; }
    
    // Navigation properties
    public virtual ICollection<StudentModel> Students { get; set; } = [];
    public virtual ICollection<TeacherModel> Teachers { get; set; } = [];
}

// Context.cs additions
internal DbSet<CourseModel> Courses { get; set; }

// OnModelCreating additions
// Partial example: Add this configuration inside your OnModelCreating method
modelBuilder.Entity<CourseModel>(e => {
    e.Property(c => c.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    e.Property(c => c.LastUpdated).HasDefaultValueSql("SYSUTCDATETIME()");
    
    // Many-to-many with students
    e.HasMany(c => c.Students)
     .WithMany(s => s.Courses)
     .UsingEntity("StudentCourse");
     
    // Many-to-many with teachers
    e.HasMany(c => c.Teachers)
     .WithMany(t => t.Courses)
     .UsingEntity("TeacherCourse");
});
```

Denne vejledning giver et omfattende grundlag for arbejdet med Entity Framework-modeller i Backend-projektet. Se altid på eksisterende modeller for at følge de etablerede mønstre og bevare ensartethed, når du opretter nye entiteter.

