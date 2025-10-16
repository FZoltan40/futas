using System;

namespace futas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double vKezdo;
            do
            {
                Console.Write("Kérem a kezdő sebességet 3.00 és 5.00 (m/s) között:");
                vKezdo = double.Parse(Console.ReadLine());
            } while (vKezdo < 3.0 || vKezdo > 5.00);

            const double tav = 100;
            double fele = tav / 2;
            double lassuloTav = 10;

            double vMax = vKezdo + 4.0;

            double a1 = (vMax - vKezdo) * (vMax + vKezdo) / (2 * fele);

            Console.WriteLine("Tízméterenként sebességek (km/h): ");

            for (int i = 10; i <= tav; i = i + 10)
            {
                double v;

                if (i <= fele)
                {
                    v = vKezdo + (vMax - vKezdo) * (i / fele);
                }
                else if (i >= tav - lassuloTav)
                {
                    double vVeg = vMax / 2;
                    v = vMax - (vMax - vVeg) * ((i - (tav - lassuloTav)) / lassuloTav);
                }
                else
                {
                    v = vMax;
                }

                double vKmH = v * 3.6;
                Console.WriteLine($"{i,3} m: {vKmH,6:F2} km/h");
            }



        }
    }
}
