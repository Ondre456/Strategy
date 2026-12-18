using System;
using UnityEngine;

public class BaseStorage : MonoBehaviour
{
    private int _totalResources;

    public int TotalResources => _totalResources;

    public event Action<int> ResourcesChanged;

    public void AddResources(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _totalResources += amount;
        ResourcesChanged?.Invoke(_totalResources);
    }
}
