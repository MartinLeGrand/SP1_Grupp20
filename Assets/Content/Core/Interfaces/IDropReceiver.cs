using UnityEngine;

public interface IDropReceiver
{
    bool WillingToReceiveDrop(GameObject droppedObject);
    bool ReceiveDrop(GameObject droppedObject);
}

public struct DropTargetReturn
{
    public bool dropTargetFound;
    public bool dropTargetWilling;
    public IDropReceiver dropReceiver;

    public DropTargetReturn(bool dropTargetFound, bool dropTargetWilling, IDropReceiver dropReceiver)
    {
        this.dropTargetFound = dropTargetFound;
        this.dropTargetWilling = dropTargetWilling;
        this.dropReceiver = dropReceiver;
    }
}