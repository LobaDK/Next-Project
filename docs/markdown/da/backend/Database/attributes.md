# Vejledning til databaseattributter

Attributter i Database-projektet leverer metadata og konfiguration til forespørgsler og databehandling. De understøtter deklarative programmeringsmønstre og brugerdefineret adfærd for entitetsegenskaber og -metoder.

## Oversigt

Mappen Attributes indeholder brugerdefinerede attributter, der udvider Entity Framework-modellernes funktionalitet og forespørgsler:

- **`QueryMethodAttribute`**: Definerer brugerdefineret forespørgselsadfærd for felter i LINQ-operationer

## Eksisterende attributter

### QueryMethodAttribute

`QueryMethodAttribute` angiver, hvilken forespørgselsmetode der skal anvendes på et felt under LINQ-operationer:

```csharp
[AttributeUsage(AttributeTargets.Field)]
public class QueryMethodAttribute(string queryMethod) : Attribute
{
    public string QueryMethod = queryMethod;
}
```

**Anvendelseseksempel:**
```csharp
public class SearchCriteria
{
    [QueryMethod("Contains")]
    private string searchTerm;

    [QueryMethod("Equals")]
    private int categoryId;

    [QueryMethod("GreaterThanOrEqual")]
    private DateTime fromDate;
}
```

## Oprettelse af brugerdefinerede attributter

### Valideringsattributter

```csharp
using System.ComponentModel.DataAnnotations;

namespace Database.Attributes;

/// <summary>
/// Validates that a GUID property is not empty.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class NotEmptyGuidAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is Guid guid)
        {
            return guid != Guid.Empty;
        }
        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"The {name} field cannot be an empty GUID.";
    }
}
```

### Metadataattributter

```csharp
namespace Database.Attributes;

/// <summary>
/// Specifies the default ordering for entity queries.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class DefaultOrderingAttribute(string propertyName, bool descending = false) : Attribute
{
    public string PropertyName { get; } = propertyName;
    public bool Descending { get; } = descending;
}

/// <summary>
/// Marks a property as auditable for change tracking.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class AuditableAttribute : Attribute
{
    public bool TrackChanges { get; set; } = true;
    public string? DisplayName { get; set; }
}
```

### Attributter til forespørgselsbyggeren

```csharp
namespace Database.Attributes;

/// <summary>
/// Specifies include paths for eager loading in repository queries.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public class IncludePathAttribute(params string[] paths) : Attribute
{
    public string[] Paths { get; } = paths;
}

/// <summary>
/// Defines filter criteria for repository methods.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class FilterCriteriaAttribute(string filterExpression) : Attribute
{
    public string FilterExpression { get; } = filterExpression;
}
```

## Anvendelseseksempler

### Model med attributter

```csharp
using Database.Attributes;

namespace Database.Models;

[DefaultOrdering(nameof(CreatedAt), descending: true)]
public class ProductModel
{
    public int Id { get; set; }

    [Auditable(DisplayName = "Product Name")]
    public required string Name { get; set; }

    [Auditable]
    public decimal Price { get; set; }

    [NotEmptyGuid]
    public Guid CategoryId { get; set; }

    public DateTime CreatedAt { get; set; }
}
```

### Repository med attributter

```csharp
public class ProductRepository
{
    [IncludePath("Category", "Reviews")]
    public async Task<ProductModel?> GetProductWithDetailsAsync(int id)
    {
        // Implementation would use the IncludePath attribute
        // to automatically include related entities
    }

    [FilterCriteria("p => p.IsActive && p.Price > 0")]
    public async Task<List<ProductModel>> GetActiveProductsAsync()
    {
        // Implementation would apply the filter criteria
    }
}
```

## Behandling af attributter under kørsel

### Refleksionsbaseret behandling af attributter

```csharp
using System.Reflection;

namespace Database.Utils;

public static class AttributeProcessor
{
    public static IQueryable<T> ApplyDefaultOrdering<T>(IQueryable<T> query)
    {
        var entityType = typeof(T);
        var orderingAttribute = entityType.GetCustomAttribute<DefaultOrderingAttribute>();
        
        if (orderingAttribute != null)
        {
            var property = entityType.GetProperty(orderingAttribute.PropertyName);
            if (property != null)
            {
                // Apply ordering based on attribute configuration
                if (orderingAttribute.Descending)
                {
                    return query.OrderByDescending(e => EF.Property<object>(e, property.Name));
                }
                else
                {
                    return query.OrderBy(e => EF.Property<object>(e, property.Name));
                }
            }
        }
        
        return query;
    }

    public static string[] GetIncludePaths(MethodInfo method)
    {
        var includeAttribute = method.GetCustomAttribute<IncludePathAttribute>();
        return includeAttribute?.Paths ?? [];
    }
}
```

## Bedste praksis

### Attributdesign

1. **Ét ansvarsområde**: Hver attribut bør have ét tydeligt formål
2. **Meningsfulde navne**: Brug beskrivende navne, der tydeligt angiver formålet
3. **Dokumentation**: Medtag omfattende XML-dokumentation
4. **Validering**: Valider attributparametre efter behov

### Retningslinjer for anvendelse

1. **Brug dem med måde**: Undgå overforbrug af attributter; foretræk eksplicit kode, når kompleksiteten er høj
2. **Ydeevne under kørsel**: Overvej ydeevnepåvirkningen ved refleksionsbaseret behandling af attributter
3. **Test**: Sørg for, at attributterne fungerer korrekt i forespørgselsbehandlingen
4. **Ensartethed**: Brug ensartede navngivningsmønstre for relaterede attributter

### Eksempel: Komplet attributimplementering

```csharp
namespace Database.Attributes;

/// <summary>
/// Specifies soft delete behavior for entity types.
/// When applied to a model, queries will automatically filter out deleted records.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class SoftDeleteAttribute : Attribute
{
    /// <summary>
    /// Gets or sets the name of the property that indicates deletion status.
    /// Default is "IsDeleted".
    /// </summary>
    public string PropertyName { get; set; } = "IsDeleted";

    /// <summary>
    /// Gets or sets whether soft delete filtering is enabled by default.
    /// Default is true.
    /// </summary>
    public bool EnabledByDefault { get; set; } = true;
}

// Usage:
[SoftDelete(PropertyName = "DeletedAt", EnabledByDefault = true)]
public class DocumentModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public DateTime? DeletedAt { get; set; }
}
```

Attributter er en effektiv måde at tilføje metadata og adfærd til databasemodeller og -handlinger på, samtidig med at koden forbliver ren og læsbar.
