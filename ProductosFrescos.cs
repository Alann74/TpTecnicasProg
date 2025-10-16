using System;
using tp_final;
namespace tp_final
{
    public class ProductoFresco : Productos
    {
        public ProductoFresco(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen) : base(FechaCaducidad, NumeroLote, FechaEnvasado, PaisOrigen) 
        {  
        }
    }
}