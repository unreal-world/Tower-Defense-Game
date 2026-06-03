using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TroopDatabase))]
public class TroopDatabaseEditor : GoogleSheetDatabaseEditor<TroopDatabase, TroopInfo>
{
    protected override string GetSheetUrl(TroopDatabase db) => db.sheetUrl;
    protected override void ClearList(TroopDatabase db) => db.troopList.Clear();
    protected override void AddItem(TroopDatabase db, TroopInfo item) => db.troopList.Add(item);
    protected override int GetListCount(TroopDatabase db) => db.troopList.Count;
    protected override string GetDataTypeName() => "troop";
}