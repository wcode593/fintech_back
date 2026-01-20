# 📚 APITransactions - Documentación Oficial

---

## 🔹 Resumen del Proyecto

**APITransactions** es un microservicio para **gestionar cuentas bancarias y movimientos financieros** (depósitos y retiros).
Está desarrollado en **.NET 10**, con **Entity Framework Core**, y preparado para **pruebas unitarias e integración** usando **xUnit**, **Moq** y **InMemoryDatabase**.

El servicio se despliega con **Docker** en el puerto **8001**.

**Tecnologías clave:**

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- xUnit + FluentAssertions + Moq (tests)
- InMemoryDatabase (tests de integración)
- Docker + Docker Compose
- AutoMapper
- PostgreSQL / SQL Server (producción)

---

## 🚀 1. Requisitos Previos

Antes de ejecutar el proyecto, asegúrate de tener:

- [ ] **.NET 10 SDK**
- [ ] **Docker** y **Docker Compose**
- [ ] **Visual Studio 2022** o **VS Code**
- [ ] Terminal / CMD / PowerShell

---

## 🐳 2. Despliegue con Docker

### Paso 1: Construir contenedores

```bash
docker compose -f docker-compose.yml build
```

### Paso 2: Levantar servicios

```bash
docker compose -f docker-compose.yml up -d
```

> Todos los servicios estarán disponibles en **[http://localhost:8001](http://localhost:8001)**

### Paso 3: Verificar contenedores

```bash
docker ps
```

| CONTAINER NAME      | STATUS | PORTS                |
| ------------------- | ------ | -------------------- |
| apitransactions_web | Up     | 0.0.0.0:8001->80/tcp |
| sqlserver           | Up     | 1435                 |

---

## 📂 3. Estructura del Proyecto

```
APITransactions/
│
├─ APITransactions.API/            # Web API
│   ├─ Controllers/                # Services (AccountService, MovementsService)
│   └─ Program.cs
│
├─ APITransactions.Application/    # DTOs y lógica de aplicación
│   └─ DTOs/
│       ├─ Account/
│       └─ Movements/
│
├─ APITransactions.Domain/         # Entidades y modelos
│   └─ Entities/
│
├─ APITransactions.Infrastructure/ # Repositorios e interfaces
│   └─ Repositories/IRepository/
│
├─ APITransactionsTest/            # Tests unitarios e integración
│   ├─ unit_test/
│   └─ integration_tests/
│
└─ docker-compose.yml
```

---

## 🧾 4. Endpoints Principales

Todos los endpoints se exponen bajo **`http://localhost:8001/api`**

### 🔹 AccountService

| Método | Endpoint         | Descripción              | Request            | Response                     |
| ------ | ---------------- | ------------------------ | ------------------ | ---------------------------- |
| GET    | `/accounts`      | Listar todas las cuentas | —                  | 200 OK + lista de cuentas    |
| GET    | `/accounts/{id}` | Obtener cuenta por ID    | —                  | 200 OK / 404 NotFound        |
| POST   | `/accounts`      | Crear cuenta             | `CreateAccountDto` | 201 Created / 400 BadRequest |
| PUT    | `/accounts/{id}` | Actualizar cuenta        | `UpdateAccountDto` | 204 NoContent / 404 NotFound |
| DELETE | `/accounts/{id}` | Eliminar cuenta          | —                  | 204 NoContent / 404 NotFound |

### 🔹 MovementsService

| Método | Endpoint                                              | Descripción                 | Request             | Response                               |
| ------ | ----------------------------------------------------- | --------------------------- | ------------------- | -------------------------------------- |
| POST   | `/accounts/{id}/movements/deposit`                    | Depositar dinero            | `CreateMovementDto` | 200 OK / 404 NotFound / 400 BadRequest |
| POST   | `/accounts/{id}/movements/withdraw`                   | Retirar dinero              | `CreateMovementDto` | 200 OK / 404 NotFound / 400 BadRequest |
| GET    | `/accounts/{id}/movements/report?from={from}&to={to}` | Reporte por rango de fechas | Query: from, to     | 200 OK / 404 NotFound                  |

> ✅ DTOs importantes:
>
> - `CreateAccountDto`: `AccountNumber`, `AccountType`, `ClienteId`
> - `UpdateAccountDto`: `AccountNumber`, `AccountType`
> - `CreateMovementDto`: `Amount`

---

## 🧪 5. Pruebas Unitarias

- Ubicación: `APITransactionsTest/unit_test`
- Framework: **xUnit**
- Librerías: **Moq**, **FluentAssertions**

### Ejecutar todos los tests

```bash
dotnet test
```

### Ejecutar un test específico

```bash
dotnet test --filter "FullyQualifiedName~APITransactionsTest.AccountServiceTests"
```

### Ejemplo de prueba

```csharp
[Fact]
public void GetAccounts_ShouldReturnOkResult_WithAccountsList()
{
    var accounts = new List<Account> { new Account { AccountId = 1, Balance = 100 } };
    _accountRepoMock.Setup(r => r.GetAccounts()).Returns(accounts);

    var result = _service.GetAccounts() as OkObjectResult;

    (result!.Value as List<AccountResponseDtos>)!.Should().HaveCount(1);
}
```

---

## ⚡ 6. Consejos y Consideraciones

- ✅ Todos los tests usan **FluentAssertions** para aserciones limpias.
- ✅ Para tests de integración, usar `Guid.NewGuid().ToString()` para base de datos aislada.
- 🔒 API protegida con `[Authorize]` — en pruebas unitarias se simula autenticación.
- 📌 Puerto de despliegue: **8001**
- 🐳 Docker Compose asegura consistencia y reproducibilidad.

---

## ⚡ 7. Documentaciòn de Swagger

```bash
dotnet test --filter "FullyQualifiedName~APITransactionsTest.AccountServiceTests"
```
