using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Base))]
public class BotManager : MonoBehaviour
{
    [SerializeField] private List<WorkerBot> _bots = new List<WorkerBot>();

    private Base _base;

    public event Action<WorkerBot, Resource> BotDeliveredResource;

    private void Awake()
    {
        _base = GetComponent<Base>();

        foreach (WorkerBot bot in _bots)
        {
            if (bot != null)
            {
                bot.SetBase(_base);
            }
        }
    }

    private void OnEnable()
    {
        foreach (WorkerBot bot in _bots)
        {
            if (bot != null)
            {
                bot.ResourceDelivered += OnBotDeliveredResource;
            }
        }
    }

    private void OnDisable()
    {
        foreach (WorkerBot bot in _bots)
        {
            if (bot != null)
            {
                bot.ResourceDelivered -= OnBotDeliveredResource;
            }
        }
    }

    public WorkerBot GetFreeBot()
    {
        foreach (WorkerBot bot in _bots)
        {
            if (bot != null && !bot.IsBusy)
            {
                return bot;
            }
        }

        return null;
    }

    private void OnBotDeliveredResource(WorkerBot bot, Resource resource)
    {
        BotDeliveredResource?.Invoke(bot, resource);
    }
}
