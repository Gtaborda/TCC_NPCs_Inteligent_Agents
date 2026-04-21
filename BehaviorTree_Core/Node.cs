using System.Collections.Generic;

public enum NodeState { Running, Success, Failure }

public abstract class Node
{
    protected NodeState state;
    public Node parent;
    protected List<Node> children = new List<Node>();
    private Dictionary<string, object> dataContext = new Dictionary<string, object>();

    public Node() { parent = null; }
    public Node(List<Node> children)
    {
        foreach (Node child in children) _Attach(child);
    }

    private void _Attach(Node node)
    {
        node.parent = this;
        children.Add(node);
    }

    public abstract NodeState Evaluate();

    public void SetData(string key, object value)
    {
        dataContext[key] = value;
    }

    public object GetData(string key)
    {
        object value = null;
        if (dataContext.TryGetValue(key, out value)) return value;
        if (parent != null) return parent.GetData(key);
        return null;
    }

    public bool ClearData(string key)
    {
        if (dataContext.ContainsKey(key))
        {
            dataContext.Remove(key);
            return true;
        }
        if (parent != null) return parent.ClearData(key);
        return false;
    }
}