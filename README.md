# SPYC:I · Evo-Proyect

Sistema de caja, cocina, inventario y reportes para una cadena de comida rápida (C# WinForms .NET Framework 4.8 + SQL Server).

## Cómo ejecutarlo
1. En SQL Server Management Studio ejecutar, en orden, los scripts de la carpeta `database/` (01, 02, 03...).
2. En `App.config` usar `Server=.` (o `Server=.\SQLEXPRESS` si tu SQL Server es Express).
3. Abrir `RESTAURANTE.sln` en Visual Studio 2022 y presionar F5. Usuario `admin` / clave `admin123`.

## Ramas
`main`: versión estable · `dev`: integración · `feature/*`: una pantalla por integrante.
