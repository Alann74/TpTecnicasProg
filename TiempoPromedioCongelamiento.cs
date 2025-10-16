using System;
using System.Collections.Generic;
using tp_final;
namespace tp_final
{
    public class CalculoTiempoCongelamiento
    {
        public static double PromedioCongelamiento(List<ProductoCongelados> productoscongelados)
        {
            double TiempoTotal = 0;
            int Cantidad = productoscongelados.Count;
            foreach (var producto in productoscongelados)
            {
                TiempoTotal += producto.TiempoCongelado();
                Cantidad++;
            }
                return TiempoTotal / Cantidad;
        }
    }
}