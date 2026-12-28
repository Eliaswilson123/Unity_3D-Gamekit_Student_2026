using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "Scriptable Objects", menuName = "Scriptable Objects/Scrip")]
public class Scrip : ScriptableObject
{
    [SerializeField] private EventReference pickupHealthEvent, boxDestroyEvent;

    public void PickupHealthplay()
    {
        RuntimeManager.PlayOneShot(pickupHealthEvent);
        
    }
}