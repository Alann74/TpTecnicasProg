using System;
using tp_final;
namespace tp_final
{
    public class ProductosRefrigerados : Productos
    {
        public int Codigo_organismo {get; set ;}
        public int Temperatura_recomendada {get; set;}
    
        public ProductosRefrigerados(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen, int CodigoOrganismo, int TemperaturaRecomendada) : base(FechaCaducidad, NumeroLote, FechaEnvasado, PaisOrigen)
        {
            Codigo_organismo = CodigoOrganismo;
            Temperatura_recomendada = TemperaturaRecomendada;
        }
    }
}