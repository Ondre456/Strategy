using UnityEngine;

[RequireComponent(typeof(ResourceScanner))]
[RequireComponent(typeof(BotManager))]
[RequireComponent(typeof(BaseStorage))]
public class Base : MonoBehaviour
{
    private BotManager _botManager;
    private ResourceScanner _scanner;
    private BaseStorage _storage;

    private void Awake()
    {
        _botManager = GetComponent<BotManager>();
        _scanner = GetComponent<ResourceScanner>();
        _storage = GetComponent<BaseStorage>();
    }

    private void OnEnable()
    {
        _botManager.BotDeliveredResource += OnBotDeliveredResource;
    }

    private void OnDisable()
    {
        _botManager.BotDeliveredResource -= OnBotDeliveredResource;
    }

    private void Update()
    {
        AssignTask();
    }

    public void ReceiveResources(int amount)
    {
        _storage.AddResources(amount);
    }

    private void AssignTask()
    {
        WorkerBot bot = _botManager.GetFreeBot();

        if (bot == null)
        {
            return;
        }

        AssignResourceToBot(bot);
    }

    private void OnBotDeliveredResource(WorkerBot bot, Resource deliveredResource)
    {
        _scanner.RemoveResource(deliveredResource);
        AssignResourceToBot(bot);
    }

    private void AssignResourceToBot(WorkerBot bot)
    {
        Resource resource = _scanner.GetFreeResource();

        if (resource == null)
        {
            return;
        }

        bot.AssignResource(resource);
    }
}
