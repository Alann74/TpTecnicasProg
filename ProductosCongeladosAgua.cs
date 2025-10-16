using System;
using tp_final;
namespace tp_final
{
    public class CongeladoAgua : ProductoCongelados
    {
        public double Coeficiente_Salinidad { get; set; }

        public CongeladoAgua(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen, int TemperaturaRecomendada, double CoeficienteSalinidad) : base(FechaCaducidad, NumeroLote, FechaEnvasado, PaisOrigen, TemperaturaRecomendada)
        {
            Coeficiente_Salinidad = CoeficienteSalinidad;
        }
        public override double TiempoCongelado()
        {
            double tiempoFijo = 15; // tiempo base para congelar agua
            return tiempoFijo + (Coeficiente_Salinidad * 15); // Ajuste por salinidad
        }
    }
}
