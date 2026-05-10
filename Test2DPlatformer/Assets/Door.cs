using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class Door : MonoBehaviour
{
    public string unlockCode;
    public GameObject doorObject;
    public float unlockRotation;

    private bool isUnlocked = false;

    public bool IsUnlocked => isUnlocked;

    public void CheckCode(string code)
    {
        if (code == unlockCode)
        {
            Unlock();
        }
    }

    private void Unlock()
    {
        isUnlocked = true;
        doorObject.transform.rotation = Quaternion.Euler(0, unlockRotation, 0);
    }
}
