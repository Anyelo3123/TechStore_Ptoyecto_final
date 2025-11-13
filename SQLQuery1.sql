USE TechStoreDb;

INSERT INTO productos(Nombre, Marca, Categoria, Precio, Descripcion, ImagenUrl, FechaPublic)
values
('Latitude', 'Dell', 'Laptop', 25000, 'Intel Core I7 7ma gen @3.5ghz|8gb Ram DDR4|Pantalla 14pulg|disco 256gb', 'Latitude1.jpg', GETDATE()),
('Legion5', 'Lenovo', 'Laptop', 60000, 'Intel core I5 12gen @3.6ghz|Nvidia 3040 8gb|16gb Ram DDR4 2500 MHz|disco 500gb ssd 3600 mhz', 'Legion5(3).jpg', GETDATE());

Select*From productos;