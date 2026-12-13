# Doña Tere — Control de pedidos (MVP)

Sistema de control de pedidos para el negocio familiar **Tamales y Pastelitos "Doña Tere"**.
Proyecto de la unidad: API Web en .NET con arquitectura en capas + cliente WPF con patrón MVVM.
La estructura de la API sigue la del proyecto RecetarioHogar visto en clase.

## Integrantes

- [COMPLETAR] Nombre completo 1
- [COMPLETAR] Nombre completo 2

Equipo número: [COMPLETAR] (par → proyecto "Doña Tere")

## Estructura de la solución

```
PedidosDonaTere.slnx
├── PedidosDonaTere.Core/          Capa compartida (la usan la API y el cliente)
│   ├── DTOs/               Un archivo por DTO: XDTO, CreateXDTO, EditXDTO...
│   ├── Validators/         Reglas de formato: XCreateValidator, XEditValidator (IsValid virtual)
│   └── EstadoPedido.cs     Constantes de estado (Pendiente, Entregado, Cancelado)
├── PedidosDonaTere.Api/           API Web
│   ├── Controllers/        Validator.IsValid → Service → Ok(data) / BadRequest(errores) / NotFound()
│   ├── Services/           Lógica: GetAll, GetById, Create, Update, Delete
│   ├── Repositories/       Repository<T> genérico: único acceso a datos
│   ├── Validators/         NewXValidator / EditXValidator: heredan de Core y consultan la BD
│   ├── Mappers/            Métodos de extensión: ToDTO, ToEntity, ApplyTo
│   ├── Entities/           Categorias, Productos, Clientes, Pedidos, DetallesPedido
│   └── Data/               PedidosDonaTereContext (mapeo a las tablas de MySQL)
├── PedidosDonaTere.Client/        Cliente WPF con MVVM: Views → ViewModels → ApiService (HttpClient)
└── database/               Script PedidosDonaTere_MySQL.sql
```

Flujo de una petición: `Controller → Validator (formato + BD) → Service → Repository → MySQL`.
Los errores de validación se devuelven como `400 Bad Request` con la lista de textos; si el registro no existe, `404`.

## Requisitos

- .NET 10 SDK
- Visual Studio 2022/2026 (cargas de trabajo "ASP.NET" y "Escritorio .NET")
- MySQL 8.0.16 o superior y MySQL Workbench
- Windows (el cliente es WPF)

## Cómo ejecutar

### 1. Base de datos
1. Abrir `database/PedidosDonaTere_MySQL.sql` en MySQL Workbench (File → Open SQL Script).
2. Ejecutarlo completo. Crea la base `dona_tere`, las tablas, datos de prueba y las consultas de los reportes.

### 2. API
1. En `PedidosDonaTere.Api/appsettings.json` poner la contraseña de MySQL en `PedidosDonaTereConnectionString`.
2. Ejecutar el proyecto `PedidosDonaTere.Api` (perfil `http`) o:
   ```
   dotnet run --project PedidosDonaTere.Api
   ```
3. Escucha en `http://0.0.0.0:5080`. Swagger: `http://localhost:5080/swagger`.

### 3. Cliente WPF
Con la API encendida, ejecutar el proyecto `PedidosDonaTere.Client`.
Si la API está en otra computadora, definir la variable de entorno `DONATERE_API_URL`
(ejemplo: `http://192.168.1.50:5080/`) antes de abrir el cliente.

### Consulta desde el celular
La API escucha en toda la red local, así que desde el celular (misma red Wi-Fi) se puede abrir
`http://IP-DE-LA-COMPUTADORA:5080/swagger` y consultar `GET /api/pedidos` o `GET /api/reportes/pendientes`.
Puede ser necesario permitir el puerto 5080 en el firewall de Windows.

## Reglas de negocio (salen del acta de entrevista)

| Regla del acta | Dónde se aplica |
|---|---|
| No se anota un pedido para fecha pasada ni para el mismo día | `PedidoCreateValidator` (Core) |
| No se anotan productos no disponibles ese día | `NewPedidoValidator` (Api) |
| El total se calcula solo | `PedidoService.Create` (el cliente nunca manda precios ni total) |
| El precio queda congelado en el pedido | `DetallesPedido.PrecioUnitario` |
| Nada se pierde: todo queda en historial | Baja lógica (`Activo`) en categorías, productos y clientes; los pedidos no se borran |
| La disponibilidad es diaria y no elimina el producto | `PUT /api/productos/{id}/disponibilidad` |
| No se puede borrar una categoría con productos activos | `DeleteCategoriaValidator` (Api) |
| No se puede cancelar el día de la entrega | `EditPedidoEstadoValidator` (Api) |
| Solo un pedido pendiente puede pasar a Entregado/Cancelado | `EditPedidoEstadoValidator` (Api) |
| Un solo usuario | No hay login: es una herramienta personal |

## Endpoints

| Verbo | Ruta | Descripción |
|---|---|---|
| GET | `/api/categorias`, `/api/categorias/{id}` | Listar / detalle con sus productos |
| GET | `/api/productos?categoriaId=&disponible=`, `/api/productos/{id}` | Listar / detalle |
| GET | `/api/clientes?nombre=`, `/api/clientes/{id}` | Listar / detalle |
| GET | `/api/pedidos?fechaEntrega=&estado=&pagado=&clienteId=`, `/api/pedidos/{id}` | Listar / detalle con productos |
| GET | `/api/reportes/pendientes?fecha=` | Reporte 1: pedidos pendientes de una fecha + total a cocinar |
| GET | `/api/reportes/productos-mas-pedidos?top=` | Reporte 2: productos más pedidos |
| GET | `/api/reportes/ventas-mes?anio=&mes=` | Reporte 3: ventas del mes (vendido, cobrado, por cobrar) |
| POST | `/api/categorias`, `/api/productos`, `/api/clientes`, `/api/pedidos` | Crear |
| PUT | `/api/categorias/{id}`, `/api/productos/{id}`, `/api/clientes/{id}` | Editar |
| PUT | `/api/productos/{id}/disponibilidad` | Activar/desactivar producto del día |
| PUT | `/api/pedidos/{id}/pago` | Marcar pagado / no pagado |
| PUT | `/api/pedidos/{id}/estado` | Marcar Entregado o Cancelado |
| DELETE | `/api/categorias/{id}`, `/api/productos/{id}`, `/api/clientes/{id}` | Baja lógica |

Códigos: `200` OK (también en POST y DELETE) · `400` lista de errores de validación · `404` no existe.

Ejemplo `POST /api/pedidos`:
```json
{
  "clienteId": 1,
  "fechaEntrega": "2026-10-30",
  "pagado": false,
  "detalles": [
    { "productoId": 1, "cantidad": 12 },
    { "productoId": 6, "cantidad": 2 }
  ]
}
```

## Cliente WPF (MVVM)

- **Views** (XAML): solo presentación y bindings; el code-behind únicamente llama a `InitializeComponent`.
- **ViewModels**: estado y comandos (`RelayCommand` / `AsyncRelayCommand`). No conocen `HttpClient` ni `MessageBox`.
- **Services/ApiService**: único lugar que habla HTTP con la API.
- Pestañas: Nuevo pedido, Pedidos, Productos, Categorías, Clientes, Reportes.

## Uso de IA

Ver la carpeta [`ia/`](ia/): `DECLARACION.md` y `prompts.md`.
