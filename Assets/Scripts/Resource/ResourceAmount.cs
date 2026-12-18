using UnityEngine;

public class ResourceData : MonoBehaviour
{
    public int Amount { get; private set; }

    public void SetAmount(int amount)
    {
        Amount = Mathf.Max(0, amount);
    }
}
