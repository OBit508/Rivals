using FungleAPI.Extensions;
using FungleAPI.GameOver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Essential
{
    public class RivalsVictory : BaseGameOver
    {
        public CachedPlayerData Winner;
        public override string WinText => Winner == null ? "Nenhum vencedor" : $"Vitória de {Winner.PlayerName}";
        public override Color NameColor => new Color32(22, 94, 0, byte.MaxValue);
        public override Color BackgroundColor => NameColor;
        public override void SetWinners()
        {
            Winners.Clear();
            Winner = null;

            foreach (NetworkedPlayerInfo networkedPlayerInfo in GameData.Instance.AllPlayers.FindAll(n => !n.IsDead && n.Object != null))
            {
                Winners.Add(new CachedPlayerData(networkedPlayerInfo));
            }

            if (Winners.Count > 0)
            {
                Winner = Winners[0];
            }
        }
    }
}
