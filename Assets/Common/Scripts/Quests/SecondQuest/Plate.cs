using System.Collections.Generic;
using UnityEngine;

public class Plate : MonoBehaviour
{
    private readonly HashSet<Collider> contacts = new HashSet<Collider>();

    public bool IsStepped
    {
        get
        {
            if (contacts.Count > 0)
                contacts.RemoveWhere(IsInactive);
            return contacts.Count > 0;
        }
    }

    private static bool IsInactive(Collider contact) =>
        contact == null || !contact.enabled || !contact.gameObject.activeInHierarchy;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Box") || collision.collider.CompareTag("Box"))
            contacts.Add(collision.collider);
    }

    private void OnCollisionExit(Collision collision) => contacts.Remove(collision.collider);

    private void OnDisable() => contacts.Clear();
}