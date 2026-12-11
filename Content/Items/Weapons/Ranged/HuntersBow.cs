using InfernalEclipseWeaponsDLC.Content.Projectiles.RangedPro;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernalEclipseWeaponsDLC.Content.Items.Weapons.Ranged
{
    public class HuntersBow : ModItem
    {
        private int combostep = 0; // 0 = 1 arrow, 1 = 2 arrows, 2 = 3 arrows, 3 = 5-arrow Power Shot (Empowered only)
        private int comboResetTimer = 0;
        private int empoweredTimer = 0;
        public bool IsEmpowered => empoweredTimer > 0;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 50;
            Item.DamageType = DamageClass.Ranged;
            Item.damage = 28;
            Item.knockBack = 2.5f;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 16f;
            Item.UseSound = SoundID.Item5;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override Vector2? HoldoutOffset() => new Vector2(-2f, 0);
        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<DragonPiercerHoldout>()] > 0)
                return false;

            if (player.altFunctionUse == 2)
            {
                Item.noUseGraphic = true;
                Item.autoReuse = false;
                Item.UseSound = null;
            }
            else
            {
                Item.noUseGraphic = false;
                Item.autoReuse = true;
                Item.UseSound = SoundID.Item5;
            }

            return base.CanUseItem(player);
        }

        public override float UseSpeedMultiplier(Player player)
        {
            if (IsEmpowered && player.altFunctionUse != 2)
                return 1.25f;

            return 1f;
        }

        public void TriggerEmpower(Player player)
        {
            empoweredTimer = 600;
            //CombatText.NewText(player.getRect(), Color.OrangeRed, "Empowered!"); 
            //removed becuase lowkey looks bad, maybe see if akira can add to cal cooldown rack
        }

        public override void UpdateInventory(Player player)
        {
            if (comboResetTimer > 0)
            {
                comboResetTimer--;

                if (comboResetTimer == 0)
                    combostep = 0;
            }

            if (empoweredTimer > 0)
            {
                empoweredTimer--;
                if (player.HeldItem == Item && Main.rand.NextBool(3))
                {
                    int dustType = Main.rand.NextBool(3) ? DustID.PurpleTorch : DustID.GoldFlame;
                    Dust d = Dust.NewDustDirect(player.position, player.width, player.height, dustType, Scale: 1.1f);
                    d.noGravity = true;
                    d.velocity *= 0.4f;
                }
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(
                    source,
                    player.MountedCenter,
                    velocity.SafeNormalize(Vector2.UnitX),
                    ModContent.ProjectileType<DragonPiercerHoldout>(),
                    damage,
                    knockback,
                    player.whoAmI);
                return false;
            }

            if (!IsEmpowered && combostep >= 3)
                combostep = 0;

            bool isPowerShot = IsEmpowered && combostep == 3;
            int arrowCount = isPowerShot ? 5 : combostep + 1;

            float halfSpread;
            if (isPowerShot)
                halfSpread = MathHelper.ToRadians(21f);
            else if (IsEmpowered && combostep == 2)
                halfSpread = MathHelper.ToRadians(4.5f);
            else
                halfSpread = MathHelper.ToRadians(4f * combostep);

            int finalDamage = IsEmpowered ? (int)(damage * 1.25f) : damage;
            float finalKnockback = isPowerShot ? knockback * 1.4f : knockback;
            Vector2 baseVelocity = IsEmpowered ? velocity * 1.15f : velocity;

            int customArrowType = ModContent.ProjectileType<HuntersComboArrow>();

            for (int i = 0; i < arrowCount; i++)
            {
                float angleOffset = 0f;
                if (arrowCount > 1)
                {
                    float t = i / (float)(arrowCount - 1);
                    angleOffset = MathHelper.Lerp(-halfSpread, halfSpread, t);
                }

                Vector2 shootVelocity = baseVelocity.RotatedBy(angleOffset);

                Projectile.NewProjectile(
                    source,
                    position,
                    shootVelocity,
                    customArrowType,
                    finalDamage,
                    finalKnockback,
                    player.whoAmI,
                    ai0: IsEmpowered ? 1f : 0f);

                if (IsEmpowered)
                {
                    int dustType = isPowerShot ? DustID.GoldFlame : DustID.Torch;
                    Dust d = Dust.NewDustPerfect(position, dustType, shootVelocity * 0.25f, Scale: isPowerShot ? 1.5f : 1.1f);
                    d.noGravity = true;
                }
            }

            if (isPowerShot)
                SoundEngine.PlaySound(SoundID.Item38 with { Pitch = 0.25f, Volume = 0.55f }, position);

            int maxSteps = IsEmpowered ? 4 : 3;
            combostep = (combostep + 1) % maxSteps;
            comboResetTimer = 90;

            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bone, 30);
            recipe.AddIngredient(ItemID.FossilOre, 15);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
