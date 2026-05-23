using UnityEngine;




public class Items : MonoBehaviour
{
    [SerializeField] private GameObject _itemPrefabUser;
    [SerializeField] private GameObject _itemPrefabObj;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ItemsTag"))
        {
            _itemPrefabUser.SetActive(true);
            _itemPrefabObj.SetActive(false);
        }
    }
}
