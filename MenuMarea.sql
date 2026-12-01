-- carta del restaurante norma para el sistema marea
-- pozole y refresco vidrio no van porque ya estan en la base
-- los que dicen "revisar precio" no se leian bien en la foto

INSERT INTO Productos (Nombre, Categoria, Precio, Disponible, Activo) VALUES
-- tierra
(N'Chilaquiles con huevo', N'Tierra', 115, 1, 1),
(N'Carne asada (arroz y frijoles)', N'Tierra', 145, 1, 1),
(N'Pechuga a la plancha', N'Tierra', 130, 1, 1),
(N'Milanesa (pollo o res)', N'Tierra', 145, 1, 1),
(N'Guisados (arroz y frijoles)', N'Tierra', 125, 1, 1), 
(N'Enchiladas (rojas o verdes)', N'Tierra', 130, 1, 1),
(N'Flautas', N'Tierra', 125, 1, 1),
(N'Burritos', N'Tierra', 130, 1, 1),
(N'Tacos', N'Tierra', 30, 1, 1),
(N'Quesadillas (maíz o harina)', N'Tierra', 37, 1, 1),
(N'Tortas', N'Tierra', 80, 1, 1),
(N'Orden de papas a la francesa', N'Tierra', 75, 1, 1),
(N'Mega quesadilla', N'Tierra', 50, 1, 1),
-- mar
(N'Ceviche orden', N'Mar', 115, 1, 1),
(N'Tostada de camarón', N'Mar', 85, 1, 1),
(N'Tostada de pulpo', N'Mar', 95, 1, 1), 
(N'Tostada de ceviche', N'Mar', 65, 1, 1),
(N'Aguachile', N'Mar', 185, 1, 1),
(N'Pescado frito (arroz y ensalada)', N'Mar', 185, 1, 1),
(N'Sopa de mariscos', N'Mar', 195, 1, 1),
(N'Caldo de camarón', N'Mar', 175, 1, 1), 
(N'Filete empanizado', N'Mar', 170, 1, 1),
(N'Camarones empanizados', N'Mar', 185, 1, 1),
(N'Camarones a la diabla', N'Mar', 185, 1, 1),
-- cocteles
(N'Coctel mediano', N'Cocteles', 145, 1, 1),
(N'Coctel grande', N'Cocteles', 185, 1, 1),
-- menudo
(N'Menudo chico', N'Menudo', 105, 1, 1),
(N'Menudo mediano', N'Menudo', 125, 1, 1),
(N'Menudo grande', N'Menudo', 135, 1, 1),
(N'Menudo para llevar', N'Menudo', 135, 1, 1),
-- combos
(N'Combo chilaquiles + café, agua o atole', N'Combos', 145, 1, 1), 
(N'Combo carne asada + Spray o Fresca vidrio', N'Combos', 170, 1, 1),
(N'Combo enchiladas + agua', N'Combos', 160, 1, 1),
(N'Combo tostadas de ceviche + agua', N'Combos', 80, 1, 1),
(N'Combo filete empanizado + agua', N'Combos', 190, 1, 1),
(N'Combo pescado frito + agua', N'Combos', 205, 1, 1),
-- postres
(N'Coctel de frutas', N'Postres', 75, 1, 1),
(N'Nieve napolitano', N'Postres', 60, 1, 1),
(N'Orden de hotcakes', N'Postres', 105, 1, 1),
(N'Malteada (fresa o chocolate)', N'Postres', 70, 1, 1),
(N'Hamburguesa con papas', N'Postres', 100, 1, 1),
-- bebidas
(N'Michelada', N'Bebidas', 100, 1, 1),
(N'Michelada para llevar', N'Bebidas', 80, 1, 1),
(N'Corona Light', N'Bebidas', 50, 1, 1),
(N'Modelo Especial', N'Bebidas', 50, 1, 1),
(N'Media Corona', N'Bebidas', 50, 1, 1),
(N'Media Victoria', N'Bebidas', 50, 1, 1),
(N'Mega Corona', N'Bebidas', 90, 1, 1),
(N'Mega Victoria', N'Bebidas', 90, 1, 1),
(N'Victoria lata', N'Bebidas', 50, 1, 1),
(N'Cubeta de cerveza 6 pzs con botana', N'Bebidas', 275, 1, 1),
(N'Café, atole o té', N'Bebidas', 40, 1, 1),
(N'Refresco taparrosca', N'Bebidas', 40, 1, 1);