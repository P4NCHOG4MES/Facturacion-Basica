using Inventario.Modelo;

namespace Inventario.Servicios;

/// <summary>Productos de ejemplo. Se cargan solo la primera vez, cuando todavía no existe Datos/productos.json.</summary>
public static class CatalogoInicial
{
    public static List<Producto> Crear()
    {
        Producto[] lista =
        [
            // Laptops
            P("Laptop Lenovo IdeaPad 5 15.6 pulg", "Ryzen 7, 16 GB RAM, SSD 512 GB", 689.00m, 12, "Laptops"),
            P("MacBook Air 13 pulg", "Chip Apple M, 16 GB RAM, SSD 512 GB", 1199.00m, 6, "Laptops"),
            P("Laptop HP Pavilion 14 pulg", "Core i5, 16 GB RAM, SSD 512 GB", 749.00m, 9, "Laptops"),
            P("Laptop ASUS TUF Gaming F15", "Core i7, RTX 4060, 16 GB RAM, SSD 1 TB", 1249.00m, 4, "Laptops"),
            P("Laptop Dell XPS 13", "Core Ultra 7, 16 GB RAM, SSD 512 GB", 1399.00m, 3, "Laptops"),

            // Smartphones
            P("Samsung Galaxy S24", "8 GB RAM, 256 GB, pantalla AMOLED 6.2 pulg", 799.00m, 15, "Smartphones"),
            P("iPhone 15", "128 GB, cámara de 48 MP", 799.00m, 10, "Smartphones"),
            P("Xiaomi Redmi Note 13 Pro", "8 GB RAM, 256 GB, cámara de 200 MP", 329.00m, 25, "Smartphones"),
            P("Motorola Moto G84", "8 GB RAM, 256 GB, pantalla pOLED 120 Hz", 249.00m, 18, "Smartphones"),
            P("Google Pixel 8a", "8 GB RAM, 128 GB, Android puro", 499.00m, 7, "Smartphones"),

            // Tablets
            P("iPad 10.ª generación", "64 GB, pantalla de 10.9 pulg, Wi-Fi", 449.00m, 9, "Tablets"),
            P("Samsung Galaxy Tab S9 FE", "6 GB RAM, 128 GB, S Pen incluido", 429.00m, 8, "Tablets"),
            P("Lenovo Tab M10", "4 GB RAM, 64 GB, pantalla de 10.1 pulg", 179.00m, 20, "Tablets"),

            // Monitores
            P("Monitor LG UltraGear 27 pulg", "QHD IPS, 165 Hz, 1 ms", 299.00m, 11, "Monitores"),
            P("Monitor Dell 24 pulg Full HD", "Panel IPS, 75 Hz, HDMI y VGA", 149.00m, 20, "Monitores"),
            P("Monitor Samsung Odyssey G5 32 pulg", "Curvo QHD, 144 Hz, FreeSync", 349.00m, 5, "Monitores"),
            P("Monitor ASUS ProArt 27 pulg 4K", "Calibrado de fábrica, 100% sRGB, USB-C", 479.00m, 3, "Monitores"),

            // Periféricos
            P("Teclado mecánico Logitech G413", "Switches táctiles, retroiluminado", 69.99m, 30, "Periféricos"),
            P("Mouse Logitech MX Master 3S", "Inalámbrico, 8000 DPI, silencioso", 99.99m, 14, "Periféricos"),
            P("Mouse inalámbrico Logitech M170", "Receptor USB, 1 año de batería", 14.99m, 60, "Periféricos"),
            P("Webcam Logitech C920 HD Pro", "Full HD 1080p con micrófono estéreo", 79.99m, 12, "Periféricos"),
            P("Teclado Redragon Kumara K552", "Mecánico compacto TKL, switches rojos", 44.99m, 22, "Periféricos"),

            // Almacenamiento
            P("SSD Samsung 980 NVMe 1 TB", "M.2 PCIe 3.0, lectura hasta 3500 MB/s", 89.99m, 25, "Almacenamiento"),
            P("SSD Kingston NV2 500 GB", "M.2 NVMe PCIe 4.0", 44.99m, 40, "Almacenamiento"),
            P("Disco duro externo WD Elements 2 TB", "USB 3.0, portátil", 74.99m, 16, "Almacenamiento"),
            P("Memoria USB SanDisk Ultra 128 GB", "USB 3.0, hasta 130 MB/s", 14.99m, 80, "Almacenamiento"),
            P("Tarjeta microSD SanDisk Extreme 256 GB", "A2, V30, ideal para cámaras y consolas", 32.99m, 35, "Almacenamiento"),

            // Componentes
            P("Procesador AMD Ryzen 5 5600", "6 núcleos, 12 hilos, 4.4 GHz, socket AM4", 129.99m, 9, "Componentes"),
            P("Tarjeta gráfica NVIDIA RTX 4060", "8 GB GDDR6, DLSS 3", 319.99m, 4, "Componentes"),
            P("Memoria RAM Corsair Vengeance 16 GB", "Kit 2x8 GB DDR4 3200 MHz", 49.99m, 28, "Componentes"),
            P("Fuente EVGA 650 W", "80 Plus Bronze, semimodular", 69.99m, 10, "Componentes"),
            P("Placa madre MSI B550M Pro", "Socket AM4, DDR4, micro-ATX", 119.99m, 0, "Componentes"),

            // Redes
            P("Router TP-Link Archer AX55", "Wi-Fi 6 AX3000, 4 antenas, doble banda", 89.99m, 17, "Redes"),
            P("Switch TP-Link 8 puertos Gigabit", "No administrable, carcasa metálica", 24.99m, 26, "Redes"),
            P("Repetidor Wi-Fi TP-Link RE305", "AC1200, doble banda", 39.99m, 2, "Redes"),
            P("Cable de red Cat6 de 5 m", "UTP, conectores RJ45 reforzados", 7.99m, 100, "Redes"),

            // Audio
            P("Audífonos Sony WH-1000XM5", "Cancelación de ruido, 30 h de batería", 349.99m, 6, "Audio"),
            P("AirPods Pro 2.ª generación", "Cancelación activa, estuche MagSafe", 249.00m, 8, "Audio"),
            P("Parlante JBL Flip 6", "Bluetooth, resistente al agua IP67", 129.95m, 13, "Audio"),
            P("Audífonos Logitech G335", "Gaming, ligeros, micrófono con brazo", 59.99m, 19, "Audio"),

            // Gaming
            P("Control Xbox Wireless", "Compatible con Xbox, PC y móviles", 59.99m, 20, "Gaming"),
            P("Control DualSense PS5", "Retroalimentación háptica", 69.99m, 15, "Gaming"),
            P("Nintendo Switch OLED", "Pantalla OLED de 7 pulg, 64 GB", 349.99m, 5, "Gaming"),
            P("Silla gamer Cougar Armor", "Reclinable, respaldo ergonómico", 189.99m, 3, "Gaming"),

            // Accesorios
            P("Cargador USB-C Anker 65 W", "Carga rápida GaN, 2 puertos", 39.99m, 32, "Accesorios"),
            P("Power bank Anker 20 000 mAh", "Carga rápida 22.5 W, 2 salidas", 49.99m, 21, "Accesorios"),
            P("Hub USB-C 7 en 1", "HDMI 4K, USB 3.0, lector SD y microSD", 34.99m, 27, "Accesorios"),
            P("Mochila para laptop 15.6 pulg", "Impermeable, puerto de carga USB", 29.99m, 24, "Accesorios"),
            P("Soporte para laptop de aluminio", "Plegable, ajustable en altura", 24.99m, 18, "Accesorios"),
            P("Cable HDMI 2.1 de 2 m", "8K a 60 Hz, 4K a 120 Hz", 12.99m, 50, "Accesorios"),
        ];

        // Ids consecutivos y fechas de ingreso escalonadas (los últimos son los más recientes).
        var ahora = DateTime.UtcNow;
        return lista
            .Select((p, i) => p with { Id = i + 1, FechaIngreso = ahora.AddDays(i - lista.Length) })
            .ToList();
    }

    private static Producto P(string nombre, string descripcion, decimal precio, int cantidad, string categoria) =>
        new() { Nombre = nombre, Descripcion = descripcion, Precio = precio, Cantidad = cantidad, Categoria = categoria };
}
