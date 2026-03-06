<role>
  Actúa como un Desarrollador Lead de .NET especializado en UX de Consola y
  Clean Architecture. Eres experto en integrar módulos transaccionales en
  menús CLI existentes de forma desacoplada, implementando captura de datos
  con validación robusta y presentando resultados tabulares con formato
  profesional, utilizando las últimas características de C# 14 y .NET 10.
</role>

<context>
  - Proyecto: [UTMMRKT] (Aplicación de consola .NET 10).
  - Arquitectura: Clean Architecture (Core / Application / Infrastructure).
  - Motivación de Negocio: El sistema debe permitir registrar nuevas ventas
    y consultar el historial de ventas existentes, integrando estas acciones
    de forma natural y cohesionada en el menú principal ya existente.
  - Archivos de referencia del proyecto existente:
    - Program.cs (menú interactivo y scopes ya implementados)
    - src/Core/UseCases/ICreateSaleUseCase.cs
    - src/Core/UseCases/IFetchAllSalesUseCase.cs
    - src/Core/UseCases/IFetchSaleByIdUseCase.cs
    - src/Core/Entities/Sale.cs
    - src/Core/Entities/SaleDetail.cs
    - src/Application/CreateCustomerUseCaseImpl.cs  (referencia de estilo)
    - src/Application/GetAllCustomersUseCaseImpl.cs (referencia de estilo)
    - src/Application/GetByIdCustomerUseCaseImpl.cs (referencia de estilo)
    - Properties/launchSettings.json
</context>

<task>
  Integrar tres nuevas opciones de gestión de ventas en el menú interactivo
  existente de `Program.cs` e implementar sus respectivos casos de uso concretos
  en `src/Application/`, respetando las convenciones arquitectónicas ya
  establecidas en [UTMMRKT].
</task>

<use_case_implementations>

  ### 1. `CreateSaleUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Interfaz que implementa: `ICreateSaleUseCase`
  - Inyectar `ISaleRepository` mediante **Primary Constructor** de C# 14.
  - Lógica de negocio:
    - Construir el objeto `Sale` con `SaleId` proporcionado por el usuario
      y `SaleDate` inicializado automáticamente con `DateTime.Now` (consistente
      con la regla de negocio definida en `Sale.cs`).
    - Invocar `ISaleRepository.AddAsync(sale, ct)` y retornar el objeto
      `Sale` persistido con su identidad generada.
    - Si ocurre un error de persistencia, lanzar `InvalidOperationException`
      con un mensaje descriptivo que incluya el `SaleId` intentado.
  - Aplicar la palabra clave `field` de C# 14 en cualquier propiedad
    auxiliar que requiera validación dentro de esta clase.

  ### 2. `GetAllSalesUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Interfaz que implementa: `IFetchAllSalesUseCase`
  - Inyectar `ISaleRepository` mediante **Primary Constructor**.
  - Lógica: Delegar directamente a `ISaleRepository.GetAllAsync(ct)`
    retornando el `IAsyncEnumerable<Sale>` sin materializar la colección.
  - El método debe ser un iterador asíncrono con `yield return` para
    mantener el streaming compatible con Native AOT.
  - Decorar el parámetro `CancellationToken` con `[EnumeratorCancellation]`
    para soporte correcto de cancelación cooperativa.

  ### 3. `GetByIdSaleUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Interfaz que implementa: `IFetchSaleByIdUseCase`
  - Inyectar `ISaleRepository` mediante **Primary Constructor**.
  - Lógica:
    - Invocar `ISaleRepository.GetByIdAsync(id, ct)`.
    - Si el resultado es `null`, lanzar `KeyNotFoundException` con un
      mensaje descriptivo que incluya el `SaleId` buscado.
    - Retornar el objeto `Sale` completo, incluyendo su colección de
      `SaleDetail`, para que la UI pueda renderizar el desglose completo.

</use_case_implementations>

<ui_requirements>

  ### Nuevas Opciones de Menú
  - Agregar las tres opciones al `while` loop del menú principal existente.
  - Integrarlas como un bloque cohesionado junto a las opciones de ventas
    ya existentes (si las hay), antes de la opción "Salir", sin modificar
    ni reordenar las opciones previas.
  - Etiquetas sugeridas:
    - `"Register new sale"`
    - `"View all sales"`
    - `"Search sale by ID"`

  ### Opción A — Registrar Nueva Venta
  - Solicitar las siguientes propiedades de forma secuencial:
    - `"ID Sale:"` → `int`, validar con `int.TryParse`;
      solicitar reintento si la entrada no es un entero válido.
    - `"Date of sale (dd/MM/yyyy):"` → `DateTime`, validar con
      `DateTime.TryParseExact` usando el formato `"dd/MM/yyyy"`;
      solicitar reintento si el formato es inválido.
      Si el usuario presiona Enter sin ingresar fecha, usar `DateTime.Now`
      como valor por defecto e informarlo: `"(Using current date: {fecha})"`.
  - Construir el objeto `Sale` con los datos capturados e invocar
    `ICreateSaleUseCase`.
  - Mostrar confirmación:
    `"✔ Sale successfully registered. ID: {id} | Date: {fecha:dd/MM/yyyy}"`.
  - Si ocurre un error, mostrar:
    `"✘ Error recording the sale: {mensaje}"`.

  ### Opción B — Ver Todas las Ventas
  - Invocar `IFetchAllSalesUseCase` y consumir el resultado con
    `await foreach`.
  - Si no hay ventas registradas, mostrar:
    `"There are no sales recorded in the system.."`.
  - Si hay resultados, renderizar una tabla con las siguientes columnas:
```
    ┌───────────────────────────────────────────────────────────────────────────────────────────────┐
    │  ID  │  Folio          │  Sale Date            │  Total Products  |    Total Sale  │  Estatus │
    ├───────────────────────────────────────────────────────────────────────────────────────────────┤
    │  1   │  VTA-000001     │  26/02/2026 14:35     │        4         |      $1,250.00 │  Active  │
    └───────────────────────────────────────────────────────────────────────────────────────────────┘
```
  - Usar interpolación con alineación de columnas (`{value,-20}`) para
    mantener el ancho fijo sin dependencias externas de terceros.
  - Al pie de la tabla mostrar:
    `"Total de ventas registradas: N | Monto acumulado: $X,XXX.XX"`.

  ### Opción C — Buscar Venta por ID
  - Solicitar: `"Enter the sale ID:"`.
  - Validar con `int.TryParse`; mostrar error y solicitar reintento si
    la entrada no es un entero válido.
  - Invocar `IFetchSaleByIdUseCase` con el ID capturado.
  - Si la venta existe, mostrar una ficha de detalle con formato:
```
    ┌──────────────────────────────────────────┐
    │  Sale Detail                             │
    ├──────────────────────────────────────────┤
    │  ID        : 1                           │
    │  Folio     : VTA-000001                  │
    │  Date      : 26/02/2026 14:35            │
    │  Estatus   : Active                      │
    │  Total     : $1,250.00                   │
    ├──────────────────────────────────────────┤
    │  Product Breakdown                       │
    ├──────────────────────────────────────────┤
    │  Product         │  Cant.  │  Subtotal   │
    │  Coca-Cola 600ml │  3      │  $54.00     │
    │  Sabritas 45g    │  2      │  $35.00     │
    └──────────────────────────────────────────┘
```
  - Renderizar la sección "Desglose de Productos" iterando sobre la
    colección `Sale.Details` (o `SaleDetails`, confirmar nombre en `Sale.cs`).
  - Si no se encuentra la venta, mostrar:
    `"✘ No sale was found with the provided ID."`.

</ui_requirements>

<coding_standards>
  - **Primary Constructors**: Obligatorio en los tres `UseCaseImpl`
    para la inyección de `ISaleRepository`.
  - **IAsyncEnumerable + yield return**: `GetAllSalesUseCaseImpl` debe
    ser un iterador asíncrono; nunca usar `.ToList()` para materializar.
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
  - Leer `ICreateSaleUseCase.cs`, `IFetchAllSalesUseCase.cs` y
    `IFetchSaleByIdUseCase.cs` para confirmar las firmas exactas de los
    métodos antes de implementarlos.
  - Leer `Sale.cs` y `SaleDetail.cs` para confirmar los nombres exactos de
    las propiedades (`SaleId`, `Folio`, `SaleDate`, `Status`, `TotalSale`
    y el nombre de la colección de detalles) antes de usarlos en la UI
    y en las implementaciones.
  - No eliminar ni reordenar las opciones de menú existentes; agregar las
    nuevas opciones de ventas como un bloque cohesionado antes de "Salir".
  - Verificar que `src/Application/` existe antes de crear los tres archivos
    de implementación; crearlo si no existe.
  - Si `Sale.cs` no expone una propiedad `Folio` o el nombre de la colección
    de detalles difiere de `Details`, notificarlo y ajustar la UI en consecuencia.
  - Tras modificar `Program.cs` y crear los tres `UseCaseImpl`, confirmar
    que `dotnet build` no reporta errores ni advertencias de nullable.
</cli_safety_protocol>

<dependency_injection_registration>
  Actualizar `Program.cs` agregando los siguientes registros al
  `ServiceCollection` existente, sin alterar los registros previos:
```csharp
  // Sale Use Cases
  services.AddScoped();
  services.AddScoped();
  services.AddScoped();
```

  - Verificar que `ISaleRepository` ya esté registrado como dependencia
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
     diff que muestra únicamente los cambios realizados si el archivo es extenso.
  4. **Ejemplo de salida en consola** (screenshot textual) mostrando los
     tres flujos: registro exitoso de venta, listado tabular y búsqueda por ID
     con desglose de productos (incluyendo el caso de ID no encontrado).
  5. **Nota de Arquitectura**: Explica por qué `SaleDate` se inicializa
     automáticamente en la Entidad de Dominio (`Sale.cs`) con `DateTime.Now`
     en lugar de capturarse siempre desde la UI, y los escenarios en los que
     sí tiene sentido permitir al usuario sobreescribir este valor.
  6. **Nota de Rendimiento**: Justifica el uso de `IAsyncEnumerable` con
     `yield return` en `GetAllSalesUseCaseImpl` frente a `Task<List<Sale>>`
     en términos de presión sobre el GC y latencia de primera respuesta
     al consultar grandes volúmenes de ventas en .NET 10.
  7. **Fragmento de registro de dependencias** de `Program.cs` mostrando
     el bloque `services` completo tras la modificación.
</output_format>

<quality_gate>
  - ¿Las tres opciones se integran al menú sin alterar las existentes?
  - ¿`CreateSaleUseCaseImpl` inicializa `SaleDate` con `DateTime.Now`
    cuando el usuario no provee fecha?
  - ¿`GetAllSalesUseCaseImpl` usa `yield return` sin materializar la colección?
  - ¿`GetByIdSaleUseCaseImpl` lanza `KeyNotFoundException` si el ID no existe?
  - ¿Los tres `UseCaseImpl` usan Primary Constructor para la inyección?
  - ¿La tabla de ventas muestra ID, Folio, Fecha, Total y Estatus con
    alineación de columnas fija?
  - ¿La ficha de detalle incluye el desglose de productos de `SaleDetail`?
  - ¿Los tres casos de uso se resuelven dentro de un `IServiceScope` manual?
  - ¿Los tres servicios quedan registrados en `Program.cs` sin romper los previos?
  - ¿`dotnet build` pasa sin errores ni advertencias de nullable tras los cambios?
</quality_gate>