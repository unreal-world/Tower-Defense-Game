using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TowerDatabase))]
public class TowerDatabaseEditor : GoogleSheetDatabaseEditor<TowerDatabase, TowerInfo>
{
    protected override string GetSheetUrl(TowerDatabase db) => db.sheetUrl;
    protected override void ClearList(TowerDatabase db) => db.towerList.Clear();
    protected override void AddItem(TowerDatabase db, TowerInfo item) => db.towerList.Add(item);
    protected override int GetListCount(TowerDatabase db) => db.towerList.Count;
    protected override string GetDataTypeName() => "tower";
}