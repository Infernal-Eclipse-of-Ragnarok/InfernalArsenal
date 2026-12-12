using System;
using InfernalEclipseWeaponsDLC.Content.Items.Weapons.Ranged;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernalEclipseWeaponsDLC.Content.Projectiles.RangedPro
{
    public class DragonPiercerHoldout : ModProjectile
    {
        public override string Texture => "InfernalEclipseWeaponsDLC/Content/Items/Weapons/Ranged/HuntersBow";
        private const int MaxCharge = 120;
        private ref float ChargeTimer => ref Projectile.ai[0];
        private float ChargeProgress => MathHelper.Clamp(ChargeTimer / MaxCharge, 0f, 1f);
        private bool playedTier1Ping = false;
        private bool playedTier2Ping = false;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 50;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead || player.HeldItem.ModItem is not HuntersBow bow)
            {
                Projectile.Kill();
                return;
            }

            if (Main.myPlayer == Projectile.owner && !Main.mouseRight)
            {
                FinishHoldout(player, recoveryTicks: 8);
                return;
            }

            player.heldProj = Projectile.whoAmI;
            player.SetDummyItemTime(2);
            Projectile.timeLeft = 2;

            if (Main.myPlayer == Projectile.owner)
            {
                Vector2 newAim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX);
                if (newAim != Projectile.velocity)
                {
                    Projectile.velocity = newAim;
                    Projectile.netUpdate = true;
                }
            }

            Vector2 aimDir = Projectile.velocity;
            Projectile.rotation = aimDir.ToRotation();
            player.ChangeDir(aimDir.X > 0f ? 1 : -1);

            float holdDistance = MathHelper.Lerp(14f, 8f, ChargeProgress);
            Projectile.Center = player.MountedCenter + aimDir * holdDistance;

            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);
            var drawStretch = ChargeProgress switch
            {
                >= 0.7f => Player.CompositeArmStretchAmount.Quarter,
                >= 0.35f => Player.CompositeArmStretchAmount.ThreeQuarters,
                _ => Player.CompositeArmStretchAmount.Full
            };
            player.SetCompositeArmBack(true, drawStretch, Projectile.rotation - MathHelper.PiOver2);

            ChargeTimer++;
            player.velocity.X *= 0.94f;

            if (ChargeProgress >= 0.45f && !playedTier1Ping)
            {
                playedTier1Ping = true;
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.35f, Volume = 0.75f }, Projectile.Center);
                SpawnChargeRing(Color.Gold);
            }
            else if (ChargeProgress >= 0.85f && !playedTier2Ping)
            {
                playedTier2Ping = true;
                SoundEngine.PlaySound(SoundID.Item73 with { Pitch = -0.1f, Volume = 0.8f }, Projectile.Center);
                SpawnChargeRing(Color.OrangeRed);
            }

            if (Main.rand.NextBool(2))
            {
                Vector2 offset = Main.rand.NextVector2CircularEdge(28f, 28f);
                int dustType = ChargeProgress > 0.7f && Main.rand.NextBool(3) ? DustID.PurpleTorch : DustID.Torch;
                Dust d = Dust.NewDustPerfect(Projectile.Center + offset, dustType, -offset * 0.12f,
                    Scale: MathHelper.Lerp(0.8f, 1.45f, ChargeProgress));
                d.noGravity = true;
            }

            if (ChargeTimer >= MaxCharge)
            {
                FireDragonPiercer(player, bow, aimDir);
                FinishHoldout(player, recoveryTicks: 24);
            }
        }

        private void FireDragonPiercer(Player player, HuntersBow bow, Vector2 aimDir)
        {
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    Projectile.Center,
                    aimDir * 14f,
                    ModContent.ProjectileType<HuntersArrow>(),
                    (int)(Projectile.damage * 1.35f),
                    Projectile.knockBack * 2.5f,
                    player.whoAmI);
            }

            bow.TriggerEmpower(player);
            player.velocity -= aimDir * 5.5f;

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(Projectile.Center, -aimDir, strength: 6f, vibrationCyclesPerSecond: 6f, frames: 14, distanceFalloff: 1000f, uniqueIdentity: FullName));

            SoundEngine.PlaySound(SoundID.Item38 with { Pitch = -0.15f, Volume = 0.85f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Pitch = 0.35f, Volume = 0.5f }, Projectile.Center);

            SpawnMuzzleShockwave(aimDir);
        }

        private void FinishHoldout(Player player, int recoveryTicks)
        {
            player.itemTime = recoveryTicks;
            player.itemAnimation = recoveryTicks;
            Projectile.Kill();
        }

        private void SpawnChargeRing(Color color)
        {
            for (int i = 0; i < 12; i++)
            {
                Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 12f) * 3f;
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.TintableDustLighted, vel, newColor: color, Scale: 1.2f);
                d.noGravity = true;
            }
        }

        private void SpawnMuzzleShockwave(Vector2 aimDir)
        {
            Vector2 muzzlePos = Projectile.Center + aimDir * 14f;
            Vector2 perp = aimDir.RotatedBy(MathHelper.PiOver2);

            for (int i = 0; i < 20; i++)
            {
                float angle = MathHelper.TwoPi * i / 20f;
                Vector2 ringVel = perp * MathF.Cos(angle) * 4.5f + aimDir * MathF.Sin(angle) * 1.2f;
                int dustType = i % 3 == 0 ? DustID.PurpleTorch : DustID.Torch;
                Dust d = Dust.NewDustPerfect(muzzlePos, dustType, ringVel, Scale: 1.5f);
                d.noGravity = true;
            }

            for (int i = 0; i < 10; i++)
            {
                Vector2 burstVel = aimDir.RotatedByRandom(0.35f) * Main.rand.NextFloat(5f, 11f);
                Dust d = Dust.NewDustPerfect(muzzlePos, DustID.GoldFlame, burstVel, Scale: 1.3f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D bowTex = TextureAssets.Projectile[Type].Value;

            int arrowType = ModContent.ProjectileType<HuntersArrow>();
            Main.instance.LoadProjectile(arrowType);
            Texture2D arrowTex = TextureAssets.Projectile[arrowType].Value;

            Vector2 shake = ChargeProgress > 0.6f
                ? Main.rand.NextVector2Circular(1.8f, 1.8f) * ((ChargeProgress - 0.6f) / 0.4f)
                : Vector2.Zero;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + shake;

            Vector2 bowScale = new Vector2(1f + 0.15f * ChargeProgress, 1f - 0.12f * ChargeProgress) * Projectile.scale;

            Color chargeTint = ChargeProgress < 0.5f
                ? Color.Lerp(lightColor, Color.Gold, ChargeProgress * 2f)
                : Color.Lerp(Color.Gold, Color.OrangeRed, (ChargeProgress - 0.5f) * 2f);

            SpriteEffects flip = player.direction == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;

            Main.EntitySpriteDraw(bowTex, drawPos, null, chargeTint, Projectile.rotation, bowTex.Size() * 0.5f, bowScale, flip, 0);

            Vector2 arrowOrigin = new Vector2(0f, arrowTex.Height * 0.5f);
            Vector2 nockPos = drawPos + Projectile.velocity * MathHelper.Lerp(-6f, -18f, ChargeProgress);
            Color arrowColor = Color.Lerp(lightColor, Color.White, ChargeProgress);

            Main.EntitySpriteDraw(arrowTex, nockPos, null, arrowColor, Projectile.rotation, arrowOrigin, Projectile.scale / 1.25f, SpriteEffects.None, 0);

            return false;
        }
    }
}
