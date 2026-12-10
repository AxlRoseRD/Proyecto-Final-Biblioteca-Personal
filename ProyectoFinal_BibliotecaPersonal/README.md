# Biblioteca Personal

Aplicación multiplataforma desarrollada con **.NET MAUI 9** para administrar una biblioteca personal. Permite registrar libros manualmente o buscarlos mediante **Google Books**, guardar la información en una base de datos local **SQLite**, organizar la colección y consultar estadísticas de lectura.

La aplicación utiliza el patrón **MVVM** para separar la interfaz, la lógica de presentación y el acceso a los datos. También incorpora navegación mediante **Shell** y una interfaz compatible con temas claro y oscuro.

## Funcionalidades implementadas

### Biblioteca personal

- Visualizar los libros guardados en una colección.
- Buscar libros por título o autor.
- Filtrar la colección por género y por estado de lectura: todos, leídos o pendientes.
- Marcar un libro como leído o pendiente.
- Abrir la ficha de detalles de un libro.
- Eliminar libros con confirmación previa.

### Búsqueda con Google Books

- Buscar libros en la API de Google Books.
- Mostrar los resultados encontrados.
- Seleccionar un resultado para consultar sus detalles.
- Añadir un libro encontrado a la biblioteca local.
- Evitar registros duplicados mediante la comparación del ISBN normalizado o, cuando no hay ISBN disponible, del título y el autor.

### Registro y edición de libros

- Registrar libros manualmente.
- Editar la información de los libros guardados.
- Guardar datos como título, autor, ISBN, año, cantidad de páginas, género, descripción y portada.
- Indicar si un libro ya fue leído y asignarle una valoración.
- Validar los campos obligatorios y los formatos numéricos.
- Validar ISBN-10 e ISBN-13, permitiendo dejar el ISBN vacío cuando no se dispone de él.
- Descartar cambios durante la edición sin modificar el registro original.
- Eliminar libros desde su pantalla de detalles, con confirmación previa.

### Estadísticas de lectura

- Consultar la cantidad total de libros.
- Consultar cuántos libros están leídos y cuántos están pendientes.
- Consultar el total de páginas leídas.
- Consultar la valoración promedio.
- Visualizar la distribución de libros por género.
- Representar el progreso y la distribución mediante gráficos dibujados con **GraphicsView**.
- Actualizar las estadísticas después de modificar la biblioteca.

### Interfaz y experiencia de usuario

- Navegación entre las secciones mediante **Shell**.
- Diseño basado en recursos y estilos reutilizables.
- Compatibilidad con temas claro y oscuro.
- Listas desplazables con controles principales y acciones importantes siempre accesibles.
- Indicadores de carga, mensajes de error y estados vacíos.
- Confirmaciones antes de eliminar registros y mensajes al completar operaciones.

## Tecnologías utilizadas

- **C#**
- **.NET MAUI 9**
- **XAML** para construir las interfaces.
- **SQLite** mediante `sqlite-net-pcl` para el almacenamiento local.
- **Google Books API** para la búsqueda de libros.
- **CommunityToolkit.Mvvm** para implementar propiedades y comandos del patrón MVVM.
- **GraphicsView** e `IDrawable` para los gráficos de estadísticas.
- **Shell** para la navegación de la aplicación.

## Requisitos previos

Para abrir y ejecutar el proyecto desde Visual Studio se necesita:

- Windows con **Visual Studio 2022**.
- La carga de trabajo **.NET Multi-platform App UI development (MAUI)** instalada.
- El SDK de **.NET 9**.
- Un destino de ejecución compatible, por ejemplo, un emulador Android configurado o un dispositivo Android conectado.
- Conexión a Internet para utilizar la búsqueda de Google Books.

> Los destinos disponibles dependen de los *Target Frameworks* configurados en el archivo `.csproj` y de las plataformas instaladas en el equipo.

## Configuración de Google Books API

La aplicación utiliza una API Key de Google Books para realizar búsquedas y consultar los detalles de los libros.

Cada persona que clone el repositorio debe configurar su propia API Key antes de ejecutar la aplicación.

### 1. Obtener una API Key

1. Acceder a [Google Cloud Console](https://console.cloud.google.com/).
2. Crear un proyecto nuevo o seleccionar uno existente.
3. Abrir la [biblioteca de APIs de Google Cloud](https://console.cloud.google.com/apis/library).
4. Buscar **Books API** y habilitarla.
5. Dirigirse a la sección **APIs & Services → Credentials**.
6. Seleccionar **Create Credentials → API Key**.
7. Copiar la clave generada.

Se recomienda restringir la API Key para permitir únicamente el acceso a Google Books API.

### 2. Configurar la clave en el proyecto

Después de clonar el repositorio, seguir estos pasos:

1. Abrir la carpeta del proyecto en Visual Studio.
2. Crear una carpeta llamada `Configuration` en el directorio raíz del proyecto.
3. Dentro de esa carpeta, crear un archivo llamado `ApiSettings.cs`.
4. Añadir el siguiente código:

```csharp
namespace ProyectoFinal_BibliotecaPersonal.Configuration
{
    public static class ApiSettings
    {
        public const string GoogleBooksApiKey = "PEGA_TU_API_KEY_AQUI";
    }
}
```

5. Sustituir `PEGA_TU_API_KEY_AQUI` por la API Key obtenida en Google Cloud Console.
6. Guardar el archivo.

La aplicación utilizará esta configuración desde `BookApiService` para realizar las solicitudes a Google Books.

> **Importante:** El archivo `Configuration/ApiSettings.cs` está excluido del control de versiones mediante `.gitignore` para evitar publicar credenciales personales. No se debe subir este archivo a GitHub ni compartir la API Key.

> La clave incorporada en una aplicación cliente no es completamente secreta, por lo que se recomienda aplicar las restricciones disponibles en Google Cloud.

## Instrucciones de ejecución

1. Abrir Visual Studio 2022.
2. Seleccionar **Abrir un proyecto o una solución** y abrir el archivo de solución (`.sln`) del proyecto. Si no se dispone de la solución, se puede abrir directamente `ProyectoFinal_BibliotecaPersonal.csproj`.
3. Esperar a que Visual Studio restaure los paquetes NuGet. También se puede hacer clic derecho sobre la solución y seleccionar **Restaurar paquetes NuGet**.
4. Verificar que se haya creado y configurado correctamente `Configuration/ApiSettings.cs`.
5. Seleccionar como destino un emulador Android, un dispositivo conectado u otra plataforma compatible con los *Target Frameworks* del proyecto.
6. Ejecutar con **F5** para iniciar la aplicación con el depurador, o con **Ctrl + F5** para ejecutarla sin el depurador.

La base de datos SQLite se crea en el almacenamiento local de la aplicación durante su inicialización. No es necesario crear manualmente el archivo de base de datos antes de iniciar la aplicación.

## Capturas de pantalla

### 1. Biblioteca principal

![Biblioteca principal](docs/screenshots/01-biblioteca-principal.png)

### 2. Búsqueda de libros con Google Books

![Búsqueda de libros con Google Books](docs/screenshots/02-busqueda-google-books.png)

### 3. Detalles de un libro

![Detalles de un libro](docs/screenshots/03-detalles-libro.png)

### 4. Registro manual de un libro

![Registro manual de un libro](docs/screenshots/04-registro-manual.png)

### 5. Estadísticas de lectura

![Estadísticas de lectura](docs/screenshots/05-estadisticas.png)

### 6. Tema oscuro

![Interfaz con tema oscuro](docs/screenshots/06-tema-oscuro.png)

## Persistencia de datos

Los libros se almacenan localmente en una base de datos SQLite dentro del directorio de datos de la aplicación. Por tanto, los registros pertenecen a la instalación local y no se sincronizan automáticamente entre dispositivos.

## Estado del proyecto

Proyecto académico desarrollado como aplicación de biblioteca personal. Las funcionalidades principales fueron implementadas y sometidas a pruebas manuales durante el desarrollo.