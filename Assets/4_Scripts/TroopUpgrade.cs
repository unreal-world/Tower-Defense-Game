using UnityEngine;

public class TroopUpgrade : MonoBehaviour
{
    public static GameObject UpgradeTroopAtPosition(GameObject oldTroop, GameObject newTroopPrefab)
    {
        if (oldTroop == null || newTroopPrefab == null)
            return null;

        // Get current position of the old troop
        Vector3 currentPosition = oldTroop.transform.position;

        // Destroy the old troop
        Destroy(oldTroop);

        // Spawn the new troop at the exact same position
        GameObject newTroop = Instantiate(newTroopPrefab, currentPosition, Quaternion.identity);

        return newTroop;
    }
}
