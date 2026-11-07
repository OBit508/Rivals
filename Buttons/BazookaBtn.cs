using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using FungleAPI.Api;
using FungleAPI.Base.Buttons;
using FungleAPI.Components;
using FungleAPI.Hud;
using FungleAPI.ModCompatibility.MiraSupport;
using FungleAPI.Networking;
using FungleAPI.Utilities;
using Rivals.Essential;
using Rivals.Networking;
using Rivals.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Buttons
{
    public class BazookaBtn : RoleButton<BazookaRole>
    {
        public override float Cooldown => 1;
        public override string OverrideText => "Mostrar";
        public override Color32 TextOutlineColor { get; } = new Color32(22, 94, 0, byte.MaxValue);
        public override Sprite ButtonSprite => RivalsAssets.BazookaBtn;

        public int BulletsRemain = 1;
        public float BulletTimer = 2;

        public override void Reset(bool changeRole = false)
        {
            base.Reset(changeRole);
            BulletTimer = RivalsOptions.General.BazookaRecharge.FloatValue;
        }
        public override void OnClick()
        {
            Role.GunEnabled = !Role.GunEnabled;

            Button.OverrideText(Role.GunEnabled ? "Esconder" : "Mostrar");

            Rpc<RpcUpdateGunEnabled>.Instance.Send(Role.GunEnabled, Player);
        }
        public override void Update()
        {
            base.Update();
            if (BulletsRemain <= 0)
            {
                BulletTimer -= Time.deltaTime;
                if (BulletTimer <= 0)
                {
                    BulletsRemain++;
                    BulletTimer = RivalsOptions.General.BazookaRecharge.FloatValue;
                }
            }
            Button.SetUsesRemaining(BulletsRemain);
        }
        public override void CreateButton()
        {
            base.CreateButton();
            Button.usesRemainingSprite.gameObject.SetActive(false);
            Button.SetUsesRemaining(BulletsRemain);
        }
    }
}
