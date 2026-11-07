using FungleAPI.GameModes;
using FungleAPI.GameOptions;
using FungleAPI.GameOptions.Options;
using FungleAPI.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rivals.Essential
{
    public class RivalsOptions : GameModeOptions
    {
        public class General : SettingsGroup
        {
            public override StringNames GroupName => TranslationManager.GetStringName("Geral");
            public static ModdedNumberOption PlayerSpeed = new ModdedNumberOption("Ritmo do jogador", 1.75f, 0.5f, 3, 0.25f, null, false, NumberSuffixes.Multiplier);

            public static ModdedNumberOption RegenSpeed = new ModdedNumberOption("Tempo da regeneração", 3, 0.5f, 5, 0.25f);
            public static ModdedNumberOption RegenHealth = new ModdedNumberOption("Vida regenerada", 5, 1, 20, 1, null, false, NumberSuffixes.None);

            public static ModdedNumberOption BazookaDamage = new ModdedNumberOption("Dano da bazuca", 70, 1, 100, 1, null, false, NumberSuffixes.None);
            public static ModdedNumberOption BazookaRecharge = new ModdedNumberOption("Recarga da bazuca", 2.5f, 0.3f, 30, 0.1f);
        }
    }
}
