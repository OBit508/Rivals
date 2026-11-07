using FungleAPI.Assets.Late;
using FungleAPI.Base.Roles;
using FungleAPI.Extensions;
using FungleAPI.Networking;
using FungleAPI.Teams;
using Rivals.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Rivals.Roles
{
    [FungleAPI.Attributes.RegisterTypeInIl2Cpp]
    public class GunHolder : ImpostorBase
    {
        public virtual LateSprite GunSprite { get; }
        public virtual void OnShoot(Vector2 position) { }

        public float TargetRotation;
        public float PositionUpdateTimer;

        public SpriteRenderer Gun;
        public bool GunEnabled;

        public void Start()
        {
            if (Player == null) return;

            Gun = new GameObject("Gun")
            {
                layer = Player.gameObject.layer,
                transform =
                {
                    parent = Player.transform,
                    localPosition = new Vector3(0, -0.2f, -1)
                }
            }.AddComponent<SpriteRenderer>();
            Gun.sprite = GunSprite;
        }
        public void Update()
        {
            if (Player == null) return;

            Gun.gameObject.SetActive(GunEnabled);

            if (!GunEnabled) return;

            if (Player.AmOwner)
            {
                Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                if (Input.GetMouseButtonDown(0))
                {
                    OnShoot(mouse);
                }

                Gun.transform.LookAt2d(mouse);

                PositionUpdateTimer -= Time.deltaTime;
                if (PositionUpdateTimer <= 0)
                {
                    Rpc<RpcUpdateGunRotation>.Instance.Send(Gun.transform.eulerAngles.z, Player);
                    PositionUpdateTimer = 0.2f;
                }
            }
            else
            {
                Gun.transform.rotation = Quaternion.Slerp(Gun.transform.rotation, Quaternion.Euler(0f, 0f, TargetRotation), 5 * Time.deltaTime);
            }

            float angle = Gun.transform.eulerAngles.z;
            Gun.transform.localScale = new Vector3(1, angle > 90 && angle < 270 ? -1 : 1, 1);
        }
        public void OnDestroy()
        {
            Gun?.gameObject.Destroy();
        }
    }
}
