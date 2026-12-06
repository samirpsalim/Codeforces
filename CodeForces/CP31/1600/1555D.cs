namespace Leetcode.CodeForces.CP31._1600
{
    internal record struct PrefixCount(int a, int b, int c);

    internal class _1555D
    {
        static void Solve(string[] args)
        {
            var arr = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();

            var (n, m) = (arr[0], arr[1]);

            string s = Console.ReadLine()!;

            var dict = new PrefixCount[n];

            for(int i=0; i<n; i++)
            {
                var prev = i<3 ? new PrefixCount(0,0,0) : dict[i-3];
                if (s[i] == 'a') dict[i] = new PrefixCount(prev.a+1, prev.b, prev.c);
                else if (s[i] == 'b') dict[i] = new PrefixCount(prev.a, prev.b+1, prev.c);
                else if (s[i] == 'c') dict[i] = new PrefixCount(prev.a, prev.b, prev.c+1);
            }

            for (int i = 0; i< m; i++)
            {
                arr = Console.ReadLine()!.Split(' ').Select(x =>int.Parse(x)-1).ToArray();

                var (l, r) = (arr[0], arr[1]);

                if (l == r)
                {
                    Console.WriteLine(0);
                    continue;
                }
                else if (l == r - 1)
                {
                    Console.WriteLine(s[l] == s[r] ? 1 : 0);
                    continue;
                }

                var first = l-1;
                var last = r;
                while (!IsEquivalentMod3(first,last)) first--;

                var segs = new PrefixCount[3];
                var tots = new int[3];

                for (int j=0; j<3; j++)
                {
                    var lp = dict[last];
                    var fp = first <0? new PrefixCount(0,0,0) : dict[first];

                    segs[j] = new PrefixCount(lp.a - fp.a, lp.b - fp.b, lp.c - fp.c);
                    tots[j] = (last - first) / 3;

                    last--;
                    first--;
                    if (first == l - 4) first += 3;
                }

                string[] possibilities = ["abc", "acb", "bac", "bca", "cab", "cba"];
                var ans = int.MaxValue;

                foreach(var pattern in possibilities)
                {
                    var curans = 0;

                    for (int j = 0; j < 3; ++j)
                    {
                        curans += tots[j] - GetVal(pattern[j], segs[j]);
                    }
                    if(curans < ans) ans = curans;
                }

                Console.WriteLine(ans);
            }
        }

        private static bool IsEquivalentMod3(int first, int last)
        {
            var firstmod = first % 3;
            if (firstmod < 0) firstmod += 3;

            var lastmod = last % 3;
            if (lastmod < 0) lastmod += 3;

            return (firstmod == lastmod);
        }

        private static int GetVal(char key, PrefixCount p)
        {
            return key switch
            {
                'a' => p.a,
                'b' => p.b,
                'c' => p.c,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
