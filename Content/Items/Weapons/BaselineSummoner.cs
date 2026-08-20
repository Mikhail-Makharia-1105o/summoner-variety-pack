using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace YourModName.Content.Items.Weapons
{
    public abstract class SummonWeaponBase : ModItem
    {
        protected int ProjectileType { get; set; } = ProjectileID.None;
        protected int BuffType { get; set; } = BuffID.None;

        protected virtual int DefaultDamage => 10;
        protected virtual float DefaultKnockback => 1f;
        protected virtual int DefaultManaCost => 10;
        protected virtual int DefaultUseTime => 36;
        protected virtual bool DefaultShootsProjectile => true;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true; 
            ItemID.Sets.LockOnIgnoresCollision[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = DefaultDamage;
            Item.knockBack = DefaultKnockback;
            Item.mana = DefaultManaCost;
            Item.useTime = DefaultUseTime;
            Item.useAnimation = DefaultUseTime;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.DamageType = DamageClass.Summon;
            Item.shootSpeed = 10f;
            Item.UseSound = SoundID.Item44;

            if (DefaultShootsProjectile && ProjectileType != ProjectileID.None)
            {
                Item.shoot = ProjectileType;
            }

            if (BuffType != BuffID.None)
            {
                Item.buffTime = 3600;
            }
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (BuffType != BuffID.None)
            {
                player.AddBuff(BuffType, 3600);
            }
            
            position = Main.MouseWorld;
        }

        public override bool CanUseItem(Player player)
        {
            if (BuffType == BuffID.None) 
                return true;

            return player.ownedProjectileCounts[ProjectileType] < player.maxMinions;
        }
    }
}
