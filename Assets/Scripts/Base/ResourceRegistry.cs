using System.Collections.Generic;

public class ResourceRegistry
{
    private readonly List<Resource> _freeResources = new List<Resource>();
    private readonly List<Resource> _busyResources = new List<Resource>();

    public void AddFreeResource(Resource resource)
    {
        if (resource == null || !IsValid(resource))
        {
            return;
        }

        if (_freeResources.Contains(resource) || _busyResources.Contains(resource))
        {
            return;
        }

        _freeResources.Add(resource);
    }

    public Resource GetFreeResource()
    {
        CleanInvalid();

        if (_freeResources.Count == 0)
        {
            return null;
        }

        Resource resource = _freeResources[0];
        _freeResources.RemoveAt(0);
        _busyResources.Add(resource);

        return resource;
    }

    public void RemoveResource(Resource resource)
    {
        if (resource == null)
        {
            return;
        }

        _freeResources.Remove(resource);
        _busyResources.Remove(resource);
    }

    public void CleanInvalid()
    {
        _freeResources.RemoveAll(resource => !IsValid(resource));
        _busyResources.RemoveAll(resource => !IsValid(resource));
    }

    private bool IsValid(Resource resource)
    {
        return resource != null
            && resource.gameObject.activeInHierarchy
            && resource.Amount > 0;
    }
}
