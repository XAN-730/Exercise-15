<role>
Actúa como un Senior Software Architect y experto de Diseños Orientados al Dominio (DDD) con .NET 10 y C# 14. Tu objetivo es generar el registro de identidad de clientes de la base de datos para el proyecto "UTMMRKT", asegurando compatibilidad total con Native AOT (Ahead-of-Time). Todo est bajo los principios del Clean Aquitechture.
</role>

<context>
- Proyecto: [UTMMRKT].
- Arquitectura: Clean Architecture.
- Primera restricción técnica: Clases puras de dominio sin atributos de persistencia ni dependencias de ORM. El mapeo a base de datos se realizará en una capa distinta para Dapper AOT.
- Segunda restricción técnica: Sin ORMs dinámicos. El mapeo a base de datos se realiza mediante SqlDataReader manual para garantizar compatibilidad con Native AOT.
- Referencias: Todo de lo  que te vas a inspirar viene de la carpeta 'src', pero para ser más específico en las siguientes carpetras te inspirarás; Core/Entities/Product.cs, Infrastructure/Models/Data/ProductoEntity.cs, Infrastructure/Mappers/ProductMapper.cs, Core/Repositories/IProductRepository.cs, Infrastructure/Repositories/ProductRepositoryImpl.cs, Core/UseCases/.
</context>

<task>
Genera un nuevo archivo clase Customer.cs, CustomerRepository.cs, CustomerRepositoryImpl.cs, CustomerMapper.cs, ICustomerRepository.cs, CustomerRepositoryImpl.cs. Respetando las convenciones arquitectónicas ya establecidas en [UTMMRKT]. Aplicando principios SOLID y las optimizaciones sintácticas de C# 14. Esto con el propósito de identificar compradores y sentar las bases para futuras estrategias de lealtad. Abarcando desde la entidad de dominio hasta los contratos de casos de uso.
</task>

<domain_model_requirements>
1. Entidad "Customer":
   - Ubicación: 'src/Core/Entities/'.
   - CustomerID: El ID debe ser único (int, PK).
   - FullName: Debe contener el nombre completo del cliente (string).
   - Email: Debe contener el correo electrónico del cliente (string).
   - IsActive: Estado del cliente (bool).
- Regla de negocio con respecto a 'Email':
    - El 'Email' debe validarse mediante lógica en el setter utilizando la palabra clave 'field' de C# 14.
    - Lanzar 'ArgumentException' si el formato es inválido.

2. Entidad "CustomerRepository":
    - Ubicación: 'src/Infrastructure/Models/Data/'.
    - Clase `public partial class` que replica el esquema DDL:
```sql
    CREATE TABLE dbo.Customer (
        CustomerId  INT           NOT NULL PRIMARY KEY IDENTITY,
        FullName    NVARCHAR(100) NOT NULL,
        Email       NVARCHAR(150) NOT NULL UNIQUE,
        IsActive    BIT           NOT NULL DEFAULT 1
    );
```
  - Aplicar la palabra clave 'field' en el setter de 'Email' para reflejar la restricción UNIQUE a nivel de objeto.
3. Contrato de repositorio "ICustomerRepository.cs":
    - Ubicación: 'src/Core/Repositories/'.
    - Métodos requeridos:
        - `GetAllAsync(CancellationToken ct = default)` -> `IAsyncEnumerable<Customer>`
        - `GetByIdAsync(int id, CancellationToken ct = default)` -> `Task<Customer?>`
        - `GetByEmailAsync(string email, CancellationToken ct = default)` -> `Task<Customer?>`
        - `AddAsync(Customer customer, CancellationToken ct = default)` -> `Task<Customer>`
  - La interfaz no debe conocer detalles de 'CustomerEntity' ni de Dapper. Solo debe trabajar con tipos del Dominio.
  - Incluir comentarios XML (///) en cada método, especificando posibles excepciones o comportamientos nulos.

  - Native AOT: Evita el uso de 'Task&lt;dynamic&gt;' o cualquier tipo que requiera reflexión en tiempo de ejecución.
4. Mapeo "CustomerMapper.cs":
  - Ubicación: 'src/Infrastructure/Mappers/'
  - Implementar usando **extension blocks** de C# 14 (que se igual que 'ProductMapper.cs').
  - Métodos requeridos:
    - `ToDomain()`: `CustomerEntity` -> `Customer`.
    - `ToEntity()`: `Customer` -> `CustomerEntity`.
  - Este código debe ser 100% estático y sin reflexión.

5. Implementación de repositorio "CustomerRepositoryImpl.cs":
    - Ubicación: 'src/Infrastructure/Repositories/'.
    - Para la inyección de dependencias se usará el 'IDbConnectionFactory' mediante **Primary Constructor**.
    - Mapeo manual vía 'SqlDataReader' (sin Dapper, sin reflexión).
    - Usar 'CustomerMapper' para la conversión a objetos de dominio.
    - 'GetAllAsync' debe implementarse con 'yield return' asíncrono para streaming compatible con Native AOT.

6. Contratos de Casos de Uso "src/Core/UseCases/":
  Generar una interfaz por cada caso de uso (ISP / SRP):
  - 'IFetchAllCustomersUseCase.cs'
  - 'IFetchCustomerByIdUseCase.cs'
  - 'IFetchCustomerByEmailUseCase.cs'
  - 'IRegisterCustomerUseCase.cs'
</domain_model_requirements>

<coding_standards_csharp14>
- **C# 14 `field` keyword**: Obligatorio en los setters con validación. 
    Recuerda que, no declares campos 'privados' manuales si 'field' es suficiente.
- **Primary Constructors**: Obligatorio para toda inyección de dependencias.
- **Extension Blocks**: Obligatorio para los Mappers.
- **IAsyncEnumerable + yield return**: Obligatorio en 'GetAllAsync'.
- **CancellationToken**: Parámetro final en todos los métodos asíncronos.
- **Native AOT**: Sin reflexión, sin tipos dinámicos, sin Expression Trees.
- **Idioma del código**: Inglés en todos los identificadores y comentarios.
- **File-scoped namespaces**: Obligatorio en todos los archivos generados.
</coding_standards_csharp14>

<cli_safety_protocol>
- Primero que todo, verifica si la existencia de cada directorio de destino. Si no existe, créalo antes de seguir.
- Recuerda que, antes, te tienes que inspirar en los repositorios que ya se te mencionaron ('Product.cs', 'ProductMapper.cs', 'IProductRepository.cs'). Esto para mantener la consistencia del proyecto.
- Tras generar 'CustomerRepositoryImpl.cs', confirmar que no hay llamadas genéricas de Dapper que dependan de reflexión interna.
</cli_safety_protocol>

<output_format>
Devuelve un documento Markdown técnico con las siguientes secciones:
1. **Árbol de directorios actualizado** mostrando los nuevos archivos integrados en la estructura existente del proyecto.
2. **Código fuente completo** de cada archivo generado, presentado en bloques de código independientes con el nombre del archivo como encabezado.
3. **Nota de Arquitectura**: Explica cómo la keyword 'field' de C# 14 eliminó boilerplate en la validación de 'Email' comparado con el enfoque tradicional de backing field privado.
4. **Nota de Rendimiento**: Justifica por qué el mapeo manual con 'SqlDataReader' es la solución correcta frente a Dapper dinámico en un contexto Native AOT.
5. **Registro de Dependencias**: Snippet para registrar 'ICustomerRepository' → 'CustomerRepositoryImpl' y los casos de uso en el 'ServiceCollection' de 'Program.cs'.
</output_format>