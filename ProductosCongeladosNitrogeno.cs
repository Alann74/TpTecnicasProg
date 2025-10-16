using System;
using tp_final;
namespace tp_final
{
    public class CongeladoNitrogeno : ProductoCongelados
    {
        public int Tiempo_Congelado { get; set; } 
        public CongeladoNitrogeno(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen, int TemperaturaRecomendada, int TiempoCongelado) : base(FechaCaducidad, NumeroLote, FechaEnvasado, PaisOrigen, TemperaturaRecomendada)
        {
            Tiempo_Congelado = TiempoCongelado;
        }
        public override double TiempoCongelado()
        {
            return Tiempo_Congelado;
        }
    }
}