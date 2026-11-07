using FungleAPI.Base.Rpc;
using FungleAPI.Utilities;
using Hazel;
using Rivals.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rivals.Networking
{
    internal class RpcUpdateGunEnabled : AdvancedRpc<bool, PlayerControl>
    {
        public override void Write(MessageWriter messageWriter, bool data)
        {
            messageWriter.Write(data);
        }
        public override void Handle(PlayerControl innerNetObject, MessageReader messageReader)
        {
            if (innerNetObject.Data.Role.Is(out GunHolder gunHolder))
            {
                gunHolder.GunEnabled = messageReader.ReadBoolean();
            }
        }
    }
}
