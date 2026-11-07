using BepInEx.Unity.IL2CPP.Utils.Collections;
using FungleAPI.Components;
using FungleAPI.Extensions;
using FungleAPI.Networking;
using FungleAPI.Player;
using Rivals.Essential;
using Rivals.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Components
{
    [FungleAPI.Attributes.RegisterTypeInIl2Cpp]
    public class BazookaMissel : MonoBehaviour
    {
        public PlayerControl Owner;
        public Vector2 Target;
        public void Start()
        {
            transform.LookAt2d(Target);
        }
        public void FixedUpdate()
        {
            transform.position = Vector2.MoveTowards(transform.position, Target, Time.fixedDeltaTime * 12);
            if (Vector2.Distance(transform.position, Target) <= 0.1f)
            {
                GIFAnimator gIFAnimator = new GameObject("Explosion") { transform = { position = transform.position, localScale = Vector3.one * 1.5f } }.AddComponent<GIFAnimator>();
                gIFAnimator.GIF = RivalsAssets.Explosion;
                gIFAnimator.Play();

                AudioSource audioSource = gIFAnimator.gameObject.AddComponent<AudioSource>();
                audioSource.clip = RivalsAssets.ExplosionEffect;
                audioSource.spatialBlend = (Vector2.Distance(PlayerControl.LocalPlayer.transform.position, transform.position) > 1.5f) ? 1 : 0;
                audioSource.Play();

                System.Collections.IEnumerator WaitFor()
                {
                    while (!gIFAnimator.Stoped) yield return null;

                    gIFAnimator.GetComponent<MeshRenderer>().enabled = false;

                    while (audioSource.isPlaying) yield return null;

                    audioSource.gameObject.Destroy();
                }

                if (AmongUsClient.Instance.AmHost)
                {
                    Rpc<RpcDamagePlayers>.Instance.Send((RivalsOptions.General.BazookaDamage.IntValue, PlayerControl.AllPlayerControls.ToArray().Where(p => !p.Data.IsDead && Vector2.Distance(transform.position, p.transform.position) <= 1.5f)), PlayerControl.LocalPlayer);
                }

                gIFAnimator.StartCoroutine(WaitFor().WrapToIl2Cpp());

                gameObject.Destroy();
            }
        }
    }
}
