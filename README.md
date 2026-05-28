# FarmaciaWeb

Sistema web para gestión de una farmacia desarrollado con ASP.NET Core y MySQL.

## Desarrollado por
Carlos Aguayo

## Tecnologías usadas
- ASP.NET Core MVC (C#)
- Entity Framework Core
- MySQL con Pomelo
- Bootstrap 5
- CSS personalizado
- GitHub para control de versiones

## Funcionalidades
- Login con tipo de cliente (Adulto Mayor / Público General)
- Descuento del 15% para adultos mayores
- Catálogo público de medicamentos
- CRUD completo de medicamentos (solo admin)
- Resumen de compra tipo boleta
- Página de contacto

## Credenciales
- **Admin:** cualquier nombre + contraseña `admin123`
- **Usuario:** cualquier nombre sin contraseña

## Base de datos
La tabla de medicamentos incluye: Id, Nombre, Descripción, Precio, Stock, Fecha de Vencimiento, Laboratorio y Categoría.

## Cómo ejecutar
1. Tener MySQL corriendo en el puerto 3307
2. Configurar la conexión en `appsettings.json`
3. Ejecutar `Update-Database` en la consola de NuGet
4. Correr el proyecto con F5
