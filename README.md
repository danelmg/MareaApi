# MareaApi

Esta es la API de MAREA, un sistema para que un restaurante pequeño registre sus ventas, cobre en efectivo o con tarjeta y haga su corte de caja al final del día.

Fue elaborado por Danna Castillo y Dulce Martínez, como proyecto final de Programación Web.

La parte visual está en [marea-app](https://github.com/danelmg/marea-app).

La app publicada está en https://marea-app-ug.netlify.app y la API en https://marea-api.runasp.net/api/productos

## Qué usamos
- ASP.NET Core con .NET 10
- Entity Framework para crear las tablas con migraciones
- SQL Server Express
- Postman para probar los endpoints

## Cómo correrlo
1. Tener instalado SQL Server Express.
2. Abrir `MareaApi.slnx` en Visual Studio.
3. En la Consola del Administrador de paquetes poner `Update-Database` para que se cree la base.
4. Darle play. La API se abre en `https://localhost:7268`.

## Notas
- Los productos y usuarios no se borran de la base, solo se ponen como inactivos, porque si no se perderían las ventas donde aparecen.
- Las contraseñas se guardan con hash.
- Solo puede haber una caja abierta y no se puede cobrar si no hay caja abierta.
- Algo que tuvimos que pensar bien fue el corte de caja, porque lo que se cobra con tarjeta sí cuenta como venta pero no entra al cajón.
