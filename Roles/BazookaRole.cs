using FungleAPI.Api;
using FungleAPI.Assets.Late;
using FungleAPI.Base.Roles;
using FungleAPI.Hud;
using FungleAPI.Networking;
using FungleAPI.Role;
using FungleAPI.Teams;
using FungleAPI.Translation;
using FungleAPI.Utilities;
using Rivals.Buttons;
using Rivals.Components;
using Rivals.Essential;
using Rivals.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Roles
{
    public class BazookaRole : GunHolder, ICustomRole
    {
        public ModdedTeam Team => Team<RivalsTeam>.Instance;
        public StringNames RoleName { get; } = TranslationManager.GetStringName("Bazuca");
        public StringNames RoleBlur { get; } = TranslationManager.GetStringName("Você tem uma bazuca.");
        public StringNames RoleBlurMed { get; } = TranslationManager.GetStringName("Você tem uma bazuca.");
        public StringNames RoleBlurLong { get; } = TranslationManager.GetStringName("Você tem uma bazuca.");
        public Color RoleColor { get; } = new Color32(22, 94, 0, byte.MaxValue);
        public RoleConfiguration Configuration => new RoleConfiguration(this) { HideInLobby = true };

        public override LateSprite GunSprite => RivalsAssets.Bazooka;
        public override void OnShoot(Vector2 position)
        {
            if (CustomButton<BazookaBtn>.Instance.BulletsRemain <= 0) return;

            CustomButton<BazookaBtn>.Instance.BulletsRemain--;
            SoundManager.Instance.PlaySound(RivalsAssets.BazookaEffect, false, 0.8f);
            CreateMissel(Player.transform.position, position);
            Rpc<RpcSpawnBazookaProjectile>.Instance.Send((Player.transform.position, position), Player);
        }
        public void CreateMissel(Vector2 position, Vector2 target)
        {
            BazookaMissel bazookaMissel = new GameObject("Projectile") { transform = { position = position } }.AddComponent<BazookaMissel>();
            bazookaMissel.Target = target;
            bazookaMissel.Owner = Player;

            bazookaMissel.gameObject.AddComponent<SpriteRenderer>().sprite = RivalsAssets.BazookaProjectile;
        }
    }
}
