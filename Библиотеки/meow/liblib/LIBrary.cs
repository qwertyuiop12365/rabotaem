namespace liblib
{
    public class LIBrary
    {
        public static double Geometric(int[,] matrix)
        {
            int a = matrix.GetLength(0);
            int b = matrix.GetLength(1);

            double proisv = 1.0;
            int count = 0; 

            for (int i = 0; i < a; i++)
            {
                for (int j = 0; j < b; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        proisv *= matrix[i, j];
                        count++;
                    }
                }
            }

            if (count == 0)
            {
                Console.WriteLine("нет полож. элементов");
                return 0;
            }
            double result = Math.Pow(proisv, 1.0 / count);

            return result;
        }
    }
}
