using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickyPlatform : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
		Debug.Log("neo collision");
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
		Debug.Log("telos to collision");
        if (collision.CompareTag("Player"))
        {
            collision.transform.SetParent(this.transform);
        }
    }
}