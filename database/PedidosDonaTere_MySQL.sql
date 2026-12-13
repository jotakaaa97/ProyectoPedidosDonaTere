-- =====================================================
-- Base de datos: dona_tere (MySQL 8.0.16+ / Workbench)
-- MVP de control de pedidos - Tamales y Pastelitos "Doña Tere"
-- =====================================================

CREATE DATABASE IF NOT EXISTS dona_tere
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE dona_tere;

-- ---------- TABLAS ----------

CREATE TABLE categorias (
    id      INT AUTO_INCREMENT PRIMARY KEY,
    nombre  VARCHAR(50) NOT NULL,
    activo  TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT uq_categorias_nombre UNIQUE (nombre)
);

CREATE TABLE productos (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nombre        VARCHAR(100) NOT NULL,
    precio        DECIMAL(10,2) NOT NULL,
    categoria_id  INT NOT NULL,
    disponible    TINYINT(1) NOT NULL DEFAULT 1,  -- disponibilidad del día
    activo        TINYINT(1) NOT NULL DEFAULT 1,  -- baja lógica (nunca se borra)
    CONSTRAINT fk_productos_categorias FOREIGN KEY (categoria_id) REFERENCES categorias(id),
    CONSTRAINT ck_productos_precio CHECK (precio > 0),
    CONSTRAINT uq_productos_nombre UNIQUE (nombre)
);

CREATE TABLE clientes (
    id        INT AUTO_INCREMENT PRIMARY KEY,
    nombre    VARCHAR(100) NOT NULL,
    telefono  VARCHAR(20) NOT NULL,
    activo    TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT uq_clientes_telefono UNIQUE (telefono)
);

CREATE TABLE pedidos (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    cliente_id      INT NOT NULL,
    fecha_registro  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_entrega   DATE NOT NULL,
    pagado          TINYINT(1) NOT NULL DEFAULT 0,
    estado          VARCHAR(15) NOT NULL DEFAULT 'Pendiente',
    total           DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_pedidos_clientes FOREIGN KEY (cliente_id) REFERENCES clientes(id),
    CONSTRAINT ck_pedidos_estado CHECK (estado IN ('Pendiente', 'Entregado', 'Cancelado')),
    CONSTRAINT ck_pedidos_total CHECK (total >= 0),
    -- La fecha de entrega debe ser al menos un día después del registro
    CONSTRAINT ck_pedidos_fecha CHECK (fecha_entrega > DATE(fecha_registro))
);

CREATE TABLE detalles_pedido (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    pedido_id        INT NOT NULL,
    producto_id      INT NOT NULL,
    cantidad         INT NOT NULL,
    precio_unitario  DECIMAL(10,2) NOT NULL,   -- precio al momento del pedido
    CONSTRAINT fk_detalles_pedidos FOREIGN KEY (pedido_id) REFERENCES pedidos(id),
    CONSTRAINT fk_detalles_productos FOREIGN KEY (producto_id) REFERENCES productos(id),
    CONSTRAINT ck_detalles_cantidad CHECK (cantidad > 0),
    CONSTRAINT ck_detalles_precio CHECK (precio_unitario > 0),
    CONSTRAINT uq_detalles_pedido_producto UNIQUE (pedido_id, producto_id)
);

-- ---------- ÍNDICES (para los reportes) ----------

CREATE INDEX ix_pedidos_fecha_entrega ON pedidos (fecha_entrega, estado);
CREATE INDEX ix_detalles_producto     ON detalles_pedido (producto_id);

-- ---------- DATOS DE PRUEBA ----------

INSERT INTO categorias (nombre) VALUES ('Tamales'), ('Pastelitos'), ('Bebidas');

INSERT INTO productos (nombre, precio, categoria_id, disponible) VALUES
    ('Tamal de rajas con queso', 25.00, 1, 1),
    ('Tamal de puerco en salsa roja', 25.00, 1, 1),
    ('Tamal dulce', 20.00, 1, 1),
    ('Pastelito de piña', 18.00, 2, 0),
    ('Pastelito de fresa', 18.00, 2, 1),
    ('Atole (litro)', 45.00, 3, 1),
    ('Champurrado (litro)', 55.00, 3, 1);

INSERT INTO clientes (nombre, telefono) VALUES
    ('María López', '8441234567'),
    ('Juan Pérez', '8447654321');

-- ---------- CONSULTAS DE LOS 3 REPORTES ----------

-- 1) Pedidos pendientes de entregar en una fecha (qué cocinar)
SET @fecha = '2026-10-25';
SELECT  p.id AS pedido, c.nombre AS cliente, pr.nombre AS producto, d.cantidad
FROM    pedidos p
JOIN    clientes c         ON c.id = p.cliente_id
JOIN    detalles_pedido d  ON d.pedido_id = p.id
JOIN    productos pr       ON pr.id = d.producto_id
WHERE   p.fecha_entrega = @fecha
  AND   p.estado = 'Pendiente'
ORDER BY pr.nombre, c.nombre;

-- 2) Productos más pedidos (excluye cancelados)
SELECT  pr.nombre AS producto, SUM(d.cantidad) AS total_piezas
FROM    detalles_pedido d
JOIN    pedidos p     ON p.id = d.pedido_id
JOIN    productos pr  ON pr.id = d.producto_id
WHERE   p.estado <> 'Cancelado'
GROUP BY pr.nombre
ORDER BY total_piezas DESC;

-- 3) Ventas del mes (por fecha de entrega, excluye cancelados)
SET @anio = 2026;
SET @mes = 10;
SELECT  SUM(total) AS ventas_del_mes
FROM    pedidos
WHERE   YEAR(fecha_entrega) = @anio
  AND   MONTH(fecha_entrega) = @mes
  AND   estado <> 'Cancelado';
