using InfernalEclipseWeaponsDLC.Content.Projectiles.RangedPro;
using InfernalEclipseWeaponsDLC.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace InfernalEclipseWeaponsDLC.Content.Items.Weapons.Ranged
{
    public class HuntersBow : ModItem
    {
        private int combostep = 0; // 0 = 1 arrow, 1 = 2 arrows, 2 = 3 arrows, 3 = 5-arrow Power Shot (Empowered only)
        private int comboResetTimer = 0;
        private int empoweredTimer = 0;
        public bool IsEmpowered => empoweredTimer > 0;
        private int coatingID = 0;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 50;
            Item.DamageType = DamageClass.Ranged;
            Item.damage = 38;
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
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 1);
            Item.ArmorPenetration = 10;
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

            coatingID++;

            if (coatingID >= 3)
                coatingID = 0;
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
                    (int)(damage * 1.5f),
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

            player.PickAmmo(player.HeldItem, out int projID, out float shootSpeed, out int ammoDamage, out float kb, out var ammoID, false);

            //arrowDamage includes wooden arrow damage, so Hunter arrows deal 15 at base
            int arrowDamage = projID != 1 ? damage : damage += 10;
            int finalDamage = IsEmpowered ? (int)(arrowDamage * 1.25f) : arrowDamage;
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

                if (projID != 1)
                {
                    Projectile.NewProjectile(
                    source,
                    position,
                    shootVelocity,
                    projID,
                    finalDamage,
                    finalKnockback,
                    player.whoAmI,
                    ai0: IsEmpowered ? 1f : 0f);
                }
                else
                {
                    Projectile.NewProjectile(
                    source,
                    position,
                    shootVelocity,
                    customArrowType,
                    finalDamage,
                    finalKnockback,
                    player.whoAmI,
                    ai0: IsEmpowered ? 1f : 0f,
                    ai1: coatingID);
                }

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
            recipe.AddRecipeGroup(ArsenalRecipeSystem.Titanium, 5);
            recipe.AddIngredient(ItemID.Bone, 30);
            recipe.AddIngredient(ItemID.FossilOre, 15);
            recipe.AddIngredient(ItemID.SoulofFright, 20);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.IsKeyDown(Keys.LeftShift))
            {
                TooltipLine line5 = new(Mod, "DedicatedItem", $"{Language.GetTextValue("Mods.InfernalEclipseWeaponsDLC.ItemTooltip.DedTo", Language.GetTextValue("Mods.InfernalEclipseWeaponsDLC.ItemTooltip.Dedicated.Yeetus"))}\n{Language.GetTextValue("Mods.InfernalEclipseWeaponsDLC.ItemTooltip.Donor")}");
                line5.OverrideColor = new Color(196, 35, 44);
                tooltips.Add(line5);
            }
            else
            {
                TooltipLine line5 = new(Mod, "DedicatedItem", Language.GetTextValue("Mods.InfernalEclipseWeaponsDLC.ItemTooltip.Donor"));
                line5.OverrideColor = new Color(196, 35, 44);
                tooltips.Add(line5);
            }
        }
    }
}
