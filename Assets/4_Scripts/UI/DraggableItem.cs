using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private ItemType itemType;
    [SerializeField] private Image image;

    [Header("Item Database & Index")]
    [SerializeField] private ScriptableObject _database;
    [SerializeField] private int _itemIndex = 0;

    public ItemType ItemType => itemType;

    public ItemInfo ItemInfo
    {
        get
        {
            if (_database == null) return null;

            switch (itemType)
            {
                case ItemType.Weapon:
                    var weaponDB = _database as WeaponDatabase;
                    if (weaponDB != null && _itemIndex >= 0 && _itemIndex < weaponDB.weaponList.Count)
                        return weaponDB.weaponList[_itemIndex];
                    break;
                case ItemType.Helmet:
                    var helmetDB = _database as HelmetDatabase;
                    if (helmetDB != null && _itemIndex >= 0 && _itemIndex < helmetDB.helmetList.Count)
                        return helmetDB.helmetList[_itemIndex];
                    break;
                case ItemType.Armor:
                    var armorDB = _database as ArmorDatabase;
                    if (armorDB != null && _itemIndex >= 0 && _itemIndex < armorDB.armorList.Count)
                        return armorDB.armorList[_itemIndex];
                    break;
                case ItemType.Shield:
                    var shieldDB = _database as ShieldDatabase;
                    if (shieldDB != null && _itemIndex >= 0 && _itemIndex < shieldDB.shieldList.Count)
                        return shieldDB.shieldList[_itemIndex];
                    break;
                case ItemType.Boots:
                    var bootsDB = _database as BootsDatabase;
                    if (bootsDB != null && _itemIndex >= 0 && _itemIndex < bootsDB.bootsList.Count)
                        return bootsDB.bootsList[_itemIndex];
                    break;
                case ItemType.Ring:
                    var ringDB = _database as RingDatabase;
                    if (ringDB != null && _itemIndex >= 0 && _itemIndex < ringDB.ringList.Count)
                        return ringDB.ringList[_itemIndex];
                    break;
                case ItemType.Amulet:
                    var amuletDB = _database as AmuletDatabase;
                    if (amuletDB != null && _itemIndex >= 0 && _itemIndex < amuletDB.amuletList.Count)
                        return amuletDB.amuletList[_itemIndex];
                    break;
            }
            return null;
        }
    }

    public static event System.Action<ItemType> OnItemDragStart;
    public static event System.Action OnItemDragEnd;

    [HideInInspector] public Transform originalParent;

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
        OnItemDragStart?.Invoke(itemType);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(originalParent);
        transform.localPosition = Vector3.zero; // Snap về tâm của slot mới/cũ
        image.raycastTarget = true;
        OnItemDragEnd?.Invoke();
    }
}