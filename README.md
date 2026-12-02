
# Gimnasio API

**Plataforma integral para la gestión y administración de gimnasios.**

> Estado del proyecto: En desarrollo.

## 1. Descripción del proyecto

Gimnasio API es el componente backend de una plataforma integral diseñada para administrar y centralizar las operaciones de gimnasios, permitiendo gestionar diferentes empresas y sus respectivas sucursales desde un mismo sistema.

El proyecto tiene como propósito proporcionar una solución flexible, escalable y adaptable a las necesidades operativas de gimnasios de distintos tamaños, desde establecimientos independientes hasta organizaciones con múltiples sucursales.

La API concentra la lógica de negocio, la administración de información y los servicios necesarios para que los diferentes módulos de la plataforma puedan operar de manera coordinada.

Su diseño contempla una gestión centralizada de los recursos y procesos del gimnasio, manteniendo la información organizada y permitiendo que las operaciones de cada empresa y sucursal se administren de acuerdo con sus correspondientes configuraciones y permisos.

## 2. Objetivos del sistema

- **Gestión multiempresa:** permitir la administración de diferentes gimnasios dentro de una misma plataforma.
- **Administración de sucursales:** gestionar múltiples establecimientos pertenecientes a una misma empresa.
- **Centralización de operaciones:** integrar los diferentes procesos administrativos y operativos del gimnasio.
- **Control de socios y membresías:** administrar el registro de socios, planes, inscripciones, renovaciones y vigencias.
- **Gestión administrativa:** controlar usuarios, roles, permisos y configuraciones.
- **Operación comercial:** gestionar ventas, pagos, cajas, cortes y movimientos financieros.
- **Administración de recursos:** controlar productos, inventarios, servicios y demás recursos utilizados por el gimnasio.
- **Evolución del sistema:** facilitar la incorporación de nuevos módulos y funcionalidades conforme crezcan las necesidades del negocio.

## 3. Arquitectura del proyecto

El proyecto está organizado mediante una arquitectura por capas, separando las responsabilidades de presentación, aplicación, dominio e infraestructura.

Esta separación busca mantener el código organizado, facilitar su mantenimiento y permitir que las reglas de negocio permanezcan independientes de los mecanismos de comunicación y persistencia.

### Estructura de la solución

```text
Gimnasio/
│
├── Gimnasio.API/
│
├── Gimnasio.API.Application/
│
├── Gimnasio.API.Domain/
│
└── Gimnasio.API.Infraestructure/
```

### 3.1 Gimnasio.API

**Capa de presentación**

Es el punto de entrada de las solicitudes realizadas por los consumidores de la API.

Sus responsabilidades principales son:

- Exponer los endpoints HTTP.
- Recibir y procesar las solicitudes.
- Validar los parámetros de entrada correspondientes.
- Delegar las operaciones a los servicios de aplicación.
- Construir y devolver las respuestas HTTP.
- Gestionar aspectos transversales como autenticación, autorización y middleware.

Esta capa no debe contener reglas de negocio ni implementar directamente operaciones de acceso a datos.

### 3.2 Gimnasio.API.Application

**Capa de aplicación**

Coordina la ejecución de los casos de uso del sistema y establece la comunicación entre la capa de presentación y el dominio.

Sus responsabilidades principales son:

- Implementar los servicios de aplicación.
- Coordinar las operaciones necesarias para cada caso de uso.
- Definir contratos e interfaces de los servicios.
- Administrar los DTOs utilizados para transferir información.
- Gestionar los modelos estandarizados de respuesta.
- Coordinar las validaciones necesarias para ejecutar las operaciones.

Esta capa representa la lógica de aplicación, indicando cómo se ejecutan las operaciones del sistema sin depender directamente de los detalles de infraestructura.

### 3.3 Gimnasio.API.Domain

**Capa de dominio**

Representa el núcleo del negocio y contiene los conceptos, reglas y comportamientos que definen el funcionamiento del sistema de gimnasios.

Sus responsabilidades principales son:

- Contener las entidades y conceptos fundamentales del negocio.
- Definir reglas e invariantes del dominio.
- Implementar objetos de valor (Value Objects).
- Agrupar comportamientos y reglas de negocio mediante servicios de dominio cuando sea necesario.
- Definir contratos propios del dominio.
- Mantener las reglas de negocio independientes de tecnologías externas.

Esta capa debe proteger la integridad de las operaciones del negocio, evitando que las reglas fundamentales dependan de controladores, bases de datos o mecanismos de comunicación.

### 3.4 Gimnasio.API.Infraestructure

**Capa de infraestructura**

Contiene las implementaciones técnicas necesarias para conectar el sistema con recursos externos y mecanismos de persistencia.

Sus responsabilidades principales son:

- Implementar el acceso a SQL Server mediante Entity Framework Core.
- Administrar el contexto de base de datos.
- Implementar los repositorios.
- Gestionar el patrón Unit of Work.
- Implementar los mecanismos de persistencia y consulta.
- Proporcionar las implementaciones de los contratos definidos por las capas internas.
- Gestionar integraciones con servicios externos cuando sean necesarias.

Esta capa encapsula los detalles técnicos de almacenamiento y comunicación, evitando que contaminen las reglas de negocio.

## 4. Tecnologías utilizadas

El proyecto utiliza las siguientes tecnologías, herramientas y patrones de desarrollo:

- **Backend:** C# y ASP.NET Core Web API.
- **Framework:** .NET.
- **ORM:** Entity Framework Core.
- **Base de datos:** Microsoft SQL Server.
- **Enfoque de persistencia:** Database First.
- **Patrones:** Repository Pattern y Unit of Work.
- **Arquitectura:** Separación por capas y principios de Clean Architecture.
- **Documentación:** Swagger / OpenAPI.
- **Control de versiones:** Git y GitHub.

## 5. Convenciones de desarrollo

Para mantener la consistencia, legibilidad y organización del código, el proyecto establece las siguientes convenciones:

### 5.1 Nomenclatura

| Elemento | Convención | Ejemplo |
|---|---|---|
| Controladores | PascalCase | `SociosController` |
| Servicios | PascalCase | `SocioService` |
| Interfaces | Prefijo I | `ISocioService` |
| Repositorios | PascalCase | `SocioRepository` |
| DTOs | Sufijo Dto | `SocioDto` |
| Entidades | PascalCase | `Socio` |
| Métodos | PascalCase | `ObtenerSocios` |
| Variables | camelCase | `socioId` |
| Propiedades | PascalCase | `NombreCompleto` |

### 5.2 Organización del código

- Mantener las responsabilidades correspondientes a cada capa.
- Evitar colocar reglas de negocio directamente en los controladores.
- Utilizar interfaces para establecer contratos entre componentes.
- Centralizar las operaciones de persistencia mediante repositorios y Unit of Work.
- Utilizar DTOs para transportar información entre las diferentes capas.
- Mantener una estructura de respuestas consistente en los endpoints.
- Implementar operaciones asíncronas cuando corresponda.
- Evitar dependencias innecesarias entre proyectos.

### 5.3 Convenciones para ramas Git

Para mantener una organización uniforme en el repositorio, se establece el siguiente formato para los nombres de las ramas:

**Formato recomendado:**

```text
tipo/CU-ID-descripcion
```

Reglas de nomenclatura:

- Utilizar únicamente letras minúsculas.
- No utilizar espacios.
- No utilizar acentos ni caracteres especiales.
- Separar las palabras mediante guiones (`-`).
- Incluir el identificador de la tarea de ClickUp (`CU-ID`).
- Utilizar el tipo de rama correspondiente al propósito del cambio.

**Tipos de ramas:**

| Prefijo | Uso | Ejemplo |
|---|---|---|
| `feature/` | Nueva funcionalidad | `feature/1k599gtxzvj-gestion-de-socios` |
| `bugfix/` | Corrección de errores | `bugfix/1k599gtxzvj-corregir-renovacion` |
| `hotfix/` | Corrección urgente | `hotfix/1k599gtxzvj-error-autenticacion` |
| `refactor/` | Refactorización de código | `refactor/1k599gtxzvj-reorganizar-servicios` |
| `docs/` | Cambios en documentación | `docs/1k599gtxzvj-actualizar-readme` |

**Ejemplo de flujo de trabajo:**

```bash
# Actualizar la rama de desarrollo
git checkout desarrollo
git pull origin desarrollo

# Crear una nueva rama para la tarea
git checkout -b feature/1k599gtxzvj-gestion-de-socios

# Agregar cambios
git add .

# Confirmar cambios
git commit -m "feat: implementar gestion de socios"

# Publicar la rama
git push -u origin feature/1k599gtxzvj-gestion-de-socios
```

Los cambios deberán integrarse mediante Pull Requests, permitiendo revisar el código antes de incorporarlo a las ramas principales.

## 6. Instalación y ejecución

### 6.1 Requisitos previos

Antes de ejecutar el proyecto, es necesario contar con:

- SDK de .NET compatible con la solución.
- Microsoft SQL Server.
- Visual Studio o Visual Studio Code.
- Git.

### 6.2 Clonar el repositorio

```bash
git clone URL_DEL_REPOSITORIO
```

Ingresar al directorio del proyecto:

```bash
cd Gimnasio
```

### 6.3 Restaurar dependencias

```bash
dotnet restore
```

### 6.4 Configurar la conexión a la base de datos

Configurar la cadena de conexión correspondiente al entorno de desarrollo en el archivo de configuración de la API.

Ejemplo:

```json
{
  "ConnectionStrings": {
    "GimnasioConnection": "Server=SERVIDOR;Database=GimnasioDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

La cadena anterior es ilustrativa. Debe ajustarse a las credenciales y configuración del entorno.

### 6.5 Compilar la solución

```bash
dotnet build
```

### 6.6 Ejecutar la API

```bash
dotnet run --project Gimnasio.API
```

### 6.7 Consultar la documentación

Una vez iniciada la aplicación, acceder a Swagger mediante la dirección configurada para el entorno local:

```text
https://localhost:PUERTO/swagger
```

## 7. Evolución del proyecto

Gimnasio API está concebida como una plataforma en constante evolución.

Su estructura permite incorporar nuevos módulos y ampliar las funcionalidades existentes conforme se identifiquen nuevas necesidades operativas y administrativas.

Entre las áreas contempladas para el crecimiento del sistema se encuentran:

- Administración de socios y membresías.
- Control de accesos y asistencias.
- Gestión de sucursales y horarios.
- Ventas, pagos y administración de cajas.
- Control de inventarios y productos.
- Administración de clases y actividades.
- Gestión de rutinas y servicios.
- Notificaciones y documentación.
- Reportes e indicadores administrativos.

---

**Gimnasio API**  
Desarrollado por el equipo de Café Virtual.
