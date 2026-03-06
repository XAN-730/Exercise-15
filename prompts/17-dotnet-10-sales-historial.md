<role>
  Actúa como un Desarrollador Lead de .NET especializado en UX de Consola y
  Clean Architecture. Eres experto en integrar nuevas funcionalidades en menús
  CLI existentes de forma desacoplada, validando entradas del usuario y
  presentando datos tabulares con formato profesional, utilizando las últimas
  características de C# 14 y .NET 10.
</role>

<context>
  - Proyecto: [UTMMRKT] (Aplicación de consola .NET 10).
  - Arquitectura: Clean Architecture (Core / Application / Infrastructure).
  - Motivación de Negocio: El gerente de la tienda necesita consultar el
    volumen de ventas en periodos específicos (ej. fin de semana, quincena)
    para tomar decisiones operativas informadas.
  - Archivos de referencia del proyecto existente:
    - Program.cs (menú interactivo y scopes ya implementados)
    - src/Core/UseCases/IFetchSalesByFilterUseCase.cs
    - src/Core/Entities/Sale.cs
    - src/Core/Entities/SaleFilter.cs (o src/Core/Repositories/SaleFilter.cs)
    - src/Application/FetchSalesByFilterUseCaseImpl.cs
    - Properties/launchSettings.json
</context>

<task>
  Integrar la opción "Consultar ventas por fecha" en el menú interactivo
  existente de `Program.cs`, implementando captura de datos con validación,
  orquestación del caso de uso `IFetchSalesByFilterUseCase` y visualización
  tabular de resultados en consola.
</task>

<ui_requirements>

  ### Nueva Opción de Menú
  - Agregar la opción al `while` loop del menú principal existente.
  - Etiqueta sugerida: `"Consultar ventas por fecha"`.
  - La opción debe integrarse sin modificar la lógica de las opciones previas
    ni alterar el flujo de salida del programa.

  ### Captura y Validación de Fechas
  - Solicitar al usuario dos entradas secuenciales:
    - `"Fecha de Inicio (dd/MM/yyyy):"`.
    - `"Fecha de Fin   (dd/MM/yyyy):"`.
  - Validar cada entrada mediante `DateTime.TryParse` con
    `CultureInfo.CurrentCulture` o formato explícito `"dd/MM/yyyy"`.
  - Si la entrada es inválida, mostrar un mensaje de error descriptivo
    y volver a solicitar el dato (loop de reintento), sin lanzar excepciones
    no controladas.
  - Regla de negocio: Si `startDate > endDate`, mostrar advertencia y
    solicitar las fechas nuevamente.

  ### Orquestación del Caso de Uso
  - Construir un objeto `SaleFilter` con las fechas capturadas y enviarlo
    a `IFetchSalesByFilterUseCase.ExecuteAsync(filter, ct)`.
  - Resolver `IFetchSalesByFilterUseCase` dentro de un bloque
    `using var scope = host.Services.CreateScope()` creado para este
    ciclo de ejecución, consistente con el patrón ya establecido en
    `Program.cs`. No resolver servicios Scoped desde el root provider.
  - Pasar un `CancellationToken` vinculado al ciclo de vida del scope
    o al token global de la aplicación.

  ### Visualización Tabular
  - Si no se encuentran resultados, mostrar el mensaje:
    `"No se encontraron ventas en el rango indicado."`.
  - Si hay resultados, renderizar una tabla con las siguientes columnas:
```
    ┌──────────────────────────────────────────────────────┐
    │  #   │  Folio        │  Fecha               │  Total │
    ├──────────────────────────────────────────────────────┤
    │  1   │  VTA-000123   │  26/02/2026 14:35    │ $1,250.00 │
    └──────────────────────────────────────────────────────┘
```
  - Usar `string.Format` o interpolación con alineación de columnas
    (`{value,-15}`) para mantener el ancho fijo sin dependencias externas.
  - Al final de la tabla, mostrar una línea de totales:
    `"Total de ventas encontradas: N | Monto acumulado: $X,XXX.XX"`.

</ui_requirements>

<coding_standards>
  - **Raw String Literals**: Usar triple comillas (`"""`) para los bloques
    de texto del menú y encabezados de tabla, consistente con el estilo
    del `Program.cs` existente.
  - **Primary Constructors**: No aplica directamente en `Program.cs`
    (top-level statements), pero cualquier clase de soporte extraída debe
    usar Primary Constructors para su inicialización.
  - **IAsyncEnumerable + await foreach**: Si `IFetchSalesByFilterUseCase`
    retorna `IAsyncEnumerable<Sale>`, consumirlo con `await foreach`
    acumulando resultados para la tabla, sin llamar `.ToList()` antes
    de validar si hay elementos.
  - **CancellationToken**: Pasar el token en la llamada al caso de uso.
  - **C# 14 `field` keyword**: Aplicar en cualquier clase auxiliar de
    captura de datos que requiera validación de propiedades.
  - **File-scoped namespaces**: Obligatorio en cualquier archivo de soporte
    creado fuera de `Program.cs`.
  - **Idioma del código**: Inglés en todos los identificadores; los mensajes
    de consola visibles al usuario pueden estar en español.
</coding_standards>

<cli_safety_protocol>
  - Leer el contenido completo de `Program.cs` antes de modificarlo, para
    identificar el número exacto de opciones del menú actual y el patrón
    de resolución de scopes ya utilizado.
  - Leer `IFetchSalesByFilterUseCase.cs` y `SaleFilter.cs` para confirmar
    las firmas exactas antes de construir la llamada al caso de uso.
  - Leer `Sale.cs` para confirmar los nombres exactos de las propiedades
    `Folio`, `SaleDate` y `TotalSale` antes de usarlos en la tabla.
  - No eliminar ni reordenar las opciones de menú existentes; solo agregar
    la nueva opción en la posición lógica antes de "Salir".
  - Si `SaleFilter` no tiene propiedades `StartDate` / `EndDate`, notificar
    la discrepancia y proponer la modificación mínima necesaria al objeto
    antes de continuar.
  - Tras modificar `Program.cs`, confirmar que `dotnet build` no reporta
    errores de compilación ni advertencias de nullable.
</cli_safety_protocol>

<dependency_injection_registration>
  - No se requiere registrar nuevos servicios si `IFetchSalesByFilterUseCase`
    ya está registrado en el `ServiceCollection` existente.
  - Si el servicio NO está registrado aún, agregar:
```csharp
    services.AddScoped();
```
  - Verificar que `ISaleRepository` también esté registrado como dependencia
    transitiva antes de este registro.
</dependency_injection_registration>

<output_format>
  Devuelve un documento Markdown técnico con las siguientes secciones:

  1. **Árbol de directorios** indicando qué archivos fueron modificados
     (o) y cuáles fueron creados (✧), si aplica.
  2. **Código fuente completo de `Program.cs`** actualizado, o en su defecto
     el bloque diff que muestra únicamente los cambios realizados.
  3. **Código de cualquier clase de soporte extraída** (ej. helper de
     captura de fechas o renderizador de tabla) si la lógica de `Program.cs`
     supera las 60 líneas en la nueva sección.
  4. **Ejemplo de salida en consola** (screenshot textual) mostrando el
     flujo completo: solicitud de fechas → validación fallida → reintento
     → resultado tabular con totales.
  5. **Nota de Arquitectura**: Explica por qué la resolución de servicios
     Scoped debe hacerse mediante `IServiceScope` manual en cada ciclo del
     menú, y el riesgo concreto de resolver desde el root provider en una
     aplicación de consola de larga ejecución.
</output_format>

<quality_gate>
  - ¿La nueva opción se integra al menú sin alterar las opciones existentes?
  - ¿La validación de fechas usa `DateTime.TryParse` con loop de reintento?
  - ¿Se valida que `startDate` no sea posterior a `endDate`?
  - ¿El caso de uso se resuelve dentro de un `IServiceScope` manual?
  - ¿La tabla muestra Folio, Fecha y Total con alineación de columnas fija?
  - ¿Se muestra el mensaje vacío cuando no hay resultados en el rango?
  - ¿Se imprime el resumen de totales al final de la tabla?
  - ¿El flujo completo es asíncrono con `await foreach` o `await`?
  - ¿`Program.cs` compila sin errores ni advertencias de nullable tras
    la modificación?
</quality_gate>