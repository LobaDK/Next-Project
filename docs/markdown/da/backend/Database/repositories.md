# Vejledning til repository-mønsteret

Denne vejledning dokumenterer omfattende implementering og brug af Repository-mønsteret i Backend-projektets Database-lag.

## Oversigt

Repository-mønsteret leverer et abstraktionslag over datatilgangshandlinger, fremmer adskillelse af ansvarsområder og gør løsningen testbar. Projektet implementerer en generisk repository-base med specialiserede repositories til bestemte entiteter.

## Arkitektur

### Grundlag for generiske repositories

Klassen `GenericRepository<TEntity>` leverer almindelige CRUD-handlinger, der kan bruges med alle entitetstyper:

- **CRUD-handlinger**: Tilføj, hent, opdater og slet med async-understøttelse
- **LINQ-understøttelse**: Udtryksbaserede forespørgsler med prædikatfiltre
- **Tilpasning af forespørgsler**: Fleksibel tilpasning af includes, sortering og filtrering
- **Ydeevneoptimering**: Optælling og kontrol af eksistens uden materialisering af entiteter

### Specialiserede repositories

Entitetsspecifikke repositories udvider det generiske repository med forretningslogik og domænespecifikke handlinger:

- **`UserRepository`**: Håndterer brugeradministration med understøttelse af TPH-arv
- **`ActiveQuestionnaireRepository`**: Håndterer spørgeskemaers livscyklus og kompleks filtrering
- **`QuestionnaireTemplateRepository`**: Skabelonhandlinger og -validering
- **`ApplicationLogRepository`**: Håndtering af logning og revisionsspor
- **`TrackedRefreshTokenRepository`**: Håndtering af godkendelsestokens

## Eksisterende repositories

### UserRepository

Håndterer brugerhandlinger på tværs af TPH-arvehierarkiet:

```csharp
// Role-specific queries
Task<FullUser?> GetStudentAsync(Guid id);
Task<FullUser?> GetTeacherAsync(Guid id);

// Universal user query
Task<FullUser?> GetUserAsync(Guid id);

// Business logic operations
Task<Guid?> GetIdOfOldestActiveQuestionnaire(Guid id);
```

**Vigtige funktioner:**
- Understøttelse af TPH-arv med filtrering via `OfType<T>()`
- Rollespecifikke datatilgangsmetoder
- Håndtering af arbejdsgange via sporing af spørgeskemaer
- Effektiv kontrol af eksistens

### ActiveQuestionnaireRepository

Håndterer komplekse spørgeskemahandlinger med omfattende filtrering og sideinddeling:

```csharp
// Basic retrieval
Task<ActiveQuestionnaireBase> GetActiveQuestionnaireBaseAsync(Guid id);
Task<ActiveQuestionnaire> GetActiveQuestionnaireAsync(Guid id);

// Advanced querying with pagination
Task<ActiveQuestionnaireKeysetPaginationResponse> GetActiveQuestionnairesAsync(/* pagination params */);
```

**Vigtige funktioner:**
- Keyset-sideinddeling til store datasæt
- Kompleks filtrering med flere kriterier
- Ivrig indlæsning af relaterede entiteter
- Svarsporing og færdiggørelsesstatus

### GenericRepository

Leverer grundlaget for alle repository-handlinger:

```csharp
// Query operations
Task<List<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate, 
                             Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null);
Task<TEntity?> GetSingleAsync(Expression<Func<TEntity, bool>> predicate);

// CRUD operations
Task AddAsync(TEntity entity);
void Delete(TEntity entity);

// Utility operations
int Count(Expression<Func<TEntity, bool>>? predicate = null);
bool Exists(Expression<Func<TEntity, bool>> predicate);
```

## Oprettelse af et repository

### 1. Definer grænsefladen

Opret en grænseflade, der definerer kontrakten for dit repository:

```csharp
using Database.DTO.YourEntity;

namespace Database.Interfaces;

/// <summary>
/// Defines the contract for YourEntity repository operations.
/// Provides methods for entity-specific business logic and data access.
/// </summary>
public interface IYourEntityRepository
{
    /// <summary>
    /// Retrieves an entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the entity.</param>
    /// <returns>The entity DTO or null if not found.</returns>
    Task<YourEntityDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Retrieves entities based on specific business criteria.
    /// </summary>
    /// <param name="criteria">The business-specific filter criteria.</param>
    /// <returns>A list of entities matching the criteria.</returns>
    Task<List<YourEntityDto>> GetByCriteriaAsync(YourEntityCriteria criteria);

    /// <summary>
    /// Creates a new entity with business validation.
    /// </summary>
    /// <param name="createDto">The data for creating the entity.</param>
    /// <returns>The created entity DTO.</returns>
    Task<YourEntityDto> CreateAsync(CreateYourEntityDto createDto);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="id">The unique identifier of the entity to update.</param>
    /// <param name="updateDto">The update data.</param>
    /// <returns>The updated entity DTO.</returns>
    Task<YourEntityDto> UpdateAsync(Guid id, UpdateYourEntityDto updateDto);

    /// <summary>
    /// Soft deletes an entity (if applicable) or hard deletes.
    /// </summary>
    /// <param name="id">The unique identifier of the entity to delete.</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Checks if an entity exists with the given criteria.
    /// </summary>
    /// <param name="predicate">The existence criteria.</param>
    /// <returns>True if the entity exists, false otherwise.</returns>
    Task<bool> ExistsAsync(Expression<Func<YourEntityModel, bool>> predicate);
}
```

### 2. Implementer repository'et

```csharp
using Database.DTO.YourEntity;
using Database.Extensions;
using Database.Interfaces;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Database.Repository;

/// <summary>
/// Implements repository operations for YourEntity management.
/// Provides business logic and data access operations specific to YourEntity.
/// </summary>
/// <param name="context">The database context for data access operations.</param>
/// <param name="loggerFactory">Factory for creating loggers for diagnostic purposes.</param>
public class YourEntityRepository(Context context, ILoggerFactory loggerFactory) : IYourEntityRepository
{
    private readonly Context _context = context;
    private readonly GenericRepository<YourEntityModel> _genericRepository = new(context, loggerFactory);
    private readonly ILogger<YourEntityRepository> _logger = loggerFactory.CreateLogger<YourEntityRepository>();

    public async Task<YourEntityDto?> GetByIdAsync(Guid id)
    {
        var entity = await _genericRepository.GetSingleAsync(
            e => e.Id == id,
            query => query.Include(e => e.RelatedEntities) // Include related data
        );
        
        return entity?.ToDto();
    }

    public async Task<List<YourEntityDto>> GetByCriteriaAsync(YourEntityCriteria criteria)
    {
        var entities = await _genericRepository.GetAsync(
            e => e.Name.Contains(criteria.SearchTerm) && 
                 e.CreatedAt >= criteria.FromDate &&
                 e.Status == criteria.Status,
            query => query
                .Include(e => e.RelatedEntities)
                .OrderByDescending(e => e.CreatedAt)
                .Take(criteria.MaxResults)
        );
        
        return entities.Select(e => e.ToDto()).ToList();
    }

    public async Task<YourEntityDto> CreateAsync(CreateYourEntityDto createDto)
    {
        // Business validation
        var existingEntity = await _genericRepository.GetSingleAsync(e => e.Name == createDto.Name);
        if (existingEntity != null)
        {
            throw new InvalidOperationException($"Entity with name '{createDto.Name}' already exists.");
        }

        // Create entity
        var entity = new YourEntityModel
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            Description = createDto.Description,
            CreatedAt = DateTime.UtcNow,
            Status = EntityStatus.Active
        };

        await _genericRepository.AddAsync(entity);
        
        _logger.LogInformation("Created new entity with ID: {EntityId}", entity.Id);
        
        return entity.ToDto();
    }

    public async Task<YourEntityDto> UpdateAsync(Guid id, UpdateYourEntityDto updateDto)
    {
        var entity = await _genericRepository.GetSingleAsync(e => e.Id == id);
        if (entity == null)
        {
            throw new EntityNotFoundException($"Entity with ID {id} not found.");
        }

        // Update properties
        entity.Name = updateDto.Name;
        entity.Description = updateDto.Description;
        entity.LastUpdated = DateTime.UtcNow;

        _logger.LogInformation("Updated entity with ID: {EntityId}", entity.Id);
        
        return entity.ToDto();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _genericRepository.GetSingleAsync(e => e.Id == id);
        if (entity == null)
        {
            throw new EntityNotFoundException($"Entity with ID {id} not found.");
        }

        _genericRepository.Delete(entity);
        
        _logger.LogInformation("Deleted entity with ID: {EntityId}", id);
    }

    public async Task<bool> ExistsAsync(Expression<Func<YourEntityModel, bool>> predicate)
    {
        return await _genericRepository.ExistsAsync(predicate);
    }
}
```

## Almindelig LINQ-brug og syntaks

### Grundlæggende filtrering

```csharp
// Simple equality
var users = await _genericRepository.GetAsync(u => u.IsActive == true);

// Multiple conditions with AND
var activeUsers = await _genericRepository.GetAsync(u => 
    u.IsActive && u.CreatedAt >= DateTime.Today.AddDays(-30));

// OR conditions
var recentOrVipUsers = await _genericRepository.GetAsync(u => 
    u.CreatedAt >= DateTime.Today.AddDays(-7) || u.IsVip);

// String operations
var searchResults = await _genericRepository.GetAsync(u => 
    u.Name.Contains(searchTerm) || u.Email.StartsWith(emailPrefix));

// Numeric ranges
var expensiveProducts = await _genericRepository.GetAsync(p => 
    p.Price >= 100.00m && p.Price <= 1000.00m);
```

### Samlingshandlinger

```csharp
// Check if property is in a list
var validStatuses = new[] { Status.Active, Status.Pending };
var entitiesWithValidStatus = await _genericRepository.GetAsync(e => 
    validStatuses.Contains(e.Status));

// Any/All operations (requires queryModifier)
var entitiesWithRelatedData = await _genericRepository.GetAsync(e => e.Id != Guid.Empty,
    query => query.Where(e => e.RelatedEntities.Any(r => r.IsImportant)));
```

### Dato- og tidsoperationer

```csharp
// Date comparisons
var today = DateTime.Today;
var todaysEntities = await _genericRepository.GetAsync(e => 
    e.CreatedAt >= today && e.CreatedAt < today.AddDays(1));

// Date parts
var currentYearEntities = await _genericRepository.GetAsync(e => 
    e.CreatedAt.Year == DateTime.Now.Year);

// Date ranges
var lastWeekEntities = await _genericRepository.GetAsync(e => 
    e.CreatedAt >= DateTime.Today.AddDays(-7));
```

### Sortering og rækkefølge

```csharp
// Single property ordering
var orderedEntities = await _genericRepository.GetAsync(e => e.IsActive,
    query => query.OrderBy(e => e.Name));

// Multiple property ordering
var complexOrdering = await _genericRepository.GetAsync(e => e.IsActive,
    query => query
        .OrderByDescending(e => e.Priority)
        .ThenBy(e => e.CreatedAt)
        .ThenBy(e => e.Name));
```

### Sideinddeling

```csharp
// Skip/Take pagination
var pagedResults = await _genericRepository.GetAsync(e => e.IsActive,
    query => query
        .OrderBy(e => e.CreatedAt)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize));

// Keyset pagination (more efficient for large datasets)
var keysetResults = await _genericRepository.GetAsync(
    e => e.CreatedAt > lastSeenDate && e.IsActive,
    query => query
        .OrderBy(e => e.CreatedAt)
        .Take(pageSize));
```

## Håndtering af relationer og includes

### Ivrig indlæsning med Include

```csharp
// Single navigation property
var usersWithQuestionnaires = await _genericRepository.GetAsync(u => u.IsActive,
    query => query.Include(u => u.ActiveQuestionnaires));

// Multiple navigation properties
var fullUserData = await _genericRepository.GetAsync(u => u.IsActive,
    query => query
        .Include(u => u.ActiveQuestionnaires)
        .Include(u => u.TrackedRefreshTokens));

// Nested includes (ThenInclude)
var questionnaireWithDetails = await _genericRepository.GetAsync(q => q.IsActive,
    query => query
        .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
        .Include(q => q.ActiveQuestionnaires)
            .ThenInclude(aq => aq.Student));

// Filtered includes (Entity Framework 5.0+)
var usersWithRecentQuestionnaires = await _genericRepository.GetAsync(u => u.IsActive,
    query => query
        .Include(u => u.ActiveQuestionnaires.Where(aq => aq.CreatedAt >= DateTime.Today.AddDays(-30))));
```

### Projektion for ydeevne

```csharp
// Select specific properties to avoid loading full entities
var userSummaries = await _context.Users
    .Where(u => u.IsActive)
    .Select(u => new UserSummaryDto
    {
        Id = u.Id,
        Name = u.FullName,
        QuestionnaireCount = u.ActiveQuestionnaires.Count()
    })
    .ToListAsync();

// Anonymous projections for internal use
var entityCounts = await _context.QuestionnaireTemplates
    .GroupBy(q => q.Category)
    .Select(g => new { Category = g.Key, Count = g.Count() })
    .ToListAsync();
```

### Komplekse join-operationer

```csharp
// Explicit joins using LINQ syntax
var questionnaireSummary = await (from template in _context.QuestionnaireTemplates
                                  join active in _context.ActiveQuestionnaires 
                                      on template.Id equals active.QuestionnaireTemplateFK
                                  join student in _context.Users.OfType<StudentModel>() 
                                      on active.StudentFK equals student.Id
                                  where active.StudentCompletedAt == null
                                  select new QuestionnaireAssignmentDto
                                  {
                                      TemplateTitle = template.Title,
                                      StudentName = student.FullName,
                                      AssignedDate = active.ActivatedAt
                                  }).ToListAsync();
```

## Håndtering af TPH-modeller (Table Per Hierarchy)

### Forespørgsler på specifikke typer

```csharp
// Query only students
var students = await _context.Users.OfType<StudentModel>()
    .Where(s => s.IsActive)
    .ToListAsync();

// Query only teachers
var teachers = await _context.Users.OfType<TeacherModel>()
    .Where(t => t.Department == "Computer Science")
    .ToListAsync();

// Query base type (includes all derived types)
var allUsers = await _context.Users
    .Where(u => u.CreatedAt >= DateTime.Today.AddDays(-30))
    .ToListAsync();
```

### Typespecifikke handlinger i repository'et

```csharp
public class UserRepository : IUserRepository
{
    public async Task<List<StudentDto>> GetActiveStudentsAsync()
    {
        var students = await _context.Users.OfType<StudentModel>()
            .Where(s => s.IsActive)
            .Include(s => s.ActiveQuestionnaires)
            .ToListAsync();
            
        return students.Select(s => s.ToStudentDto()).ToList();
    }

    public async Task<List<TeacherDto>> GetTeachersByDepartmentAsync(string department)
    {
        var teachers = await _context.Users.OfType<TeacherModel>()
            .Where(t => t.Department == department && t.IsActive)
            .Include(t => t.ActiveQuestionnaires)
            .ToListAsync();
            
        return teachers.Select(t => t.ToTeacherDto()).ToList();
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        // This will work for any user type (Student or Teacher)
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Guid == id);
            
        return user?.ToUserDto();
    }
}
```

### Polymorfe forespørgsler

```csharp
// Query that works across all user types
var usersWithPendingQuestionnaires = await _context.Users
    .Where(u => u.ActiveQuestionnaires.Any(aq => 
        (u is StudentModel && !aq.StudentCompletedAt.HasValue) ||
        (u is TeacherModel && !aq.TeacherCompletedAt.HasValue)))
    .ToListAsync();

// Role-based filtering using discriminator
var usersByRole = await _context.Users
    .Where(u => u.PrimaryRole == UserRoles.Student)
    .ToListAsync();
```

### Generisk repository med TPH

```csharp
public class GenericUserRepository<TUser> where TUser : UserBaseModel
{
    private readonly Context _context;

    public async Task<List<TUser>> GetActiveUsersAsync()
    {
        return await _context.Users.OfType<TUser>()
            .Where(u => u.IsActive)
            .ToListAsync();
    }

    public async Task<TUser?> GetByIdAsync(Guid id)
    {
        return await _context.Users.OfType<TUser>()
            .FirstOrDefaultAsync(u => u.Guid == id);
    }
}

// Usage
var studentRepo = new GenericUserRepository<StudentModel>();
var teacherRepo = new GenericUserRepository<TeacherModel>();
```

## Bedste praksis

### Repository-design

1. **Ét ansvarsområde**: Hvert repository bør håndtere én aggregatrod
2. **Grænsefladeopdeling**: Definer fokuserede grænseflader til specifikke handlinger
3. **Dependency injection**: Brug konstruktørinjektion til afhængigheder
4. **Asynkrone handlinger**: Brug async/await til alle databasehandlinger
5. **Fejlhåndtering**: Implementer passende undtagelseshåndtering og logning

### Forespørgselsoptimering

1. **Projektion**: Brug `Select()` til kun at indlæse nødvendige egenskaber
2. **Filtrering**: Anvend `Where()`-betingelser så tidligt som muligt
3. **Includes**: Vær selektiv med `Include()` for at undgå N+1-problemer
4. **Sideinddeling**: Implementer korrekt sideinddeling til store datasæt
5. **Indeksering**: Sørg for, at databaseindeks understøtter forespørgselsmønstrene

### Ydeevneovervejelser

```csharp
// Good: Efficient projection
var summaries = await _context.Users
    .Where(u => u.IsActive)
    .Select(u => new { u.Id, u.Name, QuestionnaireCount = u.ActiveQuestionnaires.Count() })
    .ToListAsync();

// Bad: Loading full entities when only summary is needed
var users = await _context.Users
    .Include(u => u.ActiveQuestionnaires)
    .Where(u => u.IsActive)
    .ToListAsync();
// This approach is for demonstration only and is not recommended for production use due to performance issues with loading full entities.
var summaries = users.Select(u => new { u.Id, u.Name, QuestionnaireCount = u.ActiveQuestionnaires.Count });
```

### Fejlhåndtering

```csharp
public async Task<UserDto> GetUserAsync(Guid id)
{
    try
    {
        var user = await _genericRepository.GetSingleAsync(u => u.Guid == id);
        
        if (user == null)
        {
            _logger.LogWarning("User not found with ID: {UserId}", id);
            throw new EntityNotFoundException($"User with ID {id} not found");
        }
        
        return user.ToDto();
    }
    catch (InvalidOperationException ex)
    {
        _logger.LogError(ex, "Multiple users found with ID: {UserId}", id);
        throw new DataIntegrityException("Multiple users found with the same ID", ex);
    }
}
```

## Integration med Unit of Work

```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly Context _context;
    
    public IUserRepository Users { get; }
    public IActiveQuestionnaireRepository ActiveQuestionnaires { get; }
    public IQuestionnaireTemplateRepository Templates { get; }

    public UnitOfWork(Context context, ILoggerFactory loggerFactory)
    {
        _context = context;
        Users = new UserRepository(context, loggerFactory);
        ActiveQuestionnaires = new ActiveQuestionnaireRepository(context, loggerFactory);
        Templates = new QuestionnaireTemplateRepository(context, loggerFactory);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
```

## Almindelige faldgruber og antipatterns

### Antipatterns for repositories

#### 1. Lækkende abstraktioner

**Dårligt eksempel:**
```csharp
public interface IUserRepository
{
    // Exposes Entity Framework specific types
    Task<IQueryable<UserModel>> GetUsersQueryable();
    Task<DbSet<UserModel>> GetDbSet();
}
```

**Godt eksempel:**
```csharp
public interface IUserRepository
{
    // Clean abstraction with domain-specific methods
    Task<List<UserDto>> GetActiveUsersAsync();
    Task<UserDto?> GetUserByIdAsync(Guid id);
}
```

#### 2. Overabstraktion med generiske repositories

**Dårligt eksempel:**
```csharp
// Too generic - loses domain meaning
public interface IGenericRepository<T>
{
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
    Task<IQueryable<T>> GetAllAsync();
}

// Forces consumers to know about implementation details
var users = await _genericRepo.GetAllAsync()
    .Where(u => u.IsActive && u.Role == "Student")
    .Include(u => u.Profile)
    .ToListAsync();
```

**Godt eksempel:**
```csharp
// Domain-specific interface
public interface IUserRepository
{
    Task<UserDto> CreateUserAsync(CreateUserDto createDto);
    Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto updateDto);
    Task DeleteUserAsync(Guid id);
    Task<List<StudentDto>> GetActiveStudentsAsync();
}
```

#### 3. N+1-forespørgselsproblemer

**Dårligt eksempel:**
```csharp
public async Task<List<UserSummaryDto>> GetUserSummariesAsync()
{
    var users = await _context.Users.ToListAsync();
    var summaries = new List<UserSummaryDto>();
    
    foreach (var user in users)
    {
        // This causes N+1 queries!
        var questionnaireCount = await _context.ActiveQuestionnaires
            .CountAsync(q => q.StudentFK == user.Id);
            
        summaries.Add(new UserSummaryDto
        {
            Id = user.Id,
            Name = user.FullName,
            QuestionnaireCount = questionnaireCount
        });
    }
    
    return summaries;
}
```

**Godt eksempel:**
```csharp
public async Task<List<UserSummaryDto>> GetUserSummariesAsync()
{
    return await _context.Users
        .Select(u => new UserSummaryDto
        {
            Id = u.Id,
            Name = u.FullName,
            QuestionnaireCount = u.ActiveQuestionnaires.Count()
        })
        .ToListAsync();
}
```
>[!NOTE]
><details>
><summary> Klik for at udvide forklaringen </summary>
>
>* Det dårlige eksempel henter alle brugere og gennemløber dem derefter for at tælle relaterede spørgeskemaer, hvilket resulterer i N+1-forespørgsler (én for brugerne og én for hver bruger til optælling af spørgeskemaer).
>* Det gode eksempel bruger én forespørgsel med projektion til at hente brugerne sammen med antallet af deres spørgeskemaer, undgår N+1-problemet og forbedrer ydeevnen.
></details>

#### 4. Uhensigtsmæssig brug af Include

**Dårligt eksempel:**
```csharp
// Loads unnecessary data for simple count operation
public async Task<int> GetUserQuestionnaireCountAsync(Guid userId)
{
    var user = await _context.Users
        .Include(u => u.ActiveQuestionnaires)
            .ThenInclude(q => q.Template)
                .ThenInclude(t => t.Questions)
        .FirstOrDefaultAsync(u => u.Id == userId);
        
    return user?.ActiveQuestionnaires.Count() ?? 0;
}
```

**Godt eksempel:**
```csharp
// Efficient count without loading entities
public async Task<int> GetUserQuestionnaireCountAsync(Guid userId)
{
    return await _context.ActiveQuestionnaires
        .CountAsync(q => q.StudentFK == userId);
}
```

### Antipatterns for forespørgselsydeevne

#### 1. Evaluering på klientsiden

**Dårligt eksempel:**
```csharp
// Complex business logic evaluated client-side
var eligibleUsers = await _context.Users
    .ToListAsync() // Brings all users to memory
    .Where(u => IsUserEligibleForPremium(u)) // Client-side evaluation
    .ToList();

private bool IsUserEligibleForPremium(UserModel user)
{
    // Complex business logic
    return user.RegistrationDate <= DateTime.Now.AddMonths(-6) &&
           user.ActiveQuestionnaires.Count() >= 5;
}
```

**Godt eksempel:**
```csharp
// Server-side evaluation with translatable expressions
var sixMonthsAgo = DateTime.Now.AddMonths(-6);
var eligibleUsers = await _context.Users
    .Where(u => u.RegistrationDate <= sixMonthsAgo &&
                u.ActiveQuestionnaires.Count() >= 5)
    .ToListAsync();
```

#### 2. Unødvendig entitetssporing

**Dårligt eksempel:**
```csharp
// Tracking entities for read-only operations
public async Task<List<UserSummaryDto>> GetUserSummariesAsync()
{
    var users = await _context.Users
        .Include(u => u.ActiveQuestionnaires)
        .ToListAsync(); // Entities are tracked
        
    return users.Select(u => u.ToSummaryDto()).ToList();
}
```

**Godt eksempel:**
```csharp
// Disable tracking for read-only operations
public async Task<List<UserSummaryDto>> GetUserSummariesAsync()
{
    return await _context.Users
        .AsNoTracking() // Improves performance for read-only scenarios
        .Select(u => new UserSummaryDto
        {
            Id = u.Id,
            Name = u.FullName,
            QuestionnaireCount = u.ActiveQuestionnaires.Count()
        })
        .ToListAsync();
}
```

#### 3. Ineffektiv sideinddeling

**Dårligt eksempel:**
```csharp
// Skip becomes inefficient with large offsets
public async Task<List<UserDto>> GetUsersPageAsync(int page, int pageSize)
{
    var skip = (page - 1) * pageSize;
    
    return await _context.Users
        .OrderBy(u => u.Id) // Non-selective ordering
        .Skip(skip) // Inefficient for large offsets
        .Take(pageSize)
        .Select(u => u.ToDto())
        .ToListAsync();
}
```

**Godt eksempel:**
```csharp
// Keyset pagination with selective ordering
public async Task<List<UserDto>> GetUsersPageAsync(DateTime? lastCreatedAt = null, int pageSize = 20)
{
    var query = _context.Users.AsQueryable();
    
    if (lastCreatedAt.HasValue)
    {
        query = query.Where(u => u.CreatedAt > lastCreatedAt.Value);
    }
    
    return await query
        .OrderBy(u => u.CreatedAt) // Indexed column
        .Take(pageSize)
        .Select(u => u.ToDto())
        .ToListAsync();
}
```

### Antipatterns for fejlhåndtering

#### 1. At ignorere undtagelser

**Dårligt eksempel:**
```csharp
public async Task<UserDto?> GetUserAsync(Guid id)
{
    try
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        return user?.ToDto();
    }
    catch
    {
        // Swallowing exceptions without logging or handling
        return null;
    }
}
```

**Godt eksempel:**
```csharp
public async Task<UserDto?> GetUserAsync(Guid id)
{
    try
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        return user?.ToDto();
    }
    catch (SqlException ex)
    {
        _logger.LogError(ex, "Database error occurred while retrieving user {UserId}", id);
        throw new DataAccessException("Failed to retrieve user", ex);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unexpected error occurred while retrieving user {UserId}", id);
        throw;
    }
}
```

#### 2. Repository som catch-all

**Dårligt eksempel:**
```csharp
public class UserRepository : IUserRepository
{
    // Too many responsibilities
    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        // Business validation
        ValidateUserData(dto);
        
        // Email sending
        await _emailService.SendWelcomeEmailAsync(dto.Email);
        
        // Audit logging
        await _auditService.LogUserCreationAsync(dto);
        
        // File system operations
        await _fileService.CreateUserDirectoryAsync(dto.Username);
        
        // Database operation
        var user = new UserModel { /* ... */ };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        
        return user.ToDto();
    }
}
```

**Godt eksempel:**
```csharp
public class UserRepository : IUserRepository
{
    // Focused on data access only
    public async Task<UserDto> CreateUserAsync(UserModel user)
    {
        await _context.Users.AddAsync(user);
        return user.ToDto();
    }
}

// Business logic handled in service layer
public class UserService : IUserService
{
    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        // Validation
        await _validationService.ValidateUserDataAsync(dto);
        
        // Create user entity
        var user = _mapper.Map<UserModel>(dto);
        var createdUser = await _userRepository.CreateUserAsync(user);
        await _unitOfWork.SaveChangesAsync();
        
        // Side effects
        await _emailService.SendWelcomeEmailAsync(dto.Email);
        await _auditService.LogUserCreationAsync(createdUser.Id);
        
        return createdUser;
    }
}
```

### Antipatterns for test

#### 1. Test af repository-implementering i stedet for grænseflade

**Dårligt eksempel:**
```csharp
[Test]
public async Task UserRepository_Should_Use_Correct_Include_Statements()
{
    // Testing implementation details
    var repository = new UserRepository(_context, _loggerFactory);
    var users = await repository.GetUsersWithQuestionnairesAsync();
    
    // This test is brittle and couples to implementation
    _context.Entry(users.First())
        .Collection(u => u.ActiveQuestionnaires)
        .IsLoaded.Should().BeTrue();
}
```

**Godt eksempel:**
```csharp
[Test]
public async Task GetUsersWithQuestionnaires_Should_Return_Users_With_Questionnaire_Data()
{
    // Testing behavior through interface
    var users = await _userRepository.GetUsersWithQuestionnairesAsync();
    
    users.Should().NotBeEmpty();
    users.First().Questionnaires.Should().NotBeNull();
    users.First().Questionnaires.Should().NotBeEmpty();
}
```

#### 2. Overdreven mocking i repository-tests

**Dårligt eksempel:**
```csharp
[Test]
public async Task GetUser_Should_Return_User()
{
    // Over-mocking EF Core components
    var mockSet = new Mock<DbSet<UserModel>>();
    var mockContext = new Mock<Context>();
    mockSet.Setup(m => m.FindAsync(It.IsAny<Guid>()))
           .ReturnsAsync(new UserModel { Id = Guid.NewGuid() });
    mockContext.Setup(c => c.Users).Returns(mockSet.Object);
    
    var repository = new UserRepository(mockContext.Object, _loggerFactory);
    var result = await repository.GetUserAsync(Guid.NewGuid());
    
    result.Should().NotBeNull();
}
```

**Godt eksempel:**
```csharp
[Test]
public async Task GetUser_Should_Return_User()
{
    // Use in-memory database for integration testing
    var options = new DbContextOptionsBuilder<Context>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
        .Options;
        
    await using var context = new Context(options);
    var user = new UserModel { Id = Guid.NewGuid(), Name = "Test User" };
    context.Users.Add(user);
    await context.SaveChangesAsync();
    
    var repository = new UserRepository(context, _loggerFactory);
    var result = await repository.GetUserAsync(user.Id);
    
    result.Should().NotBeNull();
    result.Name.Should().Be("Test User");
}
```

### Almindelige ydeevnefaldgruber

1. **Indlæsning af fulde entiteter ved optælling**: Brug `CountAsync()` i stedet for `ToListAsync().Count()`
2. **Unødvendige includes**: Medtag kun relaterede data, der skal bruges
3. **Blokerende async-kald**: Undgå `.Result` eller `.Wait()` ved asynkrone handlinger
4. **Handlinger på store datasæt**: Implementer korrekt sideinddeling og filtrering
5. **Manglende databaseindeks**: Sørg for, at forespørgsler understøttes af passende indeks
6. **Gruppering på klientsiden**: Brug SQL-gruppering med `GroupBy()` i stedet for gruppering i hukommelsen

### Problemer med hukommelseshåndtering

```csharp
// Bad: Memory leak with large datasets
public async Task<List<UserDto>> GetAllUsersAsync()
{
    var users = await _context.Users
        .Include(u => u.ActiveQuestionnaires)
            .ThenInclude(q => q.Template)
                .ThenInclude(t => t.Questions)
        .ToListAsync(); // Loads everything into memory
        
    return users.Select(u => u.ToDto()).ToList();
}

// Good: Streaming with projection
public async IAsyncEnumerable<UserDto> GetAllUsersStreamAsync()
{
    await foreach (var user in _context.Users
        .AsNoTracking()
        .Select(u => new UserDto { Id = u.Id, Name = u.FullName })
        .AsAsyncEnumerable())
    {
        yield return user;
    }
}
```

Ved at undgå disse almindelige faldgruber og antipatterns kan du oprette mere vedligeholdelsesvenlige, effektive og testbare repository-implementeringer, der abstraherer datatilgang korrekt og udnytter Entity Framework Cores funktioner effektivt.

Denne vejledning giver et omfattende grundlag for implementering og brug af Repository-mønsteret i Backend-projektet. Mønsteret fremmer ren arkitektur, testbarhed og vedligeholdelsesvenlig datatilgangskode, samtidig med at Entity Framework Cores effektive forespørgselsfunktioner udnyttes.
