# Getting Started with Frontend Development

**Language:** English | [Dansk](../da/frontend/getting-started.md)

## Prerequisites

- **Node.js** (version 18 or later)
- **Angular CLI** (latest version)
- **npm** package manager

## Development Setup

### 1. Install Dependencies
```bash
npm install
```

### 2. Start Development Server
```bash
ng serve
```

Application available at `http://localhost:4200`

## Configuration

### Environment Files
- `src/environments/environment.ts` - Production settings
- `src/environments/environment.development.ts` - Development settings

### Mock Services

> **Warning:** The mock service functionality is **outdated and not up to date**. It is strongly recommended to use the real API services instead of mock services in development.

The application can use mock services for development by setting the `useMock` flag in environment files:

```typescript
// environment.development.ts
export const environment = {
    production: false,
    useMock: true,  // Use mock services instead of real API
    apiUrl: "/api"
};
```

When `useMock: true`, providers in `app.config.ts` automatically switch to mock implementations:
- AuthService → MockAuthService
- HomeService → MockHomeService
- TemplateService → MockTemplateService
- etc.

**NOTE**: Since it changes when running it, outdated mock files that is not updated can give unknown errors.

### API Proxy
For backend integration with real services and (`useMock: false`), the development proxy forwards `/api` requests to `https://127.0.0.1:7135` and removes the `/api` prefix. The API runs at its root during local development, while IIS supplies `/api` as the application's path in production.

```bash
ng serve --configuration development
```

## Building

### Development Build
```bash
ng build
```

### Production Build
```bash
ng build --configuration production
```

**Production build features:**
- Optimized bundles with minification
- Dead code elimination
- Output files in `dist/browser/`
- Bundle size limits: 500KB warning, 1MB error for initial bundle


### Deployment
After a successful production build, deploy the contents of `dist/browser/` to the frontend website's IIS root.

**For IIS Deployment:**
Angular requires the included `src/web.config` (copied into the build output) to handle client-side routing. Install IIS URL Rewrite and deploy that file with the frontend. Configure the API as a nested IIS application with alias `api` under the frontend site; point it at the API's `dotnet publish` output. The frontend and API then share one origin, for example `https://questionnaire.domain.com` and `https://questionnaire.domain.com/api`.

The frontend IIS rewrite excludes `/api` requests so they reach the child application. No reverse proxy rule is required. Ensure the API application's app-pool identity (`IIS AppPool\<pool name>`) has Read and Write (Modify) permissions on the API publish folder; see the [backend IIS deployment instructions](../backend/getting-started.md#iis-deployment-windows).

## Common Issues

- **Port 4200 in use**: Use `ng serve --port 4201`
- **Proxy errors**: Ensure backend is running on `https://127.0.0.1:7135`; the development proxy removes `/api` before forwarding.
- **Build failures**: Check TypeScript errors with `npx tsc --noEmit`
- **Bundle size warnings**: Review and optimize large dependencies