public class Solution {
    public bool ValidPath(int n, int[][] edges, int source, int destination) {
        if(source == destination)return true;
        
        List<int>[] paths = new List<int>[n];
        bool[] visited = new bool[n];
        
        for(int i = 0; i < n; i++)
        {
            paths[i] = new List<int>();
        }
        
        foreach(var edge in edges)
        {
            var a = edge[0];
            var b = edge[1];
            paths[a].Add(b);
            paths[b].Add(a);
        }

        return check(source, destination, paths, visited);
    }
    
    bool check(int source, int destination, List<int>[] paths, bool[] visited)
    {
        if(source == destination)
            return true;
        
        if(!visited[source])
        {
            visited[source] = true;
            foreach(var path in paths[source])
            {
               if (check(path, destination, paths, visited))
                return true;
            }
        }

        return false;
    }
    
    
}
