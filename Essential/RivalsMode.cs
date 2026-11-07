using FungleAPI.Api;
using FungleAPI.Extensions;
using FungleAPI.GameModes;
using FungleAPI.GameOver;
using FungleAPI.GameOver.Ends;
using FungleAPI.Role;
using FungleAPI.Translation;
using FungleAPI.Utilities;
using Rivals.Components;
using Rivals.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Essential
{
    public class RivalsMode : NormalGameMode
    {
        public override StringNames GameModeName => TranslationManager.GetStringName("Rivals");
        public override GameModeOptions ModeOptions { get; } = new RivalsOptions();
        public override System.Collections.IEnumerator CoIntroBegin(IntroCutscene introCutscene)
        {
            Logger.GlobalInstance.Info("IntroCutscene :: CoBegin() :: Starting intro cutscene");
            SoundManager.Instance.PlaySound(introCutscene.IntroStinger, loop: false);
            Logger.GlobalInstance.Info("IntroCutscene :: CoBegin() :: Game Mode: Normal");
            introCutscene.LogPlayerRoleData();
            introCutscene.HideAndSeekPanels.SetActive(value: false);
            introCutscene.CrewmateRules.SetActive(value: false);
            introCutscene.ImpostorRules.SetActive(value: false);
            introCutscene.ImpostorName.gameObject.SetActive(value: false);
            introCutscene.ImpostorTitle.gameObject.SetActive(value: false);
            Il2CppSystem.Collections.Generic.List<PlayerControl> list = IntroCutscene.SelectTeamToShow((Func<NetworkedPlayerInfo, bool>)((NetworkedPlayerInfo pcd) => !PlayerControl.LocalPlayer.Data.Role.IsImpostor || pcd.Role.TeamType == PlayerControl.LocalPlayer.Data.Role.TeamType));
            if (list == null || list.Count < 1)
            {
                Logger.GlobalInstance.Error("IntroCutscene :: CoBegin() :: teamToShow is EMPTY or NULL");
            }

            introCutscene.ImpostorText.transform.localScale = Vector3.zero;

            yield return introCutscene.ShowTeam(list, 3f);

            ShipStatus.Instance.StartSFX();
            introCutscene.gameObject.Destroy();
        }
        public override int RequiredPlayerToStart() => 2;
        public override float GetPlayerSpeedMod(PlayerControl pc) => RivalsOptions.General.PlayerSpeed.FloatValue;
        public override float CalculateLightRadius(NetworkedPlayerInfo player, bool airship) => 50;
        public override void SetTaskPanelText(HudManager hudManager)
        {
            foreach (PlayerHealth playerHealth in PlayerHealth.Every)
            {
                hudManager.tasksString.AppendLine($"{playerHealth.player.Data.PlayerName}: {(playerHealth.Health > 0 ? "" : "<color=#ff0000>")}{playerHealth.Health}{(playerHealth.Health > 0 ? "" : "</color>")}");
            }
        }
        public override void SelectRoles(RoleManager roleManager)
        {
            foreach (PlayerControl playerControl in PlayerControl.AllPlayerControls)
            {
                playerControl.RpcSetRole(UnityEngine.Random.RandomRangeInt(0, 2) == 1 ? CustomRoleManager.GetRoleType<BazookaRole>() : CustomRoleManager.GetRoleType<SniperRole>());
            }
        }
        public override void CheckEndCriteria()
        {
            List<PlayerControl> players = PlayerControl.AllPlayerControls.ToSystemList().FindAll(p => !p.Data.IsDead);
            if (players.Count <= 1)
            {
                Manager.RpcEndGame<RivalsVictory>();
            }
        }
        public override bool CanUse(IUsable usable, PlayerControl player) => false;
    }
}
