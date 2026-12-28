using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "Scriptable Objects", menuName = "Scriptable Objects/Scrip")]
public class Scrip : ScriptableObject
{
    [SerializeField] private EventReference pickupHealthEvent, boxDestroyEvent;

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
}
