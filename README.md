# GestionComercial

> 🚧 **En desarrollo.** Proyecto de portafolio en construcción activa.

Sistema de gestión para comercios: pedidos, control de stock, ingreso de mercadería y caja diaria. Nace para una sandwichería real y está diseñado como **multi-negocio**, para poder adaptarse a otros rubros.

## Stack
- **Backend:** C# · ASP.NET Core (.NET 11) · API REST
- **Datos:** Entity Framework Core · PostgreSQL (Neon)
- **Tests:** xUnit · EF Core InMemory
- **Documentación de la API:** OpenAPI + Scalar

## Arquitectura
Arquitectura en capas (Clean Architecture):

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | Entidades y enums del negocio, sin dependencias |
| `Application` | Casos de uso, reglas de negocio, DTOs e interfaces |
| `Infrastructure` | EF Core, PostgreSQL, migraciones |
| `Api` | Controllers, manejo global de errores (ProblemDetails) |

Decisiones destacadas:
- Multi-negocio: todas las entidades de negocio llevan `NegocioId`.
- El stock nunca se edita a mano: todo cambio queda registrado en `MovimientosStock`.
- Baja lógica (`Activo`) en lugar de borrado físico, para conservar el historial.

## Módulos
- [x] Categorías
- [x] Productos con alerta de stock mínimo
- [x] Proveedores
- [x] Ingreso de mercadería
- [ ] Pedidos (mostrador y delivery)
- [ ] Caja del día
- [ ] Usuarios y login con JWT
- [ ] Interfaz web responsive

## Cómo ejecutarlo
Requisitos: .NET SDK 11 y una base PostgreSQL.

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Database=...;Username=...;Password=...;SSL Mode=Require" --project GestionComercial.Api
dotnet tool install --global dotnet-ef
dotnet ef database update --project GestionComercial.Infrastructure --startup-project GestionComercial.Api
dotnet run --project GestionComercial.Api
```
La documentación interactiva queda en `http://localhost:5140/scalar`.

Para correr los tests:
```bash
dotnet test
```

## Forma de trabajo
- GitHub Flow: un Issue por funcionalidad, una rama por Issue y un Pull Request revisado antes de fusionar.
- Commits con Conventional Commits (`feat:`, `fix:`, `chore:`).
- Desarrollo asistido por IA con Antigravity: un agente principal más los subagentes `revisor` (arquitectura y seguridad) y `tester` (pruebas unitarias), con reglas definidas en `AGENTS.md`.

## Autor
**Aaron Marcos Ortega** · Analista Programador Universitario (UNJu) · [LinkedIn](https://www.linkedin.com/in/aaron-marcos-ortega)

## Licencia
© 2026 Aaron Marcos Ortega. Todos los derechos reservados.
El código se publica únicamente como portafolio. No se autoriza su copia, modificación, distribución ni uso comercial sin permiso escrito del autor.