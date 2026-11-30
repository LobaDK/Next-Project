# Unit of Work-mønsteret

Unit of Work-mønsteret er et grundlæggende designmønster, der bruges i NextQuestionnaire-backend til at håndtere databaseoperationer og sikre datakonsistens. Denne vejledning forklarer, hvad mønsteret er, hvorfor det bruges, og hvordan du arbejder effektivt med det.

## Hvad er Unit of Work-mønsteret?

Unit of Work-mønsteret vedligeholder en liste over objekter, der påvirkes af en forretningstransaktion, og koordinerer lagring af ændringer samt løsning af samtidighedsproblemer. Det fungerer som koordinator mellem forretningslogikken og datatilgangslagene og sikrer, at alle relaterede handlinger enten lykkes eller fejler samlet.

### Nøglebegreber

- **Transaktionshåndtering**: Sikrer atomicitet på tværs af flere repository-operationer
- **Ændringssporing**: Koordinerer Entity Frameworks registrering og lagring af ændringer
- **Ressourcehåndtering**: Korrekt frigivelse af databaseforbindelser og transaktioner
- **Repository-koordinering**: Centralt adgangspunkt til alle datatilgangs-repositories

## Hvorfor bruge Unit of Work?

### 1. **Datakonsistens**
Unit of Work sikrer, at alle relaterede handlinger udføres som én atomisk transaktion. Hvis en handling fejler, kan alle ændringer rulles tilbage, så dataintegriteten bevares.

```csharp
// Example: Creating a questionnaire that involves multiple repositories
await _unitOfWork.BeginTransactionAsync();
try 
{
    // Add student if doesn't exist
    if (!_unitOfWork.User.UserExists(studentId))
        await _unitOfWork.User.AddStudentAsync(student);
    
    // Add teacher if doesn't exist
    if (!_unitOfWork.User.UserExists(teacherId))
        await _unitOfWork.User.AddTeacherAsync(teacher);
    
    // Create the questionnaire
    var questionnaire = await _unitOfWork.ActiveQuestionnaire.ActivateQuestionnaireAsync(templateId, studentId, teacherId);
    
    // Save all changes together
    await _unitOfWork.SaveChangesAsync();
    await _unitOfWork.CommitAsync();
}
catch (Exception)
{
    await _unitOfWork.RollbackAsync();
    throw;
}
```

### 2. **Færre databasekald**
Ved at samle handlinger i batches og gemme ændringer én gang til sidst reducerer Unit of Work antallet af databasekald og forbedrer ydeevnen.

### 3. **Centraliseret transaktionshåndtering**
Alle databasehandlinger går gennem ét kontrolpunkt, hvilket gør det nemmere at administrere transaktioner og sikre konsistens.

### 4. **Testbarhed**
Unit of Work-mønsteret gør det nemmere at mocke databasehandlinger til enhedstest, da du kun behøver at mocke én grænseflade i stedet for flere repository-grænseflader.

## Grænsefladen IUnitOfWork
NextQuestionnaire-backend definerer Unit of Work-kontrakten gennem grænsefladen `IUnitOfWork`:

```csharp
public interface IUnitOfWork : IDisposable
{
    // Repository Properties
    IQuestionnaireTemplateRepository QuestionnaireTemplate { get; }
    IActiveQuestionnaireRepository ActiveQuestionnaire { get; }
    IUserRepository User { get; }
    ITrackedRefreshTokenRepository TrackedRefreshToken { get; }
    
    // Transaction Management
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
    Task<int> SaveChangesAsync();
}
```

### Repository-egenskaber
Unit of Work giver adgang til alle systemets repositories:

- **QuestionnaireTemplate**: Håndterer spørgeskemaskabeloner og deres struktur
- **ActiveQuestionnaire**: Håndterer aktive spørgeskemasessioner og svar
- **User**: Håndterer brugerdata og godkendelsesoplysninger
- **TrackedRefreshToken**: Håndterer JWT-refresh-tokenets livscyklus og sikkerhed

### Transaktionsmetoder

- **BeginTransactionAsync()**: Starter en ny databasetransaktion
- **CommitAsync()**: Committer den aktuelle transaktion og gør ændringerne permanente
- **RollbackAsync()**: Ruller den aktuelle transaktion tilbage og kasserer ændringerne
- **SaveChangesAsync()**: Gemmer alle sporede ændringer i databasen

## Sådan bruges Unit of Work

### 1. **Dependency injection**
Unit of Work er registreret i dependency injection-containeren og kan injiceres i tjenester:

```csharp
public class QuestionnaireTemplateService(IUnitOfWork unitOfWork)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    
    // Service methods...
}
```

### 2. **Grundlæggende handlinger**
Ved enkle handlinger, der ikke kræver eksplicit transaktionshåndtering:

```csharp
public async Task<QuestionnaireTemplate> AddTemplate(QuestionnaireTemplateAdd request)
{
    // Perform the operation
    QuestionnaireTemplate template = await _unitOfWork.QuestionnaireTemplate.AddAsync(request);
    
    // Save changes to the database
    await _unitOfWork.SaveChangesAsync();
    
    return template;
}
```

### 3. **Transaktionshåndtering**
Ved komplekse handlinger, der kræver eksplicit transaktionsstyring:

```csharp
public async Task<Result> ComplexOperation(ComplexRequest request)
{
    await _unitOfWork.BeginTransactionAsync();
    try
    {
        // Perform multiple related operations
        var step1 = await _unitOfWork.Repository1.DoSomething(request.Data1);
        var step2 = await _unitOfWork.Repository2.DoSomethingElse(request.Data2);
        var step3 = await _unitOfWork.Repository3.FinalizeOperation(step1, step2);
        
        // Save all changes
        await _unitOfWork.SaveChangesAsync();
        
        // Commit the transaction
        await _unitOfWork.CommitAsync();
        
        return step3;
    }
    catch (Exception)
    {
        // Rollback on any error
        await _unitOfWork.RollbackAsync();
        throw;
    }
}
```

### 4. **Arbejde med flere repositories**
Unit of Work gør det muligt at koordinere handlinger på tværs af flere repositories:

```csharp
public async Task<ActiveQuestionnaire> ActivateQuestionnaire(ActivateQuestionnaireRequest request)
{
    // Check and add student if needed
    if (!_unitOfWork.User.UserExists(request.StudentId))
    {
        var student = new Student { Id = request.StudentId };
        await _unitOfWork.User.AddStudentAsync(student);
    }
    
    // Check and add teacher if needed
    if (!_unitOfWork.User.UserExists(request.TeacherId))
    {
        var teacher = new Teacher { Id = request.TeacherId };
        await _unitOfWork.User.AddTeacherAsync(teacher);
    }
    
    // Create the active questionnaire
    ActiveQuestionnaire activeQuestionnaire = await _unitOfWork.ActiveQuestionnaire
        .ActivateQuestionnaireAsync(request.TemplateId, request.StudentId, request.TeacherId);
    
    // Save all changes atomically
    await _unitOfWork.SaveChangesAsync();
    
    return activeQuestionnaire;
}
```

## Bedste praksis

### 1. **Gem altid ændringer**
Husk at kalde `SaveChangesAsync()` for at gemme ændringerne i databasen:

```csharp
// ✅ Good - Changes are saved
await _unitOfWork.Repository.AddAsync(entity);
await _unitOfWork.SaveChangesAsync();

// ❌ Bad - Changes are not persisted
await _unitOfWork.Repository.AddAsync(entity);
// Missing SaveChangesAsync() call
```

### 2. **Brug transaktioner til relaterede handlinger**
Når du udfører flere relaterede handlinger, skal de indgå i en transaktion:

```csharp
// ✅ Good - Multiple operations in a transaction
await _unitOfWork.BeginTransactionAsync();
try 
{
    await _unitOfWork.Repository1.DoOperation1();
    await _unitOfWork.Repository2.DoOperation2();
    await _unitOfWork.SaveChangesAsync();
    await _unitOfWork.CommitAsync();
}
catch 
{
    await _unitOfWork.RollbackAsync();
    throw;
}
```

### 3. **Håndter undtagelser korrekt**
Medtag altid passende undtagelseshåndtering med rollback:

```csharp
await _unitOfWork.BeginTransactionAsync();
try 
{
    // Operations that might fail
    await PerformOperations();
    await _unitOfWork.SaveChangesAsync();
    await _unitOfWork.CommitAsync();
}
catch (SpecificException ex)
{
    await _unitOfWork.RollbackAsync();
    // Handle specific exception
    throw new BusinessLogicException("Operation failed", ex);
}
catch (Exception)
{
    await _unitOfWork.RollbackAsync();
    throw; // Re-throw unexpected exceptions
}
```

### 4. **Mønster for repository-adgang**
Brug repository-egenskaberne direkte fra Unit of Work:

```csharp
// ✅ Good - Direct repository access
var templates = await _unitOfWork.QuestionnaireTemplate.GetAllAsync();
var activeQuestionnaires = await _unitOfWork.ActiveQuestionnaire.GetActiveAsync();

// ❌ Avoid - Don't inject repositories separately when using Unit of Work
```

### 5. **Async/await-mønster**
Brug altid async/await til databasehandlinger:

```csharp
// ✅ Good - Async operations
public async Task<Result> MyServiceMethod()
{
    var data = await _unitOfWork.Repository.GetDataAsync();
    await _unitOfWork.SaveChangesAsync();
    return data;
}

// ❌ Bad - Blocking operations
public Result MyServiceMethod()
{
    var data = _unitOfWork.Repository.GetDataAsync().Result; // Don't do this
    _unitOfWork.SaveChangesAsync().Wait(); // Don't do this
    return data;
}
```

## Almindelige mønstre i kodebasen

### 1. **Enkle CRUD-handlinger**

```csharp
// Create
public async Task<QuestionnaireTemplate> AddTemplate(QuestionnaireTemplateAdd request)
{
    QuestionnaireTemplate template = await _unitOfWork.QuestionnaireTemplate.AddAsync(request);
    await _unitOfWork.SaveChangesAsync();
    return template;
}

// Read
public async Task<QuestionnaireTemplate> GetTemplateById(Guid id)
{
    return await _unitOfWork.QuestionnaireTemplate.GetById(id);
}

// Update
public async Task<QuestionnaireTemplate> UpdateTemplate(Guid id, QuestionnaireTemplateUpdate updateRequest)
{
    QuestionnaireTemplate updatedTemplate = await _unitOfWork.QuestionnaireTemplate.Update(id, updateRequest);
    await _unitOfWork.SaveChangesAsync();
    return updatedTemplate;
}

// Delete
public async Task DeleteTemplate(Guid id)
{
    await _unitOfWork.QuestionnaireTemplate.DeleteAsync(id);
    await _unitOfWork.SaveChangesAsync();
}
```

### 2. **Sideinddelte forespørgsler**

```csharp
public async Task<PaginationResult> GetActiveQuestionnairesForStudent(PaginationRequest request, Guid userId)
{
    DateTime? cursorActivatedAt = null;
    Guid? cursorId = null;

    if (!string.IsNullOrEmpty(request.QueryCursor))
    {
        cursorActivatedAt = DateTime.Parse(request.QueryCursor.Split('_')[0]);
        cursorId = Guid.Parse(request.QueryCursor.Split('_')[1]);
    }

    (List<ActiveQuestionnaireBase> activeQuestionnaireBases, int totalCount) = 
        await _unitOfWork.ActiveQuestionnaire.PaginationQueryWithKeyset(
            request.PageSize,
            request.Order,
            cursorId,
            cursorActivatedAt,
            request.Title,
            student: request.Teacher,
            idQuery: request.ActiveQuestionnaireId,
            userId: userId,
            isStudentViewPermissions: true
        );

    // Process results...
    return new PaginationResult
    {
        Data = processedResults,
        QueryCursor = nextCursor,
        TotalCount = totalCount
    };
}
```

### 3. **Komplekse forretningshandlinger**

```csharp
public async Task<SubmissionResult> SubmitAnswers(SubmitAnswersRequest request, Guid userId)
{
    // Validation
    if (await _unitOfWork.ActiveQuestionnaire.HasUserSubmittedAnswer(userId, request.ActiveQuestionnaireId))
    {
        throw new InvalidOperationException("User has already submitted answers for this questionnaire.");
    }

    // Begin transaction for complex operation
    await _unitOfWork.BeginTransactionAsync();
    try
    {
        // Multiple repository operations
        await _unitOfWork.ActiveQuestionnaire.SubmitAnswersAsync(request.ActiveQuestionnaireId, request.Answers, userId);
        await _unitOfWork.User.UpdateLastActivityAsync(userId);
        
        // Save all changes
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();
        
        return new SubmissionResult { Success = true };
    }
    catch (Exception)
    {
        await _unitOfWork.RollbackAsync();
        throw;
    }
}
```

## Fejlfinding

### Almindelige problemer

1. **Ændringer gemmes ikke**
   - **Problem**: Entitetsændringer gemmes ikke i databasen
   - **Løsning**: Sørg for at kalde `await _unitOfWork.SaveChangesAsync()`

2. **Deadlocks i transaktioner**
   - **Problem**: Flere transaktioner venter på hinanden
   - **Løsning**: Hold transaktioner korte, og brug altid en ensartet rækkefølge af handlinger

3. **Hukommelseslækager**
   - **Problem**: Unit of Work-instanser frigives ikke korrekt
   - **Løsning**: DI-containeren håndterer normalt frigivelsen automatisk

4. **Samtidighedskonflikter**
   - **Problem**: Flere brugere ændrer de samme data samtidig
   - **Løsning**: Håndter `DbUpdateConcurrencyException`, og implementer passende genforsøgslogik

### Tip til fejlsøgning

1. **Aktivér SQL-logning**: Tilføj logning for at se de SQL-kommandoer, der faktisk udføres
2. **Kontrollér transaktionstilstand**: Bekræft, at transaktioner committes eller rulles tilbage korrekt
3. **Overvåg databaseforbindelser**: Sørg for, at forbindelser ikke lækker

## Opsummering
Unit of Work-mønsteret i NextQuestionnaire-backend giver:

- **Konsistens**: Alle relaterede handlinger lykkes eller fejler samlet
- **Ydeevne**: Færre databasekald ved at samle ændringer
- **Vedligeholdelse**: Centraliseret håndtering af transaktioner og repositories
- **Testbarhed**: Nem mocking og test af datatilgangshandlinger

Ved at følge mønstrene og den bedste praksis i denne vejledning kan du bruge Unit of Work effektivt til at opbygge robuste, konsistente og velfungerende datatilgangshandlinger i dine tjenester.
