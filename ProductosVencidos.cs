using System;
using tp_final;
namespace tp_final
{
    class ProductosPorVencer
    {
        public static void ProductosAVencer(List<Productos> productos)
        {
            DateTime FechaActual = DateTime.Now;
            List<Productos> Vencen = new List<Productos>();
            foreach(var producto in productos)
            {
                if((producto.Fecha_Caducidad - FechaActual).TotalDays <= 30)
                {
                    Vencen.Add(producto);
                }
            }
           Console.WriteLine("Los productos que vencen en menos de 30 dias son:");
           foreach(var producto in Vencen)
            {
                Console.WriteLine($"Lote: {producto.Numero_Lote}, Fecha de Caducidad: {producto.Fecha_Caducidad.ToShortDateString()}, Origen: {producto.Pais_Origen}");
            }
        }
    }
}