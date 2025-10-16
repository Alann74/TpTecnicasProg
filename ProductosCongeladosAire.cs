using System;

namespace tp_final
{
    public class CongeladoAire : ProductoCongelados
    {
        public double Coeficiente_Oxigeno { get; set; }
        public double Temperatura_Ingreso { get; set; }
        public CongeladoAire(DateTime FechaCaducidad, int NumeroLote, DateTime FechaEnvasado, string PaisOrigen, int TemperaturaRecomendada, double CoeficienteOxigeno, double TiempoFijo, double TemperaturaIngreso) : base(FechaCaducidad, NumeroLote, FechaEnvasado, PaisOrigen, TemperaturaRecomendada)
        {
            Coeficiente_Oxigeno = CoeficienteOxigeno;
            Temperatura_Ingreso = TemperaturaIngreso;
        }
        public override double TiempoCongelado()
        {
            double tiempoFijo = 30;
            return tiempoFijo * Coeficiente_Oxigeno * Temperatura_Ingreso;
        }
    }
}
