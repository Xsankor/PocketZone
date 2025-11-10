using UnityEngine;

public class Counter : Singleton<Counter>
{
    public int interactiveItemCounter { get; private set; }

    public void StartCount() 
    {
        PickupItem[] pickupItems = FindObjectsOfType<PickupItem>();
        if (pickupItems.Length == 0) 
        {
            interactiveItemCounter = 0;
            return;
        }

        foreach (PickupItem item in pickupItems) 
        {
            interactiveItemCounter = item.interactSaveItemID;
        }
        ++interactiveItemCounter;
    }

    public int UpdateCount() 
    {
        ++interactiveItemCounter;
        return interactiveItemCounter - 1;
    }
}
