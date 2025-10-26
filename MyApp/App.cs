namespace MyApp;

public class App
{
    static void Main(string[] args)
    {
        int result = AddNumbers(5, 12);
        Console.WriteLine(result);
    }

    static public int AddNumbers(int a, int b)
    {
        return a + b;
    }

    public static int ClosestValue(TreeNode root, double target)
    {
        TreeNode current = root;
        int minBoundary = root.val;
        int maxBoundary = root.val;
        while (current != null)
        {
            if (target == current.val)
            {
                return current.val;
            }

            if (target > current.val)
            {
                minBoundary = current.val;
                current = current.right;
            }
            else
            {
                maxBoundary = current.val;
                current = current.left;
            }
        }

        if (Math.Abs(target - minBoundary) <= Math.Abs(target - maxBoundary))
        {
            return minBoundary;
        }
        else
        {
            return maxBoundary;
        }
    }
}

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
