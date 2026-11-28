using InfernalEclipseWeaponsDLC.Core.NewFolder;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Rarities;

namespace InfernalEclipseWeaponsDLC.Content.Items.Accessories.Rogue
{
    [JITWhenModsEnabled("ThoriumMod")]
    [ExtendsFromMod("ThoriumMod")]
    public class TheCompleteSet : ThoriumItem
    {
        public override void SetDefaults()
        {
            isThrower = true;
            Item.width = 40;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 25);
            Item.rare = DonatorRarity.Get(ModContent.RarityType<BloodOrangeRarity>());
            Item.accessory = true;
            isCheat = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Throwing) += 0.1f;
            player.ThrownVelocity += 0.1f;
            player.GetModPlayer<InfernalWeaponsPlayer>().completeSet = true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int duplicationPercent = ModLoader.HasMod("RagnarokMod") ? 20 : 30;

            string duplicationTooltip = this.GetLocalization("DuplicationTooltip").Format(duplicationPercent);

            foreach (TooltipLine line in tooltips)
            {
                if (line.Mod == "Terraria" && line.Text.Contains("[TEMP]"))
                {
                    line.Text = line.Text.Replace("[TEMP]", duplicationTooltip);
                    break;
                }
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                                .AddIngredient<ThrowingGuide>()
                                .AddIngredient<ThrowingGuideVolume2>()
                                .AddIngredient<ThrowingGuideVolume3>()
                                .AddIngredient<OceanEssence>()
                                .AddIngredient<InfernoEssence>()
                                .AddIngredient<DeathEssence>()
                                .AddTile(TileID.TinkerersWorkbench);

            if (ModLoader.TryGetMod("InfernalEclipseAPI", out Mod IEoR))
            {
                recipe.AddIngredient(IEoR.Find<ModItem>("AlloyofEden"));
            }
            else if (ModLoader.TryGetMod("CalamityMod", out Mod cal))
            {
                recipe.AddIngredient(cal.Find<ModItem>("ShadowspecBar"));
            }

            recipe.Register();
         }
    }
}
