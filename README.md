#  BackendTestDotNetAV – .NET 6 + PostgreSQL + Docker Compose

Proyecto desarrollado como parte de una evaluación técnica.  
Implementa una **API REST en .NET 6** con persistencia en **PostgreSQL**, utilizando **Docker Compose** para orquestar ambos servicios.

---

##  Estructura del proyecto

```
BackendTestDotNetAV.sln
│
├── BackendTestDotNetAV.Api/       → Proyecto principal (API REST .NET 6)
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Migrations/
│   ├── appsettings.json
│   └── Dockerfile
│
├── BackendTestDotNetAV.Tests/     → Pruebas unitarias (XUnit)
│
└── docker-compose.yml             → Orquestación de API + PostgreSQL
```

---

##  Requisitos previos

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) o superior  
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)  
- (Opcional) Visual Studio 2022 o VS Code

---

##  Ejecución local (sin Docker)

1 Restaurar dependencias  
```bash
dotnet restore
```

2️ Compilar la solución  
```bash
dotnet build
```

3️ Ejecutar las pruebas unitarias  
```bash
dotnet test
```

4️ Crear y aplicar las migraciones (solo la primera vez):  
```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project BackendTestDotNetAV.Api
```

5️ Ejecutar la API  
```bash
cd BackendTestDotNetAV.Api
dotnet run
```

 **URL de prueba:**  
[http://localhost:5000/api/marcasautos](http://localhost:5000/api/marcasautos)

---

##  Ejecución con Docker Compose

1️ Construir e iniciar los contenedores:  
```bash
docker-compose up --build
```

Esto levantará dos servicios:

| Servicio | Descripción | Puerto |
|-----------|--------------|--------|
| `postgres` | Base de datos PostgreSQL | 5432 |
| `api` | Aplicación .NET 6 | 8080 |

2️ Verifica que ambos estén corriendo:  
```bash
docker ps
```

3️ Accede a la API:

- Swagger UI → [http://localhost:8080/swagger](http://localhost:8080/swagger)  
- Endpoint principal → [http://localhost:8080/api/marcasautos](http://localhost:8080/api/marcasautos)

---

##  Migraciones automáticas

La API ejecuta automáticamente las migraciones de Entity Framework Core al iniciar el contenedor, gracias a la siguiente línea en `Program.cs`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}
```

Esto garantiza que las tablas y los datos iniciales se creen automáticamente al levantar la aplicación.

---

##  Datos iniciales (Seed)

La base de datos se inicializa con los siguientes registros:

| Id | Nombre |
|----|---------|
| 1  | Toyota  |
| 2  | Honda   |
| 3  | Ford    |

---

##  Comandos útiles

Ver tablas en la base de datos dentro del contenedor:
```bash
docker exec -it backendtestdotnetav_solution-postgres-1 psql -U postgres -d marcasdb
\dt
```

Salir del cliente PostgreSQL:
```sql
\q
```

Eliminar contenedores y volúmenes:
```bash
docker-compose down -v
```

---

##  Resultado esperado

Al ejecutar `docker-compose up --build`, el entorno:

- Levanta PostgreSQL y la API REST .NET 6  
- Aplica automáticamente las migraciones de EF Core  
- Inserta los datos iniciales  
- Expone la documentación en **Swagger UI**:  
   [http://localhost:8080/swagger](http://localhost:8080/swagger)

---

## 👨 Autor

**Alberto Velásquez**  
Proyecto técnico .NET 6 / PostgreSQL / Docker  
2025
