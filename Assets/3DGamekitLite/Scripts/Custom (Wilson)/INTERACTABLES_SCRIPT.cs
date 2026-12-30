using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "Scriptable Objects", menuName = "Scriptable Objects/Scrip")]
public class Scrip : ScriptableObject
{
    [SerializeField] private EventReference pickupHealthEvent, boxDestroyEvent, doorEvent;

    public void PickupHealthPlay()
    {
        if (!pickupHealthEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(pickupHealthEvent);
        }
        else
        {
            Debug.LogWarning("FMOD event missing: pickupHealthEvent");
        }
    }

    public void BoxDestroyPlay(Transform objTransform)
    {
        if (!boxDestroyEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(boxDestroyEvent, objTransform.position);
        }
        else
        {
            Debug.LogWarning("FMOD event missing: boxDestroyEvent");
        }
    }

    public EventInstance DoorOpen(EventInstance eventInstance, GameObject obj)
    {
        eventInstance = RuntimeManager.CreateInstance(doorEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, obj, obj.GetComponent<Rigidbody>());
        eventInstance.start();
        return eventInstance; 
    }
    public void DoorClose(EventInstance  eventInstance)
    {
        eventInstance.keyOff();
        eventInstance.release();
    }
}