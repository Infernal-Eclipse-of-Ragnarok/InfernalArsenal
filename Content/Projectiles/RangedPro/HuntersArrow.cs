using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernalEclipseWeaponsDLC.Content.Projectiles.RangedPro
{
    public class HuntersArrow : ModProjectile
    {
        private const string TrailShaderPath = "InfernalEclipseWeaponsDLC/Assets/Effects/DragonPiercerTrail";
        private static Asset<Effect> _trailShader;

        private ref float DistanceTraveled => ref Projectile.ai[0];
        private ref float DrillTimer => ref Projectile.ai[1];
        private float cruiseSpeed = 0f;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;

            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 180;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.arrow = true;
        }

        public override void AI()
        {
            if (cruiseSpeed == 0f)
                cruiseSpeed = Projectile.velocity.Length();

            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            Projectile.rotation = dir.ToRotation();

            if (DrillTimer > 0f)
            {
                DrillTimer--;
                Projectile.velocity = dir * (cruiseSpeed * 0.25f);
            }
            else
            {
                float currentSpeed = Projectile.velocity.Length();
                float nextSpeed = MathHelper.Lerp(currentSpeed, cruiseSpeed, 0.28f);
                Projectile.velocity = dir * nextSpeed;
            }

            DistanceTraveled += Projectile.velocity.Length();
            Lighting.AddLight(Projectile.Center, 0.95f, 0.35f, 0.45f);

            Vector2 tailPos = Projectile.Center - dir * 18f;
            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool(3) ? DustID.PurpleTorch : DustID.Torch;
                Dust d = Dust.NewDustPerfect(
                    tailPos + Main.rand.NextVector2Circular(4f, 4f),
                    dustType,
                    -dir * Main.rand.NextFloat(2.5f, 5.5f) + Main.rand.NextVector2Circular(1.2f, 1.2f),
                    Scale: Main.rand.NextFloat(1.0f, 1.5f));
                d.noGravity = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            float length = 100 * Projectile.scale;

            Vector2 start = Projectile.Center - direction * (length * 0.5f);
            Vector2 end = Projectile.Center + direction * (length * 0.5f);

            float collisionPoint = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                start,
                end,
                Projectile.height * Projectile.scale,
                ref collisionPoint
            );
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            DrillTimer = 8f;

            SoundEngine.PlaySound(
                SoundID.Item14 with { Volume = 0.25f, Pitch = 0.55f, PitchVariance = 0.2f },
                Projectile.Center);

            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < 6; i++)
            {
                int dustType = i % 3 == 0 ? DustID.PurpleTorch : DustID.Torch;
                Vector2 sparkVel = -dir.RotatedByRandom(0.9f) * Main.rand.NextFloat(3f, 7f);
                Dust d = Dust.NewDustPerfect(Projectile.Center, dustType, sparkVel, Scale: 1.3f);
                d.noGravity = true;
            }

            Projectile.damage -= Projectile.damage / 20;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.55f, Pitch = 0.25f }, Projectile.Center);
            for (int i = 0; i < 16; i++)
            {
                int dustType = i % 3 == 0 ? DustID.PurpleTorch : DustID.Torch;
                Dust d = Dust.NewDustPerfect(
                    Projectile.Center,
                    dustType,
                    Main.rand.NextVector2Circular(6f, 6f),
                    Scale: 1.5f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D arrowTex = TextureAssets.Projectile[Type].Value;
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            float drillIntensity = MathHelper.Clamp(DrillTimer / 8f, 0f, 1f);
            float trailLength = MathHelper.Min(DistanceTraveled, 190f) + drillIntensity * 20f;
            float trailWidth = MathHelper.Lerp(26f, 38f, drillIntensity);

            if (trailLength > 4f)
            {
                _trailShader ??= ModContent.Request<Effect>(TrailShaderPath, AssetRequestMode.ImmediateLoad);
                Effect shader = _trailShader.Value;
                SpriteBatch sb = Main.spriteBatch;
                Texture2D pixel = TextureAssets.MagicPixel.Value;

                shader.Parameters["uTime"]?.SetValue(Main.GlobalTimeWrappedHourly);
                shader.Parameters["uDrillIntensity"]?.SetValue(drillIntensity);
                shader.Parameters["uCoreColor"]?.SetValue(new Color(255, 240, 170).ToVector4());
                shader.Parameters["uMidColor"]?.SetValue(Color.OrangeRed.ToVector4());
                shader.Parameters["uEdgeColor"]?.SetValue(new Color(160, 35, 255).ToVector4());

                sb.End();
                sb.Begin(
                    SpriteSortMode.Immediate,
                    BlendState.Additive,
                    SamplerState.LinearClamp,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    shader,
                    Main.GameViewMatrix.TransformationMatrix);

                Vector2 tailAnchor = Projectile.Center - dir * 14f - Main.screenPosition;
                Vector2 origin = new Vector2(pixel.Width, pixel.Height * 0.5f);
                Vector2 scale = new Vector2(trailLength / pixel.Width, trailWidth / pixel.Height);

                sb.Draw(pixel, tailAnchor, null, Color.White, Projectile.rotation, origin, scale, SpriteEffects.None, 0f);

                sb.End();
                sb.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    Main.DefaultSamplerState,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    null,
                    Main.GameViewMatrix.TransformationMatrix);
            }

            Main.EntitySpriteDraw(
                arrowTex,
                Projectile.Center - Main.screenPosition,
                null,
                Color.White,
                Projectile.rotation,
                arrowTex.Size() * 0.5f,
                Projectile.scale,
                SpriteEffects.None,
                0);

            return false;
        }
    }
}
