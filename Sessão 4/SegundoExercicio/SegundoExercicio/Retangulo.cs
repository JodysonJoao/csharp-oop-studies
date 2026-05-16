using System;
using System.Collections.Generic;
using System.Text;

namespace SegundoExercicio
{
    public class Retangulo
    {
        public double Altura { get; set; }
        public double Largura { get; set; }

        public double CalcArea(double Altura, double Largura)
        {
            double Area = Altura * Largura;
            return Area;
        }

        public double CalcPerimetro(double Altura, double Largura)
        {
            double Perimetro = Altura * 2 + Largura * 2;
            return Perimetro;
        }

        public double CalcDiagonal(double Altura, double Largura)
        {
            double Diagonal = Math.Sqrt(Math.Pow(Altura, 2) + Math.Pow(Altura, 2));
            return Diagonal;
        }
    }
}
