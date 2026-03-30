USE SegurosDb
GO

INSERT INTO Coberturas (Nombre, MontoCobertura) VALUES
('Robo', 5000),
('Choque', 7000),
('Responsabilidad Civil', 10000),
('Daños a Terceros', 8000),
('Pérdida Total', 15000);


SELECT * FROM Coberturas

INSERT INTO Clientes (Nombre, Identificacion, Direccion, Telefono, Celular, Correo) VALUES
('Juan Pérez', '001-010101-0001A', 'Managua, Nicaragua', '2222-1111', '8888-1111', 'juan.perez@email.com'),

('María López', '002-020202-0002B', 'León, Nicaragua', '2222-2222', '8888-2222', 'maria.lopez@email.com'),

('Carlos Gómez', '003-030303-0003C', 'Masaya, Nicaragua', '2222-3333', '8888-3333', 'carlos.gomez@email.com'),

('Ana Martínez', '004-040404-0004D', 'Granada, Nicaragua', '2222-4444', '8888-4444', 'ana.martinez@email.com'),

('Luis Hernández', '005-050505-0005E', 'Chinandega, Nicaragua', '2222-5555', '8888-5555', 'luis.hernandez@email.com');

INSERT INTO Clientes (Nombre, Identificacion, Direccion, Telefono, Celular, Correo) VALUES
('Pedro Ruiz', '006-060606-0006F', NULL, NULL, '8888-6666', 'pedro@email.com');

select * from Clientes;