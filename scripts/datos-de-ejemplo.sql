-- Datos de ejemplo para que Colmado JRG no se vea vacío: 10 categorías, 10 productos y 10 clientes.
-- Se puede ejecutar varias veces: no repite lo que ya existe (compara por nombre, código y cédula).
-- Uso:  sqlcmd -S localhost -E -C -I -d ColmadoPOS -f 65001 -i scripts\datos-de-ejemplo.sql
SET NOCOUNT ON;

-- ---------- Categorías ----------
INSERT INTO Categorias (Nombre, Descripcion)
SELECT v.Nombre, v.Descripcion
FROM (VALUES
    (N'Carnes y pollo',      N'Pollo, cerdo, res y huevos'),
    (N'Víveres',             N'Plátanos, yuca, papa, auyama y otros'),
    (N'Panadería',           N'Pan de agua, pan sobao y repostería'),
    (N'Snacks y dulces',     N'Galletas, chicles, caramelos y picaderas'),
    (N'Enlatados',           N'Sardinas, atún, salsa y vegetales en lata'),
    (N'Condimentos',         N'Sazón, orégano, ajo y salsas'),
    (N'Café y desayuno',     N'Café, chocolate, avena y cereales'),
    (N'Licores',             N'Ron, cerveza y vino'),
    (N'Desechables',         N'Vasos, platos, fundas y envases'),
    (N'Mascotas',            N'Alimento para perros y gatos')
) AS v(Nombre, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM Categorias c WHERE c.Nombre = v.Nombre);

-- ---------- Productos ----------
INSERT INTO Productos (Codigo, Nombre, UnidadMedida, PrecioVenta, Stock, CategoriaId)
SELECT v.Codigo, v.Nombre, v.Unidad, v.Precio, v.Stock, c.Id
FROM (VALUES
    (N'CAR-001', N'Pollo entero',               N'Libra',   75.00,  60.00, N'Carnes y pollo'),
    (N'VIV-001', N'Plátano verde',              N'Unidad',  25.00, 120.00, N'Víveres'),
    (N'PAN-001', N'Pan de agua',                N'Unidad',  10.00, 150.00, N'Panadería'),
    (N'SNK-001', N'Galletas de soda',           N'Paquete', 35.00,  80.00, N'Snacks y dulces'),
    (N'ENL-001', N'Sardinas en lata',           N'Lata',    55.00,  70.00, N'Enlatados'),
    (N'CON-001', N'Sazón completo',             N'Sobre',   10.00, 200.00, N'Condimentos'),
    (N'CAF-001', N'Café molido 1 libra',        N'Paquete', 185.00, 40.00, N'Café y desayuno'),
    (N'LIC-001', N'Ron 750 ml',                 N'Botella', 450.00, 30.00, N'Licores'),
    (N'DES-001', N'Vasos desechables (50)',     N'Paquete', 120.00, 25.00, N'Desechables'),
    (N'MAS-001', N'Alimento para perro',        N'Libra',   65.00,  40.00, N'Mascotas')
) AS v(Codigo, Nombre, Unidad, Precio, Stock, Categoria)
JOIN Categorias c ON c.Nombre = v.Categoria
WHERE NOT EXISTS (SELECT 1 FROM Productos p WHERE p.Codigo = v.Codigo);

-- ---------- Clientes (datos inventados) ----------
INSERT INTO Clientes (Nombre, Cedula, Telefono, Direccion)
SELECT v.Nombre, v.Cedula, v.Telefono, v.Direccion
FROM (VALUES
    (N'María Altagracia Pérez',  N'001-0000101-1', N'809-555-0101', N'Calle Duarte #12, Los Alcarrizos'),
    (N'José Manuel Rodríguez',   N'001-0000102-2', N'829-555-0102', N'Calle Principal #45, Villa Mella'),
    (N'Ana Beatriz Santos',      N'001-0000103-3', N'849-555-0103', N'Av. Independencia #230, Santo Domingo'),
    (N'Pedro Antonio Martínez',  N'001-0000104-4', N'809-555-0104', N'Calle 4 #8, Herrera'),
    (N'Luisa Fernanda Gómez',    N'001-0000105-5', N'829-555-0105', N'Calle Mella #19, Los Mina'),
    (N'Carlos Enrique Díaz',     N'001-0000106-6', N'809-555-0106', N'Calle El Sol #33, Pantoja'),
    (N'Rosa Elena Jiménez',      N'001-0000107-7', N'849-555-0107', N'Calle 27 de Febrero #5, Los Alcarrizos'),
    (N'Juan Carlos Núñez',       N'001-0000108-8', N'809-555-0108', N'Calle Las Flores #61, Engombe'),
    (N'Carmen Yolanda Reyes',    N'001-0000109-9', N'829-555-0109', N'Calle Duarte #90, Pedro Brand'),
    (N'Miguel Ángel Castillo',   N'001-0000110-0', N'809-555-0110', N'Calle Central #7, Palmarejo')
) AS v(Nombre, Cedula, Telefono, Direccion)
WHERE NOT EXISTS (SELECT 1 FROM Clientes c WHERE c.Cedula = v.Cedula);

SELECT 'Categorías' AS Tabla, COUNT(*) AS Total FROM Categorias
UNION ALL SELECT 'Productos', COUNT(*) FROM Productos
UNION ALL SELECT 'Clientes',  COUNT(*) FROM Clientes;
