using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(EnemyDatabase))]
public class EnemyDatabaseEditor : GoogleSheetDatabaseEditor<EnemyDatabase, EnemyInfo>
{
    protected override string GetSheetUrl(EnemyDatabase db) => db.sheetUrl;
    protected override void ClearList(EnemyDatabase db) => db.enemyList.Clear();
    protected override void AddItem(EnemyDatabase db, EnemyInfo item) => db.enemyList.Add(item);
    protected override int GetListCount(EnemyDatabase db) => db.enemyList.Count;
    protected override string GetDataTypeName() => "quái vật";
}