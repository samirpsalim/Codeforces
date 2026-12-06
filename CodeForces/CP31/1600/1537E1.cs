namespace Leetcode.CodeForces.CP31._1600
{
    internal enum SwapState
    {
        Maybe,
        Yes,
        No
    }

    internal class _1537E1
    {
        static void Solve(string[] args)
        {
            var arr = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();

            var (n,k) = (arr[0], arr[1]);

            string s = Console.ReadLine()!;

            char[] ans = Enumerable.Range(0, k).Select(i => s[0]).ToArray();

            for(int i=2; i<=n; i++)
            {
                var curans = new char[k];
                var swap = SwapState.Maybe;

                for(int j=0; j<k; j++)
                {
                    curans[j] = s[j % i];
                    if(swap== SwapState.Maybe)
                    {
                        if (curans[j] < ans[j])
                        {
                            swap = SwapState.Yes;

                        }
                        else if (curans[j] > ans[j])
                        {
                            swap = SwapState.No;
                            break;
                        }
                    }
                }

                if (swap == SwapState.Yes) ans = curans;
            }

            Console.WriteLine(new string(ans));
        }
    }
}
