using System;
using tp_final;
namespace tp_final
{
    public class ProductoCongelados : Productos
    {
        public int Temperatura_recomendada {get; set;}
    
        public ProductoCongelados(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen, int TemperaturaRecomendada) : base(FechaCaducidad, NumeroLote, FechaEnvasado, PaisOrigen)        
        {
            Temperatura_recomendada = TemperaturaRecomendada;
        }
        public virtual double TiempoCongelado()
        {
            return 0;
        }
    }
}