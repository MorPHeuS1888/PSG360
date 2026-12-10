using System.Collections.Generic;
using UnityEngine;

public class ArmController : MonoBehaviour
{
    private readonly HashSet<Collider> stethoscopeColliders = new HashSet<Collider>();
    private bool isRightHandInside = false;
    private bool isLeftHandInside = false;

    public bool IsForRightController = false;

    private void Update()
    {
        RemoveInactiveStethoscopeColliders();
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Trigger Entered: " + other.gameObject.tag);
        if (other.CompareTag("Auscultador"))
            RegisterStethoscopeCollider(other);
        if (other.CompareTag("RightHand"))
        {
            isRightHandInside = true;
            //Debug.Log("Right Hand Entered");
            if (isLeftHandInside)
                StartControllerFeedback();
        }
        if (other.CompareTag("LeftHand"))
        {
            isLeftHandInside = true;
            //Debug.Log("Left Hand Entered");
            if (isRightHandInside)
                StartControllerFeedback();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Auscultador"))
            RegisterStethoscopeCollider(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Auscultador"))
        {
            if (stethoscopeColliders.Remove(other) && stethoscopeColliders.Count == 0)
            {
                Debug.Log("Stopping Audio");
                StopAudio();
            }
        }
        if (other.CompareTag("RightHand"))
            isRightHandInside = false;            
        if (other.CompareTag("LeftHand"))
            isLeftHandInside = false;
        StopControllerFeedback();
    }

    private void RegisterStethoscopeCollider(Collider other)
    {
        RemoveInactiveStethoscopeColliders();
        if (stethoscopeColliders.Add(other) && stethoscopeColliders.Count == 1)
        {
            Debug.Log("Playing Audio");
            PlayAudio();
            GameData.GamePoints["CheckPulse"] = GameData.ActionPoints;
        }
    }

    private void RemoveInactiveStethoscopeColliders()
    {
        int removedCount = stethoscopeColliders.RemoveWhere(collider =>
            collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy);

        if (removedCount > 0 && stethoscopeColliders.Count == 0)
        {
            Debug.Log("Stopping Audio");
            StopAudio();
        }
    }

    private void PlayAudio()
    {
        GameData.PatientController.PlayAudio();
    }

    private void StopAudio()
    {
        GameData.PatientController.StopAudio();
    }

    private void StartControllerFeedback()
    {
        GameData.PlayerController.StartControllerFeedback();        
    }

    private void StopControllerFeedback()
    {
        GameData.PlayerController.StopControllerFeedback();        
    }
}