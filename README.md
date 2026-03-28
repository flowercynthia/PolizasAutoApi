# Sistema de Emisión de Pólizas de Seguros de Auto – Seguros LAFISE

## Descripción
Este proyecto es un prototipo funcional para el módulo de emisión de pólizas de automóviles. Permite a un ejecutivo:

- Consultar catálogos de clientes y coberturas.
- Emitir una póliza asociando un cliente existente, un vehículo y coberturas seleccionadas.
- Consultar el detalle de una póliza emitida.
- Listar todas las pólizas emitidas.

El proyecto está desarrollado en **C# (.NET 10)**, utilizando **ASP.NET Core Web API** y **Entity Framework Core** con **SQL Server**.  
Arquitectura basada en capas: **Controller → Service → Repository → DB**.

---

## Requerimientos
- **.NET 10 SDK**  
- SQL Server (local o remoto)  
- Visual Studio 2026 o VS Code  
- Postman (para probar los endpoints usando la colección incluida)

---

## Configuración de la Base de Datos con EF Core (Code First)
1. Asegúrate de tener SQL Server disponible (local o remoto).
2. Configura la cadena de conexión en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SegurosDB;Trusted_Connection=True;"
  }
}
```
---
## Ejecuta las migraciones para crear la base de datos y tablas:

```bash
dotnet ef database update
```

Esto creará automáticamente las tablas: `Clientes`, `Vehiculos`, `Coberturas` y `Polizas`.



---
## Configuración y ejecución del proyecto
1. Clonar el repositorio.

```bash
git clone <URL_DEL_REPOSITORIO>
cd SegurosApi
```
2. Restaurar paquetes NuGet:

```bash
dotnet restore
```

3. Ejecutar la API:

```bash
dotnet run
```

* La API estará disponible en http://localhost:5219/
* Puedes probar los endpoints usando la colección de Postman incluida en el repositorio.

---

## Endpoints
### Catálogos

* `GET /api/clientes` → Lista todos los clientes.
* `GET /api/coberturas` → Lista todas las coberturas disponibles

### Emisión de Póliza

* `POST /api/polizas/emitir`→ Recibe el ID del cliente, los datos del vehículo y las coberturas seleccionadas.

### Consulta de Póliza
* `GET /api/polizas/{id}` → Devuelve el detalle de la póliza por ID.

### Historial de Pólizas
* `GET /api/polizas` → Lista todas las pólizas emitidas.


**Nota:** Para ver ejemplos completos de request/response, usar la colección de Postman incluida.

---
## Manejo de Errores

* `400 Bad Request` → Datos inválidos o faltantes.
* `404 Not Found` → Cliente o póliza no encontrada.
* `201 Created` → Póliza emitida correctamente.

---

## Notas:

* Catálogos solo lectura.
* Emisión crea registro de póliza y vehículo asociado.
* Cliente ya existente, se usa `clienteId`.
* Arquitectura: Controller → Service → Repository → DB.


## Pruebas
* La colección de Postman incluida permite probar todos los endpoints de manera sencilla.
* Contiene todos los escenarios principales: emisión, consulta y listado de pólizas.
