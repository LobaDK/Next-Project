# Questionnaire project

**Language:** English | [Dansk](readme.da.md)

## Project Overview
A questionnaire application for students and teachers where users are assigned to answer questionnaires and teachers can compare results.

## Tech Stack
- **Frontend**: Angular 21, Angular Material, TailwindCSS
- **Backend**: ASP.NET Core Web API (.NET 10.0)
- **Database**: SQL Server with Entity Framework Core 9.0
- **Logging**: Serilog with custom database logger
- **Documentation**: DocFX
- **Testing**: xUnit (UnitTests project)

## Running the Application


### Backend Setup
1. Navigate to the `Backend/API` directory
2. Restore packages: `dotnet restore`
3. Build the project: `dotnet build`
4. Run the application: `dotnet run`

> **Note**: The database will be created and migrations applied automatically on first run. Update `config.json` as needed before running.

### Backend Configuration
On first run, the application generates a `config.json` file in the `Backend/API` directory with default settings. Edit this file to match your environment:
- **ConnectionString**: Update database connection details (SQL Server location, credentials)
- **JWT**: Set secure access and refresh token secrets (minimum 32 characters)
- **LDAP**: Configure LDAP server settings for authentication

For detailed configuration options, see [docs/markdown/backend/getting-started.md](docs/markdown/backend/getting-started.md).

### Frontend
#### Development
1. Navigate to the angular-src directory
2. Install dependencies: `npm install`
3. Start the development server: `ng serve`
4. Open browser to `http://localhost:4200`

#### Production
1. Navigate to the `angular-src` directory  
2. Install dependencies: `npm install`  
3. Build the project: `ng build --configuration production`
4. Copy the contents of `dist/browser/` to the IIS website root.
5. Publish the API and configure it as an IIS child application with alias `api` under that site. Grant `IIS AppPool\<pool name>` (replace `<pool name>` with the API application's pool name) Read and Write (Modify) permissions on the API publish folder. The frontend calls `/api` on the same origin, so no production API URL override or reverse proxy is needed.

## Documentation
Comprehensive API documentation is available using DocFX. The documentation is located in the `docs/` directory and includes detailed information about API endpoints, controllers, DTOs, and project architecture. Build and serve it locally with:

```bash
dotnet tool install -g docfx
docfx docs/docfx.json
docfx serve docs/_site
```

The DocFX site includes English and Danish documentation. Use the language links on documentation pages or choose **English** / **Dansk** in the navigation. For Danish setup instructions, see [readme.da.md](readme.da.md).