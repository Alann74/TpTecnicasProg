using System;
using tp_final;
namespace tp_final
{
    public abstract class Productos
    {
        public DateTime Fecha_Caducidad { get; set; }
        public int Numero_Lote { get; set; }
        public DateTime Fecha_Envasado { get; set; }
        public string Pais_Origen { get; set; }
        public Productos(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen)
        {
            Fecha_Caducidad = FechaCaducidad;
            Numero_Lote = NumeroLote;
            Fecha_Envasado = FechaEnvasado;
            Pais_Origen = PaisOrigen;
        }
    }
}
