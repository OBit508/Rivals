using FungleAPI.Components;
using FungleAPI.GameModes;
using FungleAPI.Player;
using Rivals.Essential;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Components
{
    public class PlayerHealth : PlayerComponent
    {
        public static List<PlayerHealth> Every = new List<PlayerHealth>();
        public int Health = 100;
        public float RegenTimer = 2.5f;
        public void Start()
        {
            Every.Add(this);
        }
        public void OnDestroy()
        {
            Every.Remove(this);
        }
        public void FixedUpdate()
        {
            if (player.Data == null || LobbyBehaviour.Instance != null) return;

            if (AmongUsClient.Instance.NetworkMode == NetworkModes.FreePlay || GameModeManager.GetCurrentGameMode() is RivalsMode)
            {
                if (!player.Data.IsDead)
                {
                    if (Health <= 0)
                    {
                        player.CustomMurderPlayer(player, MurderResultFlags.Succeeded, false, true, false, false, true);
                        return;
                    }

                    RegenTimer -= Time.fixedDeltaTime;
                    if (RegenTimer <= 0)
                    {
                        Health += RivalsOptions.General.RegenHealth.IntValue;
                        if (Health > 100)
                        {
                            Health = 100;
                        }
                        RegenTimer = RivalsOptions.General.RegenSpeed.FloatValue;
                    }
                }
                player.cosmetics.nameText.text = $"Vida: {Health}\n{player.Data.PlayerName}";
            }
        }
    }
}
