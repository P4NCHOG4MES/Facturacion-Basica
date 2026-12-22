# Facturación Básica

Sistema web y API REST desarrollados en **C# (.NET)** con interfaz estática (`wwwroot/index.html`) para la gestión de catálogo de productos y facturación básica utilizando persistencia local en archivo JSON (`Datos/productos.json`).

## Estructura del proyecto

```text
Facturacion Basica/
├── Facturacion.slnx
└── Facturacion/
    ├── Program.cs                        # Configuración de la aplicación web
    ├── Datos/productos.json              # Almacenamiento local de productos
    ├── Endpoints/ProductosEndpoints.cs   # Endpoints REST de productos
    ├── Modelo/Producto.cs                # Modelo de datos
    ├── Servicios/
    │   ├── CatalogoInicial.cs            # Carga inicial del catálogo
    │   └── ProductoRepositorio.cs        # Lógica de persistencia
    └── wwwroot/index.html                # Interfaz web
