using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Thrower;

namespace InfernalEclipseWeaponsDLC.Utilities
{
    [JITWhenModsEnabled("ThoriumMod")]
    [ExtendsFromMod("ThoriumMod")]
    internal class ThoriumHelper
    {
        public static bool IsStrangeSkullToggled() => ThoriumConfigServer.Instance.donatorWeapons.toggleStrangeSkull;

        public static bool IsProjFromThrowerTechnique(Projectile proj) => proj.type == ModContent.ProjectileType<BloodLotusPro>() || proj.type == ModContent.ProjectileType<CobraBitePro>() || proj.type == ModContent.ProjectileType<HiddenBladePro>() || proj.type == ModContent.ProjectileType<PaperExplosivePro>() || proj.type == ModContent.ProjectileType<PaperExplosivePro2>() || proj.type == ModContent.ProjectileType<ShadowClonePro2>();
    }

    [JITWhenModsEnabled("ThoriumRework")]
    [ExtendsFromMod("ThoriumRework")]
    internal class HelheimHelper
    {
        public static bool hasLoudenerEquiped(Player player) => player.GetModPlayer<ThoriumRework.ThoriumPlayer>().loudener;
    }
}
