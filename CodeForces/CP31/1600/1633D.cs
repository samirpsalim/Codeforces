namespace Leetcode.CodeForces.CP31._1600
{
    internal class _1633D
    {
        static void Solve(string[] args)
        {
            var t = int.Parse(Console.ReadLine()!);

            var a = GetCosts(1000);
            var maxCost = a.Skip(1).Max();

            for (int i = 0; i < t; i++)
            {
                var arr = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();

                var (n, k) = (arr[0], arr[1]);

                var b = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
                var c = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();

                if(k>=maxCost*n)
                {
                    Console.WriteLine(c.Sum());
                    continue;
                }

                var d = new int[k+1];

                for (int j = 0; j < n; j++)
                {
                    var w = a[b[j]];

                    for (int j1 = k; j1 >= w; j1--)
                    {
                        d[j1] = Math.Max(d[j1 - w] + c[j], d[j1]);
                    }
                }

                Console.WriteLine(d[k]);
            }
        }

        private static int[] GetCosts(int n)
        {
            var a = new int[n + 1];
            Array.Fill(a, int.MaxValue);
            a[1] = 0;

            for (int i = 1; i < n; i++)
            {
                for (int j = i/2; j >=1; j--)
                {
                    if (i + i / j <= n)
                    {
                        a[i + i / j] = Math.Min(a[i + i / j], a[i] + 1);
                    }
                    else
                    {
                        break;
                    }
                }

                a[i + 1] = Math.Min(a[i + 1], a[i] + 1);
            }

            return a;

        }
    }
}
