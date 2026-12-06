namespace Leetcode.CodeForces.CP31._1600
{
    internal class _1610C
    {
        static void Solve(string[] args)
        {
            var t = int.Parse(Console.ReadLine()!);

            for (int i = 0; i < t; i++)
            {
                var n = int.Parse(Console.ReadLine()!);

                var a = new int[n];
                var b = new int[n];

                for(int j = 0; j < n; j++)
                {
                    var arr = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();

                    (a[j], b[j]) = (arr[0], arr[1]);
                }

                var start = 1;
                var end = n;
                var mid = (start+ end+1) / 2;

                while (start < end)
                {
                    var count = 0;

                    for(int j = 0; j < n; j++)
                    {
                        if (a[j]+count+1>=mid && count <= b[j])
                        {
                            count++;
                            if (count == mid) break;
                        }
                    }

                    if (count == mid) start = mid;
                    else end = mid - 1;

                    mid = (start + end + 1) / 2;
                }

                Console.WriteLine(mid);
            }
        }
    }
}
