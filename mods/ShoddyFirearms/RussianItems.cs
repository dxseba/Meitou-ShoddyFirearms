using Meitou.Content;
using Meitou.Data.Fcs;
using Meitou.Localisation;
using Meitou.Modding;
namespace Meitou.ShoddyFirearmsRussian;
public sealed class Mod : IMod
{
 public void Initialize(ModContext context)
 {
  if (Loc.Language.Code != "ru_RU") return;
  foreach(string n in new[]{"FSE-ShoddyMuskets"})
  {
   var path=GameFiles.Resolve(Path.Combine(context.Folder,n+".translation"));
   if(!File.Exists(path)) continue;
   var records=FcsReader.ReadFile(path).Records;
   if(records.Any(r=>context.Data.Find(r.StringId)?.Type!=r.RecordType))continue;
   context.Data.LoadTranslation(path);
   context.Log($"Russian {n}: {records.Count} / {context.Data.Find(records.First().StringId)?.Name}");
  }
 }
}
