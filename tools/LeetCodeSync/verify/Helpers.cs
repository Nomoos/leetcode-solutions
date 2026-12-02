// Shared by every C# test (see tools/LeetCodeSync/Verify.cs). ListNode and TreeNode match the
// definitions LeetCode gives in its comments, so solutions compile unchanged.

using System.Collections;

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null) { this.val = val; this.next = next; }
}

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null) { this.val = val; this.left = left; this.right = right; }
}

public sealed class CheckFailed(string message) : Exception(message);

public static class Check
{
    // Compares values; sequences (arrays, lists, nested lists) are compared item by item.
    public static void Equal<T>(T actual, T expected, string what = null)
    {
        if (!Same(actual, expected))
            throw new CheckFailed($"{(what is null ? "" : what + ": ")}expected {Show(expected)}, got {Show(actual)}");
    }

    // Same items in any order.
    public static void SameItems<T>(IEnumerable<T> actual, IEnumerable<T> expected, string what = null)
    {
        var a = actual.Select(x => Show(x)).Order(StringComparer.Ordinal).ToList();
        var e = expected.Select(x => Show(x)).Order(StringComparer.Ordinal).ToList();
        if (!a.SequenceEqual(e))
            throw new CheckFailed($"{(what is null ? "" : what + ": ")}expected the items {Show(expected)} in any order, got {Show(actual)}");
    }

    public static void True(bool condition, string what)
    {
        if (!condition) throw new CheckFailed(what);
    }

    static bool Same(object a, object b)
    {
        if (a is null || b is null) return a is null && b is null;
        if (a is string || b is string) return Equals(a, b);
        if (a is ListNode la && b is ListNode lb) return Same(Make.Values(la), Make.Values(lb));
        if (a is IEnumerable ea && b is IEnumerable eb)
        {
            var xa = ea.Cast<object>().ToList();
            var xb = eb.Cast<object>().ToList();
            return xa.Count == xb.Count && xa.Zip(xb).All(p => Same(p.First, p.Second));
        }
        if (a is double da && b is double db) return Math.Abs(da - db) < 1e-6;
        return Equals(a, b);
    }

    public static string Show(object value) => value switch
    {
        null => "null",
        string s => $"\"{s}\"",
        bool b => b ? "true" : "false",
        ListNode l => Show(Make.Values(l)),
        IEnumerable e => "[" + string.Join(", ", e.Cast<object>().Select(Show)) + "]",
        _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
    };
}

public static class Make
{
    public static ListNode List(params int[] values)
    {
        ListNode head = null;
        for (var i = values.Length - 1; i >= 0; i--) head = new ListNode(values[i], head);
        return head;
    }

    public static int[] Values(ListNode head)
    {
        var values = new List<int>();
        for (var n = head; n is not null; n = n.next) values.Add(n.val);
        return values.ToArray();
    }

    // A tree from LeetCode's level-order notation, e.g. Tree(3, 9, 20, null, null, 15, 7).
    public static TreeNode Tree(params int?[] values)
    {
        if (values.Length == 0 || values[0] is null) return null;
        var root = new TreeNode(values[0].Value);
        var queue = new Queue<TreeNode>([root]);
        for (var i = 1; i < values.Length; i += 2)
        {
            var node = queue.Dequeue();
            if (values[i] is int l) queue.Enqueue(node.left = new TreeNode(l));
            if (i + 1 < values.Length && values[i + 1] is int r) queue.Enqueue(node.right = new TreeNode(r));
        }
        return root;
    }
}
