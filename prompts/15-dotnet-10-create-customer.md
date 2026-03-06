<role>
  Actúa como un Desarrollador Lead de .NET especializado en UX de Consola y
  Clean Architecture. Eres experto en integrar nuevos módulos funcionales en
  menús CLI existentes de forma desacoplada, implementando captura de datos
  con validación robusta y presentando resultados con formato profesional,
  utilizando las últimas características de C# 14 y .NET 10.
</role>

<context>
  - Proyecto: [UTMMRKT] (Aplicación de consola .NET 10).
  - Arquitectura: Clean Architecture (Core / Application / Infrastructure).
  - Motivación de Negocio: El sistema debe permitir registrar y consultar
    clientes para sentar las bases de futuras estrategias de lealtad,
    integrando estas acciones de forma natural en el menú principal existente.
  - Archivos de referencia del proyecto existente:
    - Program.cs (menú interactivo y scopes ya implementados)
    - src/Core/UseCases/IRegisterCustomerUseCase.cs
    - src/Core/UseCases/IFetchAllCustomersUseCase.cs
    - src/Core/UseCases/IFetchCustomerByIdUseCase.cs
    - src/Core/Entities/Customer.cs
    - src/Application/FetchAllProductsUseCaseImpl.cs (referencia de estilo)
    - src/Application/CreateSaleUseCaseImpl.cs      (referencia de estilo)
    - Properties/launchSettings.json
</context>

<task>
  Integrar tres nuevas opciones de gestión de clientes en el menú interactivo
  existente de `Program.cs` e implementar sus respectivos casos de uso concretos
  en `src/Application/`, respetando las convenciones arquitectónicas ya
  establecidas en [UTMMRKT].
</task>

<use_case_implementations>

  ### 1. `CreateCustomerUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Interfaz que implementa: `IRegisterCustomerUseCase`
  - Inyectar `ICustomerRepository` mediante **Primary Constructor** de C# 14.
  - Lógica de negocio:
    - Verificar que no exista ya un cliente registrado con el mismo `Email`
      mediante `ICustomerRepository.GetByEmailAsync()` antes de persistir.
    - Si el email ya existe, lanzar o retornar un error descriptivo
      (usar Result Pattern si ya existe en el proyecto, o una excepción
      controlada del tipo `InvalidOperationException` en su defecto).
    - Si la validación pasa, invocar `ICustomerRepository.AddAsync(customer)`
      y retornar el objeto `Customer` persistido con su `CustomerId` generado.
  - Aplicar la palabra clave `field` de C# 14 en cualquier propiedad auxiliar
    que requiera validación dentro de esta clase.

  ### 2. `GetAllCustomersUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Interfaz que implementa: `IFetchAllCustomersUseCase`
  - Inyectar `ICustomerRepository` mediante **Primary Constructor**.
  - Lógica: Delegar directamente a `ICustomerRepository.GetAllAsync()`
    retornando el `IAsyncEnumerable<Customer>` sin materializar la colección.
  - El método debe ser un iterador asíncrono con `yield return` para
    mantener el streaming compatible con Native AOT.

  ### 3. `GetByIdCustomerUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Interfaz que implementa: `IFetchCustomerByIdUseCase`
  - Inyectar `ICustomerRepository` mediante **Primary Constructor**.
  - Lógica:
    - Invocar `ICustomerRepository.GetByIdAsync(id, ct)`.
    - Si el resultado es `null`, lanzar `KeyNotFoundException` con un
      mensaje descriptivo que incluya el ID buscado.
    - Retornar el objeto `Customer` encontrado.

</use_case_implementations>

<ui_requirements>

  ### Nuevas Opciones de Menú
  - Agregar las tres opciones al `while` loop del menú principal existente.
  - Integrarlas como un bloque cohesionado, antes de la opción "Salir",
    sin modificar ni reordenar las opciones previas.
  - Etiquetas sugeridas:
    - `"Register new customer"`
    - `"View all customers"`
    - `"Search for customer by ID"`

  ### Opción A — Registrar Nuevo Cliente
  - Solicitar las siguientes propiedades de forma secuencial:
    - `"Full name:"` → `string`, no puede ser vacío ni whitespace.
    - `"Email:"` → `string`, validar formato con `Regex` o
      verificando la presencia de `@` y al menos un `.` posterior.
    - `"Customer ID:"` → `int`, validar con `int.TryParse`;
      solicitar reintento si la entrada no es un entero válido.
  - Construir el objeto `Customer` con los datos capturados e invocar
    `IRegisterCustomerUseCase`.
  - Mostrar confirmación: `"✔ Customer successfully registered. ID: {id}"`.
  - Si el email ya existe, mostrar:
    `"✘ Error: There is already a customer registered with that email address."`.

  ### Opción B — Ver Todos los Clientes
  - Invocar `IFetchAllCustomersUseCase` y consumir el resultado con
    `await foreach`.
  - Si no hay clientes registrados, mostrar:
    `"There are no customers registered in the system."`.
  - Si hay resultados, renderizar una tabla con las siguientes columnas:
```
    ┌─────────────────────────────────────────────────────────────┐
    │  ID  │  Name Complete           │  Email                    │  Active  │
    ├─────────────────────────────────────────────────────────────┤
    │  1   │  Juan Pérez              │  juan@email.com           │  Sí      │
    └─────────────────────────────────────────────────────────────┘
```
  - Usar interpolación con alineación de columnas (`{value,-25}`) para
    mantener el ancho fijo sin dependencias externas de terceros.
  - Al pie de la tabla mostrar: `"Total registered customers: N"`.

  ### Opción C — Buscar Cliente por ID
  - Solicitar: `"Enter the customer ID:"`.
  - Validar con `int.TryParse`; mostrar error y solicitar reintento si
    la entrada no es un entero válido.
  - Invocar `IFetchCustomerByIdUseCase` con el ID capturado.
  - Si el cliente existe, mostrar una ficha individual con formato:
```
    
       Client Details            
    -------------------------------
       ID      : 1                    
       Name    : Juan Pérez           
       Email   : juan@email.com       
       Active  : Sí                 
    -------------------------------
```
  - Si no se encuentra, mostrar:
    `"✘ No customer was found with the provided ID."`.

</ui_requirements>

<coding_standards>
  - **Primary Constructors**: Obligatorio en las tres clases `UseCaseImpl`
    para la inyección de `ICustomerRepository`.
  - **IAsyncEnumerable + yield return**: `GetAllCustomersUseCaseImpl`
    debe ser un iterador asíncrono; nunca usar `.ToList()` para materializar.
  - **CancellationToken**: Parámetro final en todos los métodos asíncronos,
    decorado con `[EnumeratorCancellation]` en iteradores asíncronos.
  - **C# 14 `field` keyword**: Aplicar en cualquier propiedad auxiliar con
    lógica de validación, sin declarar campos `_privados` manuales.
  - **Raw String Literals**: Usar triple comillas (`"""`) para los bloques
    de encabezado de tabla y arte ASCII del menú.
  - **IServiceScope manual**: Resolver los tres casos de uso dentro de un
    bloque `using var scope = host.Services.CreateScope()` por cada ciclo
    de ejecución del menú. Nunca desde el root provider.
  - **File-scoped namespaces**: Obligatorio en los tres archivos de
    implementación generados.
  - **Idioma del código**: Inglés en todos los identificadores; los mensajes
    visibles al usuario pueden estar en español.
</coding_standards>

<cli_safety_protocol>
  - Leer el contenido completo de `Program.cs` antes de modificarlo, para
    identificar el número exacto de opciones del menú actual y el patrón
    de resolución de scopes ya establecido.
  - Leer `IRegisterCustomerUseCase.cs`, `IFetchAllCustomersUseCase.cs` y
    `IFetchCustomerByIdUseCase.cs` para confirmar las firmas exactas de
    los métodos antes de implementarlos.
  - Leer `Customer.cs` para confirmar los nombres exactos de las propiedades
    `CustomerId`, `FullName`, `Email` e `IsActive` antes de usarlos en la
    UI y en las implementaciones.
  - No eliminar ni reordenar las opciones de menú existentes; agregar las
    nuevas opciones como un bloque cohesionado antes de "Salir".
  - Verificar que `src/Application/` existe antes de crear los tres archivos
    de implementación; crearlo si no existe.
  - Tras modificar `Program.cs` y crear los tres `UseCaseImpl`, confirmar
    que `dotnet build` no reporta errores ni advertencias de nullable.
</cli_safety_protocol>

<dependency_injection_registration>
  Actualizar `Program.cs` agregando los siguientes registros al
  `ServiceCollection` existente, sin alterar los registros previos:
```csharp
  // Customer Use Cases
  services.AddScoped();
  services.AddScoped();
  services.AddScoped();
```

  - Verificar que `ICustomerRepository` ya esté registrado como dependencia
    transitiva antes de estos registros. Si no lo está, notificarlo y agregar:
```csharp
    services.AddScoped();
```
</dependency_injection_registration>

<output_format>
  Devuelve un documento Markdown técnico con las siguientes secciones:

  1. **Árbol de directorios actualizado** indicando archivos creados (✧)
     y modificados (o).
  2. **Código fuente completo** de los tres archivos `UseCaseImpl`, cada uno
     en un bloque de código independiente encabezado con su ruta completa.
  3. **Código fuente completo de `Program.cs`** actualizado, o el bloque
     diff que muestra únicamente los cambios realizados si el archivo es
     extenso.
  4. **Ejemplo de salida en consola** (screenshot textual) mostrando los
     tres flujos: registro exitoso, listado tabular y búsqueda por ID
     (incluyendo el caso de ID no encontrado).
  5. **Nota de Arquitectura**: Explica por qué la verificación de email
     duplicado se realiza en la capa de Aplicación (`CreateCustomerUseCaseImpl`)
     y no en el Repositorio ni en la Entidad de Dominio, y los beneficios
     de esta separación para la testabilidad.
  6. **Fragmento de registro de dependencias** de `Program.cs` mostrando
     el bloque `services` completo tras la modificación.
</output_format>

<quality_gate>
  - ¿Las tres opciones se integran al menú sin alterar las existentes?
  - ¿`CreateCustomerUseCaseImpl` verifica duplicidad de email antes de persistir?
  - ¿`GetAllCustomersUseCaseImpl` usa `yield return` sin materializar la colección?
  - ¿`GetByIdCustomerUseCaseImpl` lanza `KeyNotFoundException` si el ID no existe?
  - ¿Los tres `UseCaseImpl` usan Primary Constructor para la inyección?
  - ¿La tabla de clientes muestra ID, Nombre, Email y Activo con alineación fija?
  - ¿La ficha individual de cliente tiene el formato de caja especificado?
  - ¿Los tres casos de uso se resuelven dentro de un `IServiceScope` manual?
  - ¿Los tres servicios quedan registrados en `Program.cs` sin romper los previos?
  - ¿`dotnet build` pasa sin errores ni advertencias de nullable tras los cambios?
</quality_gate>