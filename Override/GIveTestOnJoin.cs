using Terraria;
using Terraria.ModLoader;
using SummonerVarietyPack.Override.Content.Items.Weapons;

namespace SummonerVarietyPack.Override.Override
{
    public class GiveItemOnJoin : ModPlayer
    {
        public override void OnEnterWorld()
        {
            Player.QuickSpawnItem(Player.GetSource_FromThis(), ModContent.ItemType<Content.Items.Weapons.MythOfMythril>(), 1);
        }
    }
}
