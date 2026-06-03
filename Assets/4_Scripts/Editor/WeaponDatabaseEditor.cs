using UnityEditor;

[CustomEditor(typeof(WeaponDatabase))]
public class WeaponDatabaseEditor : GoogleSheetDatabaseEditor<WeaponDatabase, WeaponInfo>
{
    protected override string GetSheetUrl(WeaponDatabase db) => db.sheetUrl;
    protected override void ClearList(WeaponDatabase db) => db.weaponList.Clear();
    protected override void AddItem(WeaponDatabase db, WeaponInfo item) => db.weaponList.Add(item);
    protected override int GetListCount(WeaponDatabase db) => db.weaponList.Count;
    protected override string GetDataTypeName() => "weapon";
}
