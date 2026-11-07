using FungleAPI.Assets.Late;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rivals.Essential
{
    public static class RivalsAssets
    {
        public static LateSprite Bazooka = new LateSprite("Rivals.Assets.bazooka.png", 150);
        public static LateSprite Sniper = new LateSprite("Rivals.Assets.sniper.png", 150);
        public static LateSprite BazookaBtn = new LateSprite("Rivals.Assets.bazookaBtn.png", 170);
        public static LateSprite SniperBtn = new LateSprite("Rivals.Assets.sniperBtn.png", 170);
        public static LateSprite BazookaProjectile = new LateSprite("Rivals.Assets.bazookaProjectile.png", 100);

        public static LateGIF Explosion = new LateGIF("Rivals.Assets.explosion.gif", 100, false);

        public static LateAudio BazookaEffect = new LateAudio("Rivals.Assets.bazookaEffect.wav");
        public static LateAudio SniperEffect = new LateAudio("Rivals.Assets.sniperEffect.wav");
        public static LateAudio ExplosionEffect = new LateAudio("Rivals.Assets.explosionEffect.wav");
    }
}
