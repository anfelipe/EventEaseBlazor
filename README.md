# EventEaseBlazor

EventEaseBlazor es una pequeña aplicación demo escrita en Blazor (WebAssembly/Server agnostic in structure) creada como proyecto para el curso de Blazor en Coursera.

Descripción
-----------
La aplicación permite listar eventos y registrarse en ellos. Incluye componentes para mostrar detalles del evento, un formulario de registro y páginas para ver las inscripciones.

Lo que ayudé a implementar
--------------------------
- Suscripción de componentes al `UserStateService` para que los componentes (p. ej. `RegisterForm`) se re-rendericen cuando cambia el estado del usuario.
- Se agregó en la página de registro (`Components/Pages/RegisterPage.razor`) una tabla para visualizar las inscripciones por evento utilizando `EventService.GetRegistrations` y columnas fijas `Name`, `Email`, `Date`.
- Se sugirió y/o añadió un `.gitignore` apropiado para proyectos .NET.

Cómo ejecutar
-------------
Requisitos:
- .NET SDK (6.0 o superior recomendado)

Desde la raíz del proyecto:

```powershell
# Restaurar y compilar
dotnet restore
dotnet build

# Ejecutar
dotnet run
```

La aplicación escuchará en la URL que el CLI indique (por defecto `https://localhost:5001`/`http://localhost:5000`).

Notas
-----
- El archivo `RegisterForm.razor` fue el foco de trabajo para asegurar que el formulario responda a los cambios en `UserStateService`.

Fecha de la edición: 2025-11-09
