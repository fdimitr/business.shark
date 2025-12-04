namespace BusinessSharkShared.Helpers
{
    public class QualificationHelper
    {
        public static double CalculateSalaryEfficiency(double employeeSalary, double cityAverageSalary)
        {
            if (cityAverageSalary <= 0)
                throw new ArgumentException("The average salary should be > 0");

            double alpha = (employeeSalary < cityAverageSalary) ? 0.5 : 0.15;
            double ratio = employeeSalary / cityAverageSalary;
            return Math.Pow(ratio, alpha);
        }

        public static double GrowQualificationIterative(double initialQualification, int days)
        {
            double qMax = 200.0;
            double baseDaily = 0.5;
            double alpha = 3.0;
            double minDaily = 0.1; // можно задать минимальный прирост в день

            if (qMax <= 0) throw new ArgumentException("qMax должен быть > 0");
            if (days < 0) throw new ArgumentException("days не может быть отрицательным");

            double q = Math.Max(0.0, Math.Min(initialQualification, qMax));

            for (int d = 0; d < days; d++)
            {
                double frac = 1.0 - (q / qMax);
                if (frac < 0) frac = 0;
                double delta = baseDaily * Math.Pow(frac, Math.Max(0.0, alpha));
                if (minDaily > 0) delta = Math.Max(delta, minDaily);

                q += delta;
                if (q >= qMax) { q = qMax; break; }
            }

            return q;
        }
    }
}
