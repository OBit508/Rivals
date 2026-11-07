using FungleAPI.Base.Rpc;
using FungleAPI.Networking;
using Hazel;
using InnerNet;
using Rivals.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rivals.Networking
{
    internal class RpcDamagePlayers : AdvancedRpc<(int damage, IEnumerable<PlayerControl> targets)>
    {
        public override void Write(MessageWriter messageWriter, (int damage, IEnumerable<PlayerControl> targets) data)
        {
            messageWriter.WritePacked(data.damage);
            messageWriter.WritePacked(data.targets.Count());
            foreach (PlayerControl playerControl in data.targets)
            {
                messageWriter.WritePlayer(playerControl);
                playerControl.GetComponent<PlayerHealth>().Health -= data.damage;
            }
        }
        public override void Handle(MessageReader messageReader)
        {
            int damage = messageReader.ReadPackedInt32();
            int count = messageReader.ReadPackedInt32();
            for (int i = 0; i < damage; i++)
            {
                messageReader.ReadPlayer().GetComponent<PlayerHealth>().Health -= damage;
            }
        }
    }
}
