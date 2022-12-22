public class Solution {
      public int[] SumOfDistancesInTree(int n, int[][] edges)
    {

        List<Int16>[] adj = new List<Int16>[n].Select(x => x = new List<Int16>()).ToArray();
        int[] ans = new int[n];
        Int16[] count = new Int16[n];

        foreach (var e in edges)
        {
            adj[e[0]].Add((Int16)e[1]);
            adj[e[1]].Add((Int16)e[0]);
        }

        dfs(ans, count, adj, 0);
        dfs2(ans, count, adj, 0);
        return ans;
    }

    private void dfs(int[] ans , Int16[] count, List<Int16>[] adj,int root, int parent = -1)
    {

        foreach (var c in adj[root])
        {
            if (c == parent) continue;
            dfs(ans, count, adj, c, root);
            count[root] += count[c];
            ans[root] += ans[c] + count[c];
        }

        count[root]++;
    }

    private void dfs2(int[] ans, Int16[] count, List<Int16>[] adj, int root, int parent = -1)
    {

        foreach (var c in adj[root])
        {
            if (c == parent) continue;
            ans[c] = ans[root] - count[c] + count.Length - count[c];
            dfs2(ans, count, adj, c, root);
        }

    }
}
