using FungleAPI.Base.Rpc;
using FungleAPI.Networking;
using FungleAPI.Utilities;
using Hazel;
using InnerNet;
using Rivals.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Networking
{
    internal class RpcSpawnBazookaProjectile : AdvancedRpc<(Vector2 position, Vector2 target), PlayerControl>
    {
        public override void Write(MessageWriter messageWriter, (Vector2 position, Vector2 target) data)
        {
            messageWriter.WriteVector2(data.position);
            messageWriter.WriteVector2(data.target);
        }
        public override void Handle(PlayerControl innerNetObject, MessageReader messageReader)
        { 
            if (innerNetObject.Data.Role.Is(out BazookaRole bazookaRole))
            {
                Vector2 position = messageReader.ReadVector2();
                Vector2 target = messageReader.ReadVector2();
                bazookaRole.CreateMissel(position, target);
            }
        }
    }
}
