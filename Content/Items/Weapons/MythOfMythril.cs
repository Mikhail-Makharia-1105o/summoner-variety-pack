using Terraria.ID;
using Terraria.ModLoader;
using YourModName.Content.Projectiles; // Assuming your minion projectile is here

namespace YourModName.Content.Items.Weapons
{
    public class MythOfMythril : SummonWeaponBase
    {
        public MythOfMythril()
        {
            ProjectileType = ModContent.ProjectileType<MythOfMythrilMinion>();
            BuffType = ModContent.BuffType<MythOfMythrilBuff>();
        }

        protected override int DefaultDamage => 45;
        protected override int DefaultManaCost => 12;
    }
}
