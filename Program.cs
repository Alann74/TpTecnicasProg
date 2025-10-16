using System;
using tp_final;
namespace tp_final
{
    class ProgramaPrincipal
    {
        static void Main(string[] args)
        {
            List<Productos> FinalProductos = new List<Productos>
            {
                new ProductoFresco(new DateTime(2025, 12, 31), 1001, new DateTime(2024, 10, 01), "Argentina"),
                new ProductosRefrigerados(new DateTime(2024, 11, 05), 2002, new DateTime(2024, 10, 01), "Chile", 101, 4),
                new CongeladoAgua(new DateTime(2024, 11, 20), 3003, new DateTime(2024, 10, 01), "Brasil", 5, 2.5),
                new CongeladoAire(new DateTime(2024, 11, 10), 4004, new DateTime(2024, 10, 01), "Uruguay", 3, 1.2, 30, -18),
                new CongeladoNitrogeno(new DateTime(2024, 11, 15), 5005, new DateTime(2024, 10, 01), "Paraguay", -20, 45),
                new ProductoFresco(new DateTime(2026, 01, 15), 1006, new DateTime(2024, 09, 15), "España"),
                new ProductosRefrigerados(new DateTime(2024, 12, 01), 2007, new DateTime(2024, 09, 30), "México", 98, 5),
                new CongeladoAgua(new DateTime(2024, 12, 10), 3008, new DateTime(2024, 09, 25), "Colombia", 7, 3.0),
                new CongeladoAire(new DateTime(2024, 12, 20), 4009, new DateTime(2024, 09, 20), "Perú", 4, 1.5, 35, -16),
                new CongeladoNitrogeno(new DateTime(2024, 12, 25), 5010, new DateTime(2024, 09, 10), "Ecuador", -25, 60)
            };
            ProductosPorVencer.ProductosAVencer(FinalProductos);
            List<ProductoCongelados> productosCongelados = new List<ProductoCongelados>
            {
                new CongeladoAire(DateTime.Now.AddDays(30), 6, DateTime.Now.AddDays(-3), "Argentina", -18, 0.21, 5, -18),
                new CongeladoAgua(DateTime.Now.AddDays(30), 7, DateTime.Now.AddDays(-4), "Brasil", -20, 0.4),
                new CongeladoNitrogeno(DateTime.Now.AddDays(30), 8, DateTime.Now.AddDays(-1), "Chile", -22, 1200),
                new CongeladoAgua(DateTime.Now.AddDays(25), 9, DateTime.Now.AddDays(-2), "Bolivia", -15, 0.5),
                new CongeladoAire(DateTime.Now.AddDays(40), 10, DateTime.Now.AddDays(-5), "Venezuela", -19, 0.3, 10, -20),
                new CongeladoNitrogeno(DateTime.Now.AddDays(35), 11, DateTime.Now.AddDays(-6), "Uruguay", -23, 900),
                new CongeladoAgua(DateTime.Now.AddDays(28), 12, DateTime.Now.AddDays(-7), "Paraguay", -17, 0.6),
                new CongeladoAire(DateTime.Now.AddDays(33), 13, DateTime.Now.AddDays(-8), "Ecuador", -20, 0.25, 15, -19),
                new CongeladoNitrogeno(DateTime.Now.AddDays(29), 14, DateTime.Now.AddDays(-10), "Perú", -24, 850),
                new CongeladoAgua(DateTime.Now.AddDays(31), 15, DateTime.Now.AddDays(-9), "México", -18, 0.35)
            };
            double tiempoPromedio = CalculoTiempoCongelamiento.PromedioCongelamiento(productosCongelados);
            Console.WriteLine($"Tiempo promedio de congelamiento: {tiempoPromedio} minutos");
        }
        
    }
}