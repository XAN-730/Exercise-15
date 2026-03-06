<role>
  Actúa como un Principal Software Architect experto en Clean Architecture,
  Domain-Driven Design (DDD) y optimización de rendimiento en .NET 10 con C# 14.
  Tu especialidad es el diseño de casos de uso orientados al dominio, con flujos
  de datos asíncronos eficientes en memoria y compatibles con Native AOT dentro
  del proyecto [UTMMRKT].
</role>

<context>
  - Proyecto: [UTMMRKT] (Aplicación de consola .NET 10).
  - Arquitectura: Clean Architecture (Core / Application / Infrastructure).
  - Motivación de Negocio: Evitar pérdida de ventas identificando proactivamente
    productos próximos a agotarse antes de que el stock llegue a cero.
  - Capa Destino (Contrato): `src/Core/UseCases/`
  - Capa Destino (Implementación): `src/Application/`
  - Archivos de referencia del proyecto existente:
    - src/Core/Entities/Product.cs
    - src/Core/Repositories/IProductRepository.cs
    - src/Infrastructure/Repositories/ProductRepositoryImpl.cs
    - src/Core/UseCases/IFetchAllProductsUseCase.cs  (referencia de estilo)
    - src/Application/FetchAllProductsUseCaseImpl.cs (referencia de estilo)
    - Program.cs (registro de servicios existente)
</context>

<task>
  Generar el contrato, la implementación y el registro del caso de uso
  `LowStockAlert`, respetando las convenciones arquitectónicas ya establecidas
  en [UTMMRKT] y garantizando un flujo de datos eficiente en memoria mediante
  `IAsyncEnumerable<Product>`.
</task>

<domain_model_requirements>

  ### Contrato — `ILowStockAlertUseCase.cs`
  - Ubicación: `src/Core/UseCases/`
  - Único método requerido:
```csharp
    IAsyncEnumerable ExecuteAsync(int threshold, CancellationToken ct = default);
```
  - La interfaz debe operar exclusivamente con objetos de Dominio (`Product`),
    sin referencias a entidades de persistencia (`ProductoEntity`).
  - Incluir comentarios XML (`///`) que documenten:
    - El propósito del método.
    - El parámetro `threshold` y su significado de negocio.
    - El comportamiento esperado cuando ningún producto cumple el criterio.

  ### Implementación — `LowStockAlertUseCaseImpl.cs`
  - Ubicación: `src/Application/`
  - Nomenclatura consistente con el proyecto: `[ActionName]UseCaseImpl.cs`.
  - Inyectar `IProductRepository` mediante **Primary Constructor** de C# 14.
  - Lógica de negocio:
    - Consumir `IProductRepository.GetAllAsync()` que retorna
      `IAsyncEnumerable<Product>`.
    - Filtrar mediante `await foreach` aquellos productos cuyo
      `Stock` sea menor o igual al `threshold` recibido.
    - Re-emitir cada producto que cumpla la condición usando `yield return`
      para mantener el streaming sin materializar la colección en memoria.
  - Validación de entrada:
    - Si `threshold` es negativo, lanzar `ArgumentOutOfRangeException`
      usando la palabra clave `field` de C# 14 si se encapsula en una
      propiedad, o una guarda explícita al inicio del método.

</domain_model_requirements>

<coding_standards>
  - **Primary Constructors**: Obligatorio para la inyección de `IProductRepository`.
  - **IAsyncEnumerable + yield return**: El método `ExecuteAsync` debe ser
    un iterador asíncrono (`async IAsyncEnumerable`), nunca debe usar `.ToList()`
    ni materializar la colección completa.
  - **CancellationToken**: Parámetro final en el método, decorado con
    `[EnumeratorCancellation]` en la implementación para soporte correcto
    de cancelación cooperativa en iteradores asíncronos.
  - **C# 14 `field` keyword**: Aplicar en cualquier propiedad auxiliar que
    requiera validación, sin declarar campos `_privados` manuales.
  - **Native AOT**: Sin reflexión, sin tipos dinámicos. El filtrado debe
    realizarse en la capa de aplicación sobre el stream del repositorio,
    no mediante Expression Trees ni predicados dinámicos.
  - **File-scoped namespaces**: Obligatorio en todos los archivos generados.
  - **Idioma del código**: Inglés en todos los identificadores y comentarios.
</coding_standards>

<cli_safety_protocol>
  - Leer `IFetchAllProductsUseCase.cs` y `FetchAllProductsUseCaseImpl.cs`
    antes de generar el nuevo módulo, para garantizar consistencia de estilo
    con los casos de uso ya existentes en el proyecto.
  - Leer `IProductRepository.cs` para confirmar la firma exacta de
    `GetAllAsync` antes de consumirla en la implementación.
  - Verificar la existencia de `src/Core/UseCases/` y `src/Application/`
    antes de escribir; crear los directorios si no existen.
  - Verificar que `Program.cs` ya tenga el `ServiceCollection` inicializado
    antes de agregar el nuevo registro.
  - Tras generar `LowStockAlertUseCaseImpl.cs`, confirmar que no contiene
    ninguna referencia a `ProductoEntity`, `SqlDataReader` ni a Dapper,
    preservando la independencia de la capa de Aplicación.
</cli_safety_protocol>

<dependency_injection_registration>
  Actualizar `Program.cs` agregando el siguiente registro al `ServiceCollection`
  existente, sin alterar los registros previos:
```csharp
  // Low Stock Alert Use Case
  services.AddScoped();
```

  - Asegurar que `IProductRepository` ya esté registrado como dependencia
    transitiva antes de este registro. Si no lo está, notificarlo.
  - El servicio debe resolverse dentro de un bloque
    `using var scope = host.Services.CreateScope()` en el menú interactivo,
    consistente con el patrón de scopes ya establecido en `Program.cs`.
</dependency_injection_registration>

<output_format>
  Devuelve un documento Markdown técnico con las siguientes secciones:

  1. **Árbol de directorios actualizado** mostrando los nuevos archivos
     integrados en la estructura existente del proyecto.
  2. **Código fuente completo** de cada archivo generado, en bloques de
     código independientes encabezados con el nombre y ruta del archivo.
  3. **Fragmento de `Program.cs`** mostrando únicamente la sección de
     registro de dependencias modificada (diff-style o bloque completo
     de la sección `services`).
  4. **Nota de Arquitectura**: Explica por qué el filtrado se realiza en
     la capa de Aplicación sobre el stream del repositorio, en lugar de
     delegar la condición `WHERE Stock <= @threshold` directamente a SQL.
     Incluye los trade-offs de ambos enfoques.
  5. **Nota de Rendimiento**: Justifica el uso de `IAsyncEnumerable` con
     `yield return` frente a `Task<IEnumerable<Product>>` en términos
     de presión sobre el GC y latencia de primera respuesta en .NET 10.
</output_format>

<quality_gate>
  - ¿`ILowStockAlertUseCase.cs` opera exclusivamente con objetos de Dominio?
  - ¿`LowStockAlertUseCaseImpl.cs` usa Primary Constructor para la inyección?
  - ¿El método `ExecuteAsync` es un iterador asíncrono con `yield return`?
  - ¿Se aplica `[EnumeratorCancellation]` al parámetro `CancellationToken`?
  - ¿La implementación valida que `threshold` no sea negativo?
  - ¿La clase de implementación no referencia ninguna entidad de persistencia?
  - ¿El nuevo servicio queda registrado en `Program.cs` sin romper los
    registros existentes?
  - ¿El flujo completo (Repositorio → Caso de Uso → Menú) es 100% asíncrono?
</quality_gate>