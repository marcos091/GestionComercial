# GestionComercial: reglas del proyecto

## Contexto
Sistema de gestión para comercios chicos (primer cliente: una sandwichería).
Módulos del MVP: Pedidos, Control de stock y Caja del día.

## Stack
- Backend: C# / ASP.NET Core Web API (.NET 11), con controladores
- Base de datos: PostgreSQL (Neon) con Entity Framework Core
- Frontend: HTML, CSS y JavaScript sin frameworks

## Arquitectura (no romper)
- Domain: entidades puras, sin referencias a otros proyectos
- Application: reglas de negocio, solo conoce Domain
- Infrastructure: acceso a datos con EF Core
- Api: endpoints HTTP, sin lógica de negocio
- No escribir nada específico de la sandwichería en el núcleo: tiene que servir para cualquier rubro

## Forma de trabajo
- Antes de escribir código, proponer un plan corto y esperar aprobación
- Cambios chicos, de a una funcionalidad por vez
- Explicar el porqué de cada decisión: el dueño del proyecto está aprendiendo
- Nunca guardar claves ni cadenas de conexión en el código ni en Git
- Nombres del dominio en español, código y comentarios claros