using FungleAPI.Base.Rpc;
using FungleAPI.Networking;
using FungleAPI.Utilities;
using Hazel;
using Rivals.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Networking
{
    internal class RpcUpdateGunRotation : AdvancedRpc<float, PlayerControl>
    {
        public override void Write(MessageWriter messageWriter, float data)
        {
            messageWriter.Write(data);
        }
        public override void Handle(PlayerControl innerNetObject, MessageReader messageReader)
        {
            if (innerNetObject.Data.Role.Is(out GunHolder gunHolder))
            {
                gunHolder.TargetRotation = messageReader.ReadSingle();
            }
        }
    }
}
