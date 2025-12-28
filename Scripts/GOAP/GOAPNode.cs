public class GOAPNode
{
    public GOAPNode parent;
    public GOAPAction action;
    public float cost;
    public GOAPState state;

    public GOAPNode(GOAPNode parent, GOAPAction action, float cost, GOAPState state)
    {
        this.parent = parent;
        this.action = action;
        this.cost = cost;
        this.state = state;
    }
}
