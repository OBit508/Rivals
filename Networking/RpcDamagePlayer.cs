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
    internal class RpcDamagePlayer : AdvancedRpc<(int damage, PlayerControl target)>
    {
        public override void Write(MessageWriter messageWriter, (int damage, PlayerControl target) data)
        {
            messageWriter.WritePacked(data.damage);
            messageWriter.WritePlayer(data.target);
            data.target.GetComponent<PlayerHealth>().Health -= data.damage;
        }
        public override void Handle(MessageReader messageReader)
        {
            int damage = messageReader.ReadPackedInt32();
            messageReader.ReadPlayer().GetComponent<PlayerHealth>().Health -= damage;
        }
    }
}
