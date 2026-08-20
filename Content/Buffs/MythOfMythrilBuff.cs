    using Terraria;
    using Terraria.ID;
    using Terraria.ModLoader;
    using Microsoft.Xna.Framework;
    using SummonerVarietyPack.Override.Content.Projectiles.Minions;

namespace SummonerVarietyPack.Override.Content.Buffs
{
    public class MythOfMythrilBuff : ModBuff 
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            Item.description = "Pierced by the cursed gaze";
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<Projectiles.Minions.MythOfMythrilMinion>()] > 0)
            {
                player.buffTime[buffIndex] = 100000;
                return;
            }

            player.DelBuff(buffIndex);
            buffIndex--;
        }
    }
}
