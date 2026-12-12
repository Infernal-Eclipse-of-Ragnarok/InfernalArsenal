using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Empowerments;

namespace InfernalEclipseWeaponsDLC.Content.Projectiles.RangedPro
{
    public class HuntersComboArrow : ModProjectile
    {
        public override string Texture => "InfernalEclipseWeaponsDLC/Content/Projectiles/RangedPro/HuntersArrow";

        private bool IsEmpowered => Projectile.ai[0] == 1f;
        private int CoatingID => (int)Projectile.ai[1];
        private int CloseRangeDamage;
        private bool CloseRangeLeft = false;

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.arrow = true;

            Projectile.scale = 0.75f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (CoatingID == 0)
            {
                CloseRangeDamage = (int)MathF.Round(Projectile.damage * 0.2f);
                Projectile.damage += CloseRangeDamage;
            }
            base.OnSpawn(source);
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (IsEmpowered)
            {
                Lighting.AddLight(Projectile.Center, 0.55f, 0.25f, 0.1f);

                if (Main.rand.NextBool(3))
                {
                    Vector2 tailPos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.UnitX) * 16f;
                    Dust d = Dust.NewDustPerfect(tailPos, DustID.Torch, -Projectile.velocity * 0.15f, Scale: 0.95f);
                    d.noGravity = true;
                }
            }

            if (CoatingID == 0 && Projectile.timeLeft < 225 && CloseRangeLeft == false)
            {
                Projectile.damage -= CloseRangeDamage;
                CloseRangeLeft = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (CoatingID == 1)
            {
                target.AddBuff(ModContent.BuffType<Stunned>(), 30);
            }
            else if (CoatingID == 2)
            {
                target.AddBuff(BuffID.Venom, 120);
            }

            base.OnHitNPC(target, hit, damageDone);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);

            int dustType = IsEmpowered ? DustID.Torch : DustID.Smoke;
            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustPerfect(
                    Projectile.Center,
                    dustType,
                    -Projectile.velocity.RotatedByRandom(0.6f) * 0.2f,
                    Scale: IsEmpowered ? 1.1f : 0.85f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            if (IsEmpowered)
            {
                Texture2D pixel = TextureAssets.MagicPixel.Value;
                Rectangle onePixel = new Rectangle(0, 0, 1, 1);
                Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);

                Main.EntitySpriteDraw(
                    pixel,
                    drawPos - dir * 12f,
                    onePixel,
                    (Color.OrangeRed with { A = 0 }) * 0.65f,
                    Projectile.rotation,
                    new Vector2(1f, 0.5f),
                    new Vector2(28f, 5f),
                    SpriteEffects.None,
                    0);
            }

            Color coatingColor = Color.White;

            if (CoatingID == 1)
            {
                coatingColor = Color.Khaki;
            }
            else if (CoatingID == 2)
            {
                coatingColor = Color.Plum;
            }

            Color arrowColor = IsEmpowered ? Color.Lerp(lightColor, coatingColor, 0.65f) : coatingColor;

            Main.EntitySpriteDraw(
                tex,
                drawPos,
                null,
                arrowColor,
                Projectile.rotation,
                new Vector2(tex.Width * 1f, tex.Height * 0.5f),
                Projectile.scale,
                SpriteEffects.None,
                0);

            return false;
        }
    }
}
