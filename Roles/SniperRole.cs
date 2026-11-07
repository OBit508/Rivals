using FungleAPI.Assets.Late;
using FungleAPI.Extensions;
using FungleAPI.Hud;
using FungleAPI.Networking;
using FungleAPI.Role;
using FungleAPI.Teams;
using FungleAPI.Translation;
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
using static UnityEngine.UI.Image;

namespace Rivals.Roles
{
    public class SniperRole : GunHolder, ICustomRole
    {
        public ModdedTeam Team => Team<RivalsTeam>.Instance;
        public StringNames RoleName { get; } = TranslationManager.GetStringName("Sniper");
        public StringNames RoleBlur { get; } = TranslationManager.GetStringName("Você tem uma sniper.");
        public StringNames RoleBlurMed { get; } = TranslationManager.GetStringName("Você tem uma sniper.");
        public StringNames RoleBlurLong { get; } = TranslationManager.GetStringName("Você tem uma sniper.");
        public Color RoleColor { get; } = new Color32(22, 94, 0, byte.MaxValue);
        public RoleConfiguration Configuration => new RoleConfiguration(this) { HideInLobby = true };

        public override LateSprite GunSprite => RivalsAssets.Sniper;
        public override void OnShoot(Vector2 position)
        {
            if (CustomButton<SniperBtn>.Instance.BulletsRemain <= 0) return;

            CustomButton<SniperBtn>.Instance.BulletsRemain--;
            SoundManager.Instance.PlaySound(RivalsAssets.SniperEffect, false, 0.8f);

            PlayerControl playerControl = PlayerControl.AllPlayerControls.FirstOrDefault(p => !p.AmOwner && !p.Data.IsDead && p.clickKillCollider.OverlapPoint(position));

            if (playerControl == null) return;

            Rpc<RpcDamagePlayer>.Instance.Send((80, playerControl), PlayerControl.LocalPlayer);
        }
    }
}
