using FungleAPI.GameOver;
using FungleAPI.GameOver.Ends;
using FungleAPI.Teams;
using FungleAPI.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Essential
{
    public class RivalsTeam : ModdedTeam
    {
        public override StringNames TeamName => TranslationManager.GetStringName("Rivales");
        public override StringNames PluralName => TeamName;
        public override Color TeamColor { get; } = new Color32(22, 94, 0, byte.MaxValue);
        public override string VictoryText => string.Empty;
        public override bool KnowMembers => false;
        public override void CallGameOver(GameManager gameManager) => gameManager.RpcEndGame<RivalsVictory>();
        public override bool HideInLobby => true;
    }
}
