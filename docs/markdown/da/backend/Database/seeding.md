# Seedning

Seedning er processen med at fylde en database med et indledende datasæt. Det gøres ofte under udvikling og test for at sikre, at applikationen har de nødvendige data for at fungere korrekt. Det kan også bruges til at levere standarddata til et produktionsmiljø.

## Oprettelse af seeders

### Trin 1: Seed-dataene

Seed-dataene skal gemmes på en kendt placering, så seederen kan finde dem. Der er to understøttede metoder til lagring af seed-data:

#### Metode A: Via JSON
**Placering: `Backend/Database/Default`**

Hvert seed gemmes i en JSON-formateret fil, der indeholder et array af objekter. Hvert objekt repræsenterer en post, der skal indsættes i databasen.

#### Metode B: Via instansierede modeller
**Placering: `Backend/Database/Seeders`**

En eller flere instanser af EF-modeller oprettes sammen med seederen. Værdierne angives via deres konstruktør.

>[!NOTE]
>* Værdier, som normalt genereres automatisk af EF Core, genereres ikke automatisk under seedning og skal defineres manuelt, herunder postens ID.
>* Alle heltalsbaserede ID'er skal være negative.
>* Relationer skal knyttes manuelt via deres ID'er.
>* Seedning tillader ikke lister eller andre samlinger i de respektive lister. Hvis en seedet entitet har seed-data i sine lister, skal du først seede den indlejrede relation og derefter fjerne den fra listen eller opdele seedningen i flere dele.

### Trin 2: Seeder-grænsefladen
**Placering: `Backend/Database/Interfaces`**

Den generiske grænseflade `IDataSeeder<T>` definerer en kontrakt for seeders. Hver seeder skal implementere grænsefladen og levere metoden `InitializeData`. Typen er den EF-model, der seedes. `LoadSeed` leveres som en standardmetode i grænsefladen med to yderligere overloads.

```csharp
public interface IDataSeeder<T>
{
    void InitializeData();

    public static T? LoadSeed(string path)
    {
        ...
    }

    public static T LoadSeed(T model)
    {
        ...
    }

    public static List<T> LoadSeed(List<T> model)
    {
        ...
    }
}
```

Standardmetoderne i grænsefladen kan tilgås direkte fra grænsefladen eller tilsidesættes i den implementerende klasse.

### Trin 3: Seeder-klassen
**Placering: `Backend/Database/Seeders`**

Hver seeder-klasse implementerer grænsefladen `IDataSeeder<T>`. Metoden `InitializeData` indlæser seed-dataene og konfigurerer dem med `ModelBuilder`.

```csharp
public class MySeeder(ModelBuilder modelBuilder) : IDataSeeder<SomeModel>
{
    public void InitializeData()
    {
        SomeModel seedData = IDataSeeder<SomeModel>.LoadSeed("path/to/seed.json");
        modelBuilder.Entity<SomeModel>().HasData(seedData);
    }
}
```
Med samlinger:
```csharp
public class MySeeder(ModelBuilder modelBuilder) : IDataSeeder<SomeModel>
{
    public void InitializeData()
    {
        SomeModel seedData = IDataSeeder<SomeModel>.LoadSeed("path/to/seed.json");
        modelBuilder.Entity<SomeModel>().HasData(seedData.SomeCollection);

        seedData.SomeCollection = [];

        modelBuilder.Entity<SomeModel>().HasData(seedData);
    }
}
```
Med instansierede modeller:
```csharp
public class MySeeder(ModelBuilder modelBuilder) : IDataSeeder<SomeModel>
{
    public void InitializeData()
    {
        SomeModel seedData = IDataSeeder<SomeModel>.LoadSeed(new SomeModel { ... });
        modelBuilder.Entity<SomeModel>().HasData(seedData);
    }
}
```
Eller:
```csharp
public class MySeeder(ModelBuilder modelBuilder) : IDataSeeder<SomeModel>
{
    public void InitializeData()
    {
        SomeModel seedData = IDataSeeder<SomeModel>.LoadSeed(someModel);
        modelBuilder.Entity<SomeModel>().HasData(seedData);
    }

    SomeModel someModel = new() { ... };
}
```

## Avanceret

### Automatisk kørsel af seeders
**Placering: `Backend/Database/Utils`**

Klassen `SeederHelper` finder og kører automatisk alle seeders, der implementerer grænsefladen `IDataSeeder<T>`. Den bruger reflection til at finde alle seeder-klasser i den aktuelle assembly og kalder deres `InitializeData`-metoder.