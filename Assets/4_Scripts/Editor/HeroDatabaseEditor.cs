using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(HeroDatabase))]
public class HeroDatabaseEditor : GoogleSheetDatabaseEditor<HeroDatabase, HeroInfo>
{
    protected override string GetSheetUrl(HeroDatabase db) => db.sheetUrl;
    protected override void ClearList(HeroDatabase db) => db.heroList.Clear();
    protected override void AddItem(HeroDatabase db, HeroInfo item) => db.heroList.Add(item);
    protected override int GetListCount(HeroDatabase db) => db.heroList.Count;
    protected override string GetDataTypeName() => "hero";
}
