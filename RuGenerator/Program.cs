using Meitou.Data.Fcs;
using System.Text.RegularExpressions;
var folder=args[1];
Directory.CreateDirectory(folder);
FcsFile New()=>new(){FileType=FcsFileType.V16,Author="dxseba",NextId=1};
FcsWriter.WriteFile(New(),folder+"/MeitouItemsRU.mod");
var names=new Dictionary<string,string>{
["Guts's Iron Arm (left)"]="Железная рука Гатса (левая)",["Holy Iron Chain Knight Armour"]="Доспех рыцаря Святой Железной Цепи",["Holy Iron Chain Knight Tassets"]="Набедренники рыцаря Святой Железной Цепи",["Holy Iron Chain Knight Greaves"]="Поножи рыцаря Святой Железной Цепи",
["Ring Master"]="Мастер колец",["Defender of the master"]="Защитник мастера",["Improved Flintlock"]="Улучшенный кремнёвый пистолет",["Shoddy Flintlock"]="Дрянной кремнёвый пистолет",["Double Flintlock"]="Двуствольный кремнёвый пистолет",["Manhunter Musket"]="Мушкет охотника на людей",["Cannibalhunter Musket"]="Мушкет охотника на каннибалов",["Marksman Musket"]="Мушкет стрелка",["Empire Wheellock"]="Имперский пистолет с колесцовым замком"};
var descriptions=new Dictionary<string,string>{
["1-BerserkMeitou.mod"]="Грубый железный протез. Таким легко переломать кости. Внутри предплечья спрятан заряд.",
["2-BerserkMeitou.mod"]="Белая кираса с наручами, изготовленная для госпожи Фарнезе, командира рыцарей Святой Железной Цепи.",
["4-BerserkMeitou.mod"]="Латные набедренники и длинная белая юбка рыцаря Святой Железной Цепи.",
["5-BerserkMeitou.mod"]="Латные поножи до колен с позолоченной каймой.",
["5008471-BERSERK.mod"]="Потрёпанный чёрный плащ. Его носят поверх доспеха Берсерка."};
foreach(string n in new[]{"FSE-ShoddyMuskets"}){
 var file=New();
 foreach(var r in FcsReader.ReadFile(Path.Combine(args[0],n,n+".mod")).Records){
 string name=names.GetValueOrDefault(r.Name,"");
 if(r.Name.Contains("ring Mk",StringComparison.OrdinalIgnoreCase)||r.Name.Contains("Master's Ring")){
 name=r.Name;
 foreach(var kv in new Dictionary<string,string>{{"Blue","Синее"},{"Green","Зелёное"},{"Violet","Фиолетовое"},{"Red","Красное"},{"Copper","Медное"},{"Silver","Серебряное"},{"Gold","Золотое"},{"Iron","Железное"},{"Master's Ring","Кольцо мастера"},{"Ring","Кольцо"},{"ring","кольцо"},{"Normal","обычное"},{"Epic","эпическое"},{"Legenda","легендарное"},{"Mythical","мифическое"},{"Uncommon","необычное"}})name=name.Replace(kv.Key,kv.Value);
 }
 if(name==""&&!descriptions.ContainsKey(r.StringId))continue;
 var item=new FcsRecord{Type=r.Type,StringId=r.StringId,Name=name,Flags=name=="" ? 0x80000001u : 0x80000003u};
 if(descriptions.TryGetValue(r.StringId,out var text))item.Strings["description"]=text;
 file.Records.Add(item);
 }
 Console.WriteLine($"{n} {file.Records.Count}");
 FcsWriter.WriteFile(file,$"{folder}/{n}.translation");
}

