using UnityEngine;




public class Items1 : MonoBehaviour
{
    [SerializeField] private GameObject ShieldUser;
    [SerializeField] private GameObject ShieldObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ItemsTag1"))
        {
            ShieldUser.SetActive(true);
            ShieldObject.SetActive(false);
        }
    }
}