-- =================================================================================================
-- Script: 02_seed_data_utm_market.sql
-- Description: Seeds the 'Producto' table with 250 high-rotation products for the Mexican market (2025).
-- Author: Gemini CLI
-- Date: 2026-02-19
-- =================================================================================================

-- Set recommended options for performance and error handling.
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Ensure the script operates within the context of the correct database.
USE UTMMRKT;
GO

BEGIN TRANSACTION;

BEGIN TRY
    -- To ensure idempotency, first delete existing data from the tables.
    -- We start from the details table to respect foreign key constraints.
    IF OBJECT_ID('dbo.DetalleVenta', 'U') IS NOT NULL
        DELETE FROM dbo.DetalleVenta;

    IF OBJECT_ID('dbo.Venta', 'U') IS NOT NULL
        DELETE FROM dbo.Venta;
    
    IF OBJECT_ID('dbo.Producto', 'U') IS NOT NULL
        DELETE FROM dbo.Producto;

    -- Reseed the identity column to start from 1 again.
    DBCC CHECKIDENT ('dbo.Producto', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Venta', RESEED, 0);
    DBCC CHECKIDENT ('dbo.DetalleVenta', RESEED, 0);


    -- Enable IDENTITY_INSERT to allow explicit insertion of primary key values.
    SET IDENTITY_INSERT dbo.Producto ON;

    -- Begin seeding data...
-- Batch 1: Refreshments (1-50)
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
(1, N'Coca-Cola Original 600ml', '7501055300017', N'Coca-Cola', 17.50, 150),
(2, N'Pepsi 600ml', '7501031311309', N'Pepsi', 16.00, 120),
(3, N'Jarritos Mandarina 600ml', '7501031310401', N'Jarritos', 14.00, 100),
(4, N'Manzanita Sol 600ml', '7501031311330', N'Manzanita Sol', 15.50, 90),
(5, N'Sangría Señorial 600ml', '7501031310104', N'Sangría Señorial', 16.50, 80),
(6, N'Peñafiel Agua Mineral 600ml', '7501073840013', N'Peñafiel', 12.00, 200),
(7, N'Ciel Agua Purificada 1L', '7501055310016', N'Ciel', 11.00, 300),
(8, N'Bonafont Agua Purificada 1L', '7501055310115', N'Bonafont', 10.50, 280),
(9, N'Del Valle Néctar Mango 1L', '7501055331011', N'Del Valle', 25.00, 70),
(10, N'Jumex Néctar Manzana 1L', '7501013100010', N'Jumex', 24.50, 75),
(11, N'Gatorade Naranja 500ml', '7501022000015', N'Gatorade', 22.00, 110),
(12, N'Powerade Moras 500ml', '7501055360016', N'Powerade', 21.50, 105),
(13, N'Fuze Tea Té Negro Limón 600ml', '7501055350017', N'Fuze Tea', 18.00, 85),
(14, N'Lipton Té Verde Cítricos 600ml', '7501031350018', N'Lipton', 17.50, 80),
(15, N'Coca-Cola Sin Azúcar 600ml', '7501055300031', N'Coca-Cola', 17.50, 100),
(16, N'Sprite 600ml', '7501055300024', N'Sprite', 16.00, 115),
(17, N'Fanta Naranja 600ml', '7501055300048', N'Fanta', 16.00, 110),
(18, N'Red Bull Energy Drink 250ml', '9002490206132', N'Red Bull', 45.00, 50),
(19, N'Monster Energy 473ml', '070847022135', N'Monster', 42.00, 55),
(20, N'Electrolit Suero Coco 625ml', '7501037993356', N'Electrolit', 28.00, 90),
(21, N'Boing! Guayaba 500ml', '7501020520015', N'Boing!', 13.00, 120),
(22, N'Topo Chico Agua Mineral 355ml', '7501055311013', N'Topo Chico', 15.00, 95),
(23, N'Clamato Preparado 946ml', '7501002210016', N'Clamato', 40.00, 60),
(24, N'Dr Pepper 600ml', '7503007621017', N'Dr Pepper', 17.00, 70),
(25, N'Canada Dry Ginger Ale 355ml', '7501073830014', N'Canada Dry', 14.50, 75),
(26, N'Pascual Boing! Mango 500ml', '7501020520039', N'Boing!', 13.00, 115),
(27, N'Lulú Refresco Frambuesa 355ml', '7501031310500', N'Lulú', 11.00, 80),
(28, N'Yoli Refresco Limón 600ml', '7501055300185', N'Yoli', 15.00, 90),
(29, N'Ameyal Refresco Piña 2L', '7501055320015', N'Ameyal', 28.00, 60),
(30, N'Mundet Sidra Manzana 600ml', '7501055300116', N'Mundet', 16.50, 95),
(31, N'Delaware Punch 600ml', '7501055300109', N'Delaware Punch', 15.50, 85),
(32, N'Ades Soya Original 946ml', '7501055341010', N'Ades', 27.00, 65),
(33, N'Joya Refresco Ponche de Frutas 600ml', '7501055320039', N'Joya', 15.00, 70),
(34, N'Jarritos Toronja 600ml', '7501031310432', N'Jarritos', 14.00, 90),
(35, N'Squirt Refresco Toronja 600ml', '7501031311507', N'Squirt', 16.00, 100),
(36, N'Del Valle Frut Naranja 600ml', '7501055331035', N'Del Valle', 14.00, 110),
(37, N'Jumex Fresh Cítrico 600ml', '7501013130017', N'Jumex', 13.50, 105),
(38, N'Be-Light Agua Jamaica 1.5L', '7501031311705', N'Be-Light', 19.00, 70),
(39, N'Vitamin Water Power-C 500ml', '7501055360030', N'Vitamin Water', 25.00, 60),
(40, N'Epura Agua Purificada 1L', '7501031311200', N'Epura', 10.00, 250),
(41, N'Coca-Cola Cherry 355ml', '7501055300598', N'Coca-Cola', 18.00, 50),
(42, N'Mirinda Naranja 600ml', '7501031311316', N'Mirinda', 15.00, 90),
(43, N'Kas Refresco Limón 355ml', '7501031311408', N'Kas', 14.00, 70),
(44, N'7 Up 600ml', '7501031311323', N'7 Up', 16.00, 100),
(45, N'Del Valle Pulpy Naranja 400ml', '7501055331059', N'Del Valle', 15.00, 80),
(46, N'Salutaris Agua con Gas 1.5L', '7501073840037', N'Salutaris', 17.00, 75),
(47, N'Fresca Toronja 600ml', '7501055300079', N'Fresca', 15.50, 95),
(48, N'Arizona Té Verde Ginseng y Miel 680ml', '085072000216', N'Arizona', 26.00, 65),
(49, N'Santa Clara Leche Deslactosada 1L', '7501055900018', N'Santa Clara', 29.00, 80),
(50, N'Lala Leche Entera 1L', '7501020900019', N'Lala', 28.00, 85);
-- Batch 2: Botanas (51-100)
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
(51, N'Sabritas Original 45g', '7501011100019', N'Sabritas', 15.00, 200),
(52, N'Doritos Nacho 58g', '7501011113019', N'Doritos', 16.50, 180),
(53, N'Cheetos Torciditos 52g', '7501011119011', N'Cheetos', 14.00, 220),
(54, N'Ruffles Queso 48g', '7501011107018', N'Ruffles', 15.50, 190),
(55, N'Takis Fuego 62g', '7501000659439', N'Takis', 16.00, 250),
(56, N'Churrumais 68g', '7501011110018', N'Churrumais', 13.00, 210),
(57, N'Rancheritos 58g', '7501011112012', N'Rancheritos', 14.50, 230),
(58, N'Tostitos Salsa Verde 65g', '7501011130016', N'Tostitos', 15.00, 170),
(59, N'Cacahuates Japoneses Nishikawa 100g', '7501044400018', N'Nishikawa', 18.00, 150),
(60, N'Chips Jalapeño 48g', '7501011108015', N'Chips', 15.50, 180),
(61, N'Fritos Sal y Limón 57g', '7501011114016', N'Fritos', 13.50, 190),
(62, N'Popkaramel Palomitas 80g', '7501011135011', N'Popkaramel', 20.00, 100),
(63, N'Chips Fuego 48g', '7501011108039', N'Chips', 15.50, 170),
(64, N'Hot Nuts 100g', '7501044400117', N'Hot Nuts', 22.00, 130),
(65, N'Crackets 135g', '7501004700014', N'Crackets', 19.00, 110),
(66, N'Emperador Chocolate 115g', '7501004700113', N'Emperador', 17.00, 140),
(67, N'Galletas Marías 170g', '7501004700212', N'Gamesa', 14.00, 160),
(68, N'Chokis 95g', '7501004700311', N'Chokis', 18.00, 130),
(69, N'Arcoiris 85g', '7501004700410', N'Arcoiris', 16.00, 120),
(70, N'Pinguinos 80g', '7501030400015', N'Marinela', 22.00, 100),
(71, N'Gansito 50g', '7501030400039', N'Marinela', 18.00, 150),
(72, N'Submarinos Fresa 90g', '7501030400022', N'Marinela', 20.00, 110),
(73, N'Mamut 40g', '7501004700519', N'Gamesa', 12.00, 180),
(74, N'Barritas Fresa 75g', '7501030400114', N'Marinela', 15.00, 160),
(75, N'Chips Adobadas 48g', '7501011108022', N'Chips', 15.50, 175),
(76, N'Sabritones 70g', '7501011111015', N'Sabritones', 14.00, 200),
(77, N'Cheetos Poffs 45g', '7501011119028', N'Cheetos', 14.50, 190),
(78, N'Bokados Trocitos 50g', '7501049500010', N'Bokados', 12.00, 150),
(79, N'Totis Donitas Sal y Limón 110g', '7501049500119', N'Totis', 13.00, 220),
(80, N'Kkwates Salados 100g', '7501044400025', N'Mafer', 17.00, 140),
(81, N'Sunbites Multigrano 45g', '7501011136018', N'Sunbites', 18.00, 120),
(82, N'Doritos Flamin Hot 58g', '7501011113033', N'Doritos', 17.00, 170),
(83, N'Chicharrones de Cerdo Sabritas 115g', '7501011100033', N'Sabritas', 35.00, 80),
(84, N'Papas Locas 60g', '7501011140013', N'Papas Locas', 16.00, 160),
(85, N'Quezas botaneras 170g', '7501011130030', N'Tostitos', 25.00, 100),
(86, N'Takis Blue Heat 62g', '7501000659453', N'Takis', 16.50, 240),
(87, N'Habaneras Galletas 110g', '7501004700618', N'Gamesa', 14.00, 130),
(88, N'Saladitas 142g', '7501004700717', N'Gamesa', 15.00, 150),
(89, N'Cheetos Bolitas 40g', '7501011119035', N'Cheetos', 14.00, 190),
(90, N'Fritos Chorizo y Chipotle 57g', '7501011114030', N'Fritos', 14.00, 180),
(91, N'Runners 50g', '7501011115013', N'Runners', 13.00, 170),
(92, N'Mafer Cacahuate Tostado sin Sal 180g', '7501044400247', N'Mafer', 30.00, 90),
(93, N'Act II Palomitas Mantequilla 90g', '7501021200010', N'Act II', 12.00, 120),
(94, N'Valentina Papas Fritas 60g', '7501053300019', N'Valentina', 16.00, 150),
(95, N'B Barcel Papas Caseras 170g', '7501000659019', N'Barcel', 30.00, 100),
(96, N'Crujitos 55g', '7501011116010', N'Crujitos', 13.50, 180),
(97, N'Churritos de Nopal 80g', '7503007500015', N'Susalia', 25.00, 90),
(98, N'Pistaches Wonderful Salados 100g', '070847024003', N'Wonderful', 55.00, 70),
(99, N'Doritos Dinamita 65g', '7501011113057', N'Doritos', 17.50, 160),
(100, N'Semillas de Girasol David 50g', '026200010023', N'David', 15.00, 110);
-- Batch 3: L�cteos y Panader�a (101-150)
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
(101, N'Alpura Leche Clásica 1L', '7501055900030', N'Alpura', 27.50, 90),
(102, N'Lala Yoghurt Fresa 125g', '7501020910018', N'Lala', 9.00, 150),
(103, N'Danone Yoghurt Natural 1kg', '7501032398516', N'Danone', 45.00, 70),
(104, N'Yakult 5 pack', '7501029900019', N'Yakult', 35.00, 100),
(105, N'Activia Yoghurt Ciruela Pasa 125g', '7501032398615', N'Activia', 10.00, 140),
(106, N'Pan Blanco Bimbo Grande 680g', '7501000111210', N'Bimbo', 48.00, 80),
(107, N'Pan Integral Bimbo Grande 680g', '7501000111319', N'Bimbo', 52.00, 70),
(108, N'Medias Noches Bimbo 8 pzas', '7501000111517', N'Bimbo', 38.00, 90),
(109, N'Wonder Pan Blanco 567g', '7501033310010', N'Wonder', 45.00, 75),
(110, N'Tía Rosa Tortillinas 12 pzas', '7501033310119', N'Tía Rosa', 25.00, 110),
(111, N'Philadelphia Queso Crema 180g', '7501002260011', N'Philadelphia', 38.00, 85),
(112, N'Fud Pechuga de Pavo 250g', '7501040000018', N'Fud', 55.00, 60),
(113, N'Lala Mantequilla sin Sal 90g', '7501020920017', N'Lala', 22.00, 100),
(114, N'Noche Buena Leche Evaporada 360g', '7501058610019', N'Nestlé', 20.00, 90),
(115, N'La Lechera Leche Condensada 387g', '7501058610033', N'Nestlé', 28.00, 120),
(116, N'Media Crema Nestlé 225g', '7501058610057', N'Nestlé', 18.00, 130),
(117, N'Danonino Yoghurt Fresa 42g', '7501032398011', N'Danonino', 7.00, 200),
(118, N'Chamito Yoghurt Fresa 100g', '7501058610071', N'Nestlé', 8.00, 180),
(119, N'Bimbo Tostado Clásico 140g', '7501000111616', N'Bimbo', 30.00, 80),
(120, N'Oroweat Pan Multigrano 680g', '7501000111418', N'Oroweat', 65.00, 50),
(121, N'Lala Crema Ácida 200ml', '7501020930016', N'Lala', 15.00, 110),
(122, N'Alpura Crema 200ml', '7501055900054', N'Alpura', 16.00, 100),
(123, N'Lyncott Queso Cottage 250g', '7501021400017', N'Lyncott', 35.00, 70),
(124, N'Donitas Bimbo Espolvoreadas 105g', '7501000111715', N'Bimbo', 20.00, 130),
(125, N'Mantecadas Vainilla Bimbo 125g', '7501000111814', N'Bimbo', 22.00, 120),
(126, N'Pan Dulce concha Vainilla (pieza)', '7503000210019', N'Local', 8.00, 150),
(127, N'Pan Dulce concha Chocolate (pieza)', '7503000210026', N'Local', 8.00, 150),
(128, N'Bolillo (pieza)', '7503000210033', N'Local', 2.50, 400),
(129, N'Telera (pieza)', '7503000210040', N'Local', 2.50, 350),
(130, N'Rebanadas Bimbo 90g', '7501000111913', N'Bimbo', 18.00, 100),
(131, N'Lala Leche Deslactosada 1L', '7501020900026', N'Lala', 29.50, 80),
(132, N'Santa Clara Helado Vainilla 1L', '7501055900032', N'Santa Clara', 120.00, 40),
(133, N'Häagen-Dazs Helado Fresa 473ml', '7501001234567', N'Häagen-Dazs', 150.00, 30),
(134, N'Bimbo Roles de Canela 135g', '7501000112019', N'Bimbo', 25.00, 90),
(135, N'Yoplait Yoghurt Griego Natural 145g', '7501040000032', N'Yoplait', 20.00, 100),
(136, N'Chobani Yoghurt Griego Fresa 150g', '089470001018', N'Chobani', 35.00, 60),
(137, N'Bimbo Pan Molido Clásico 210g', '7501000112118', N'Bimbo', 28.00, 80),
(138, N'El Globo Pan de Muerto (temporada)', '7503000210057', N'El Globo', 45.00, 50),
(139, N'Rosca de Reyes (temporada)', '7503000210064', N'Local', 350.00, 20),
(140, N'Fud Queso de Puerco 250g', '7501040000056', N'Fud', 40.00, 60),
(141, N'Zwan Salchicha de Pavo 500g', '7501040000070', N'Zwan', 65.00, 70),
(142, N'Lala Queso Manchego Rebanado 144g', '7501020940015', N'Lala', 42.00, 80),
(143, N'Alpura Queso Oaxaca 400g', '7501055300055', N'Alpura', 70.00, 50),
(144, N'Caperucita Queso Panela 400g', '7501040000094', N'Caperucita', 68.00, 55),
(145, N'Milpa Real Tostadas Onduladas 200g', '7501033310218', N'Milpa Real', 22.00, 90),
(146, N'Sanissimo Salmas 126g', '7501033310232', N'Sanissimo', 30.00, 100),
(147, N'Danette Postre Flan Vainilla 100g', '7501032398110', N'Danette', 12.00, 120),
(148, N'Gelatina Pronto Fresa 84g', '7501003000015', N'Pronto', 15.00, 110),
(149, N'Gari Gelatina Mosaico 120g', '7501003000039', N'Gari', 18.00, 100),
(150, N'Bimbo Panquesitos con Gotas de Chocolate 140g', '7501000112217', N'Bimbo', 24.00, 95);
-- Batch 4: Abarrotes e Higiene (151-200)
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
(151, N'La Costeña Frijoles Refritos Negros 440g', '7501017000010', N'La Costeña', 18.00, 120),
(152, N'Herdez Salsa Casera 210g', '7501003100012', N'Herdez', 15.00, 130),
(153, N'Knorr Caldo de Pollo 8 cubos', '7501006100011', N'Knorr', 25.00, 100),
(154, N'Dolores Atún en Aceite 140g', '7501045400016', N'Dolores', 22.00, 150),
(155, N'La Moderna Sopa de Fideo No. 0 200g', '7501014100010', N'La Moderna', 7.00, 200),
(156, N'Arroz Verde Valle Super Extra 1kg', '7501052400018', N'Verde Valle', 35.00, 80),
(157, N'Azúcar Zulka Morena 1kg', '7501037800013', N'Zulka', 38.00, 90),
(158, N'Sal La Fina Yodatada 1kg', '7501013700010', N'La Fina', 15.00, 110),
(159, N'Aceite 1-2-3 Vegetal 1L', '7501026400017', N'1-2-3', 48.00, 70),
(160, N'McCormick Mayonesa con Limón 190g', '7501002400018', N'McCormick', 28.00, 100),
(161, N'Colgate Pasta Dental Triple Acción 75ml', '7501095000019', N'Colgate', 30.00, 90),
(162, N'Palmolive Jabón de Tocador Neutro Balance 150g', '7501095000033', N'Palmolive', 18.00, 120),
(163, N'Caprice Shampoo Ceramidas 760ml', '7501095000057', N'Caprice', 55.00, 60),
(164, N'Rexona Desodorante Aerosol Active 90g', '7501051000013', N'Rexona', 45.00, 80),
(165, N'Pétalo Papel Higiénico 4 rollos', '7501046900019', N'Pétalo', 32.00, 100),
(166, N'Fabuloso Limpiador Lavanda 1L', '7501025400013', N'Fabuloso', 25.00, 90),
(167, N'Cloralex Blanqueador 950ml', '7501025400037', N'Cloralex', 20.00, 110),
(168, N'Ariel Detergente en Polvo 1kg', '7501001200012', N'Ariel', 60.00, 50),
(169, N'Suavitel Suavizante de Telas Acqua 850ml', '7501025400051', N'Suavitel', 35.00, 70),
(170, N'Salvo Limón Lavatrastes 750ml', '7501001200036', N'Salvo', 40.00, 80),
(171, N'Nescafé Clásico 42g', '7501058600010', N'Nescafé', 30.00, 100),
(172, N'Café Legal Soluble 50g', '7501052100015', N'Legal', 28.00, 90),
(173, N'Maizena Fécula de Maíz Sabor Vainilla 47g', '7501006100035', N'Maizena', 10.00, 150),
(174, N'Herdez Puré de Tomate 210g', '7501003100036', N'Herdez', 8.00, 140),
(175, N'Isadora Frijoles Charros 430g', '7501017000034', N'Isadora', 25.00, 110),
(176, N'Tostadas Charras 300g', '7501033310256', N'Charras', 28.00, 80),
(177, N'Valentina Salsa Picante 370ml', '7501053300033', N'Valentina', 18.00, 180),
(178, N'Clemente Jacques Chiles Jalapeños 220g', '7501052100039', N'Clemente Jacques', 20.00, 100),
(179, N'La Sierra Frijoles Bayos Refritos 440g', '7501017000058', N'La Sierra', 17.00, 110),
(180, N'Maruchan Sopa Instantánea Pollo 64g', '7501017000072', N'Maruchan', 14.00, 250),
(181, N'Zote Jabón de Lavandería Rosa 400g', '7501025400075', N'Zote', 22.00, 130),
(182, N'Roma Detergente en Polvo 1kg', '7501025400099', N'Roma', 45.00, 60),
(183, N'Escudo Jabón Antibacterial 110g', '7501001200050', N'Escudo', 20.00, 110),
(184, N'Saba Toallas Femeninas Nocturna 8 pzas', '7501019000018', N'Saba', 40.00, 70),
(185, N'Kotex Tampones Regular 10 pzas', '7501019000032', N'Kotex', 50.00, 60),
(186, N'Gillette Rastrillo Prestobarba3 2 pzas', '7501001200074', N'Gillette', 65.00, 50),
(187, N'Nivea Crema Corporal Milk Nutritiva 250ml', '4005808800012', N'Nivea', 58.00, 70),
(188, N'Huggies Pañales Ultraconfort Etapa 4 40 pzas', '7501019000056', N'Huggies', 180.00, 30),
(189, N'KleenBebé Suavelastic Max Etapa 4 40 pzas', '7501046900033', N'KleenBeb�', 170.00, 35),
(190, N'Vanish Quitamanchas en Polvo 450g', '7501051000037', N'Vanish', 75.00, 40),
(191, N'Lysol Desinfectante Aerosol 400ml', '7501051000051', N'Lysol', 85.00, 45),
(192, N'Raid Mata Insectos Casa y Jardín 400ml', '7501051000075', N'Raid', 65.00, 55),
(193, N'Pedigree Alimento para Perro Adulto 2kg', '7501001200098', N'Pedigree', 150.00, 30),
(194, N'Whiskas Alimento para Gato Adulto 1.5kg', '7501001200111', N'Whiskas', 130.00, 35),
(195, N'Duracell Pilas AA 4 pzas', '041333000015', N'Duracell', 80.00, 60),
(196, N'Energizer Pilas AAA 4 pzas', '039800000018', N'Energizer', 75.00, 65),
(197, N'Encendedor BIC Clásico', '070330000017', N'BIC', 20.00, 150),
(198, N'Cinta Adhesiva Scotch 18mm x 33m', '021200000016', N'Scotch', 35.00, 80),
(199, N'Pritt Lápiz Adhesivo 22g', '7501051000099', N'Pritt', 25.00, 100),
(200, N'Aspirina Analgésico 500mg 40 tabletas', '7501009000014', N'Aspirina', 50.00, 70);
-- Batch 5: Mixed Categories (201-250)
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
(201, N'Peñafiel Adas Fresa 600ml', '7501073840051', N'Peñafiel', 14.00, 90),
(202, N'Jarritos Piña 600ml', '7501031310418', N'Jarritos', 14.00, 95),
(203, N'Sidral Mundet Manzana Verde 600ml', '7501055300123', N'Mundet', 16.50, 85),
(204, N'Aga Refresco Toronja 600ml', '7501031310609', N'Aga', 13.00, 100),
(205, N'Zing Refresco Manzana 600ml', '7501031310708', N'Zing', 12.00, 110),
(206, N'Electrolit Suero Uva 625ml', '7501037993363', N'Electrolit', 28.00, 95),
(207, N'Suerox Suero Manzana 630ml', '7501037993387', N'Suerox', 27.00, 80),
(208, N'Red-Cola 600ml', '7501031310807', N'Red-Cola', 15.00, 120),
(209, N'Big Cola 600ml', '7501031310906', N'Big Cola', 12.00, 140),
(210, N'Del Frut Frutas Cítricas 1L', '7501055331073', N'Del Frut', 24.00, 70),
(211, N'Sonrics Maguito 20g', '7501004700816', N'Sonrics', 8.00, 200),
(212, N'Duvalin Avellana-Vainilla 15g', '7501004700915', N'Duvalin', 6.00, 300),
(213, N'Bocadin 12g', '7501004701011', N'Bocadin', 5.00, 350),
(214, N'Carlos V Chocolate en Barra 20g', '7501058600034', N'Nestlé', 12.00, 180),
(215, N'Paleta Payaso 45g', '7501004701110', N'Ricolino', 15.00, 150),
(216, N'Bubulubu 35g', '7501004701219', N'Ricolino', 10.00, 250),
(217, N'Kranky 50g', '7501004701318', N'Ricolino', 13.00, 190),
(218, N'Panditas Clásicos 50g', '7501004701417', N'Ricolino', 14.00, 220),
(219, N'Lucas Muecas Mango 24g', '7501004701516', N'Lucas', 10.00, 280),
(220, N'Pelon Pelo Rico 30g', '7501004701615', N'Lucas', 12.00, 260),
(221, N'Pulparindo 14g', '7501004701714', N'De la Rosa', 4.00, 400),
(222, N'Mazapán de la Rosa 28g', '7501004701813', N'De la Rosa', 5.00, 500),
(223, N'Canels Gomas de Mascar 4 pastillas', '7501004701912', N'Canels', 3.00, 600),
(224, N'Trident Menta 12 láminas', '7501004702018', N'Trident', 15.00, 200),
(225, N'Clorets Goma de Mascar', '7501004702117', N'Clorets', 16.00, 190),
(226, N'Cajeta Coronado Quemada 330g', '7501004702216', N'Coronado', 45.00, 80),
(227, N'Nutella 350g', '8000500008272', N'Ferrero', 85.00, 50),
(228, N'Tums Antiácido Frutas 75 tabletas', '7501009000038', N'Tums', 90.00, 60),
(229, N'Pepto-Bismol Plus 236ml', '7501009000052', N'Pepto-Bismol', 120.00, 40),
(230, N'Alka-Seltzer 10 tabletas efervescentes', '7501009000076', N'Alka-Seltzer', 60.00, 70),
(231, N'Tabcin Active 12 cápsulas', '7501009000090', N'Tabcin', 75.00, 60),
(232, N'Next Gripa y Tos 10 tabletas', '7501009000113', N'Next', 80.00, 50),
(233, N'Vick VapoRub 50g', '7501009000137', N'Vick', 70.00, 80),
(234, N'Curitas Bandas Adhesivas 20 pzas', '4005800000019', N'Curitas', 30.00, 100),
(235, N'Agua Oxigenada 120ml', '7501009000151', N'Generico', 20.00, 120),
(236, N'Alcohol Desnaturalizado 250ml', '7501009000175', N'Generico', 25.00, 110),
(237, N'Algodón 50g', '7501009000199', N'Generico', 18.00, 130),
(238, N'Cotonetes 100 pzas', '7501009000212', N'Generico', 22.00, 100),
(239, N'Gel Antibacterial 60ml', '7501009000236', N'Generico', 15.00, 200),
(240, N'Cubrebocas Desechable 10 pzas', '7501009000250', N'Generico', 25.00, 150),
(241, N'Veladora Vaso', '7501009000274', N'Generico', 30.00, 80),
(242, N'Cerillos La Central', '7501009000298', N'La Central', 5.00, 300),
(243, N'Sopa Nissin Fideos Pollo', '7501017000096', N'Nissin', 15.00, 240),
(244, N'Salsa Botanera Castillo 370ml', '7501053300057', N'Castillo', 17.00, 170),
(245, N'Totopos de Maíz 500g', '7503000210071', N'Local', 30.00, 90),
(246, N'Crema de Cacahuate Aladino 340g', '7501044400032', N'Aladino', 60.00, 70),
(247, N'Mermelada de Fresa McCormick 270g', '7501002400032', N'McCormick', 35.00, 80),
(248, N'Velas de Cumpleaños (paquete)', '7501009000311', N'Generico', 20.00, 100),
(249, N'Vasos Desechables 100 pzas', '7501009000335', N'Generico', 40.00, 80),
(250, N'Platos Desechables 50 pzas', '7501009000359', N'Generico', 35.00, 90);

    -- Disable IDENTITY_INSERT after seeding.
    SET IDENTITY_INSERT dbo.Producto OFF;

    -- Reseed the identity to ensure the next automatic entry starts from 251.
    DBCC CHECKIDENT ('dbo.Producto', RESEED, 250);

    COMMIT TRANSACTION;

    PRINT 'Transaction committed successfully. 250 products have been seeded into dbo.Producto.';

END TRY
BEGIN CATCH
    -- If any error occurs, rollback the entire transaction.
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    -- Re-throw the error to notify the user.
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
    DECLARE @ErrorState INT = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

    PRINT 'An error occurred. Transaction was rolled back.';
END CATCH
GO

SET NOCOUNT OFF;
SET XACT_ABORT OFF;
GO
