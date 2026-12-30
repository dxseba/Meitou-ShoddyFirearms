using HarmonyLib;
using Meitou.Game.Audio;
using Meitou.Modding;

namespace Meitou.ShoddyFirearms;

public sealed class ShoddyFirearmsMod : IMod
{
    static readonly Dictionary<string, string> Sounds = new(StringComparer.Ordinal)
    {
        ["5007299-Shoddy.mod"] = "Musket4",
        ["5007309-Shoddy.mod"] = "Musket4",
        ["5007315-The Shoddy Firearm Mod.mod"] = "MusketDouble",
        ["5007323-The Shoddy Firearm Mod.mod"] = "Musket2",
        ["5007388-The Shoddy Firearm Mod.mod"] = "Musket1",
        ["5007391-The Shoddy Firearm Mod.mod"] = "Musket3",
        ["5007397-The Shoddy Firearm Mod.mod"] = "Musket5",
    };

    static readonly HashSet<string> Gunshots = new(Sounds.Values, StringComparer.OrdinalIgnoreCase);

    // FSE plays the report during reload. Keep its separate cocking clicks.
    static bool AllowAnimationSound(AnimationSoundEvent ev) => !Gunshots.Contains(ev.Event);

    public void Initialize(ModContext context)
    {
        new global::Meitou.ShoddyFirearmsRussian.Mod().Initialize(context);
        int count = Sounds.Keys.Count(id => context.Data.Find(id) is not null);
        context.Log($"Shoddy Firearms: {count}/{Sounds.Count} weapon records, {Sounds.Values.Distinct().Count()} firing events");
        if (count == 0 || context.Data.Find("13-FSE-ShoddyMuskets.mod") is null)
        {
            context.LogError("Enable The Shoddy Firearm Mod and FSE-ShoddyMuskets before this mod.");
            return;
        }
        var fire = AccessTools.Method(typeof(CharacterSounds), "Fire");
        if (fire is null) return;
        context.Harmony.Patch(fire, prefix: new HarmonyMethod(typeof(ShoddyFirearmsMod), nameof(AllowAnimationSound)));
        context.Log("FSE active. Routing reports to shots and preserving reload clicks.");
        var reported = new HashSet<string>(StringComparer.Ordinal);
        context.AddShotSound((shot, previous) =>
        {
            if (shot.Source != ShotSoundSource.Crossbow || shot.Weapon is not { } id || !Sounds.TryGetValue(id, out var sound))
                return previous;
            if (reported.Add(id)) context.Log($"First shot from {id} uses {sound}");
            return ShotSoundChoice.Play(sound);
        });
    }
}
