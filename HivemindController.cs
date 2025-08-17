using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SpecialGunJam2022
{
    public class HivemindController : BraveBehaviour
    {
        public void Awake()
        {
            light = GetComponentInChildren<AdditionalBraveLight>();
            GameObject gameObject = new("fake target");
            m_fakeActor = gameObject.AddComponent<NonActor>();
            m_fakeActor.HasShadow = false;
            m_fakeTargetRigidbody = gameObject.AddComponent<SpeculativeRigidbody>();
            m_fakeTargetRigidbody.PixelColliders = new List<PixelCollider>();
            m_fakeTargetRigidbody.CollideWithTileMap = false;
            m_fakeTargetRigidbody.CollideWithOthers = false;
            m_fakeTargetRigidbody.CanBeCarried = false;
            m_fakeTargetRigidbody.CanBePushed = false;
            m_fakeTargetRigidbody.CanCarry = false;
            PixelCollider pixelCollider = new();
            pixelCollider.ColliderGenerationMode = PixelCollider.PixelColliderGeneration.Manual;
            pixelCollider.CollisionLayer = CollisionLayer.TileBlocker;
            pixelCollider.ManualWidth = 2;
            pixelCollider.ManualHeight = 2;
            m_fakeTargetRigidbody.PixelColliders.Add(pixelCollider);
            healthHaver.OnPreDeath += ShareBulletScript;
            healthHaver.OnDeath += ShareBulletScript2;
        }

        public void ShareBulletScript(Vector2 v)
        {
            if (healthHaver.spawnBulletScript)
            {
                if (healthHaver.bulletScriptType == HealthHaver.BulletScriptType.OnAnimEvent)
                {
                    spriteAnimator.AnimationEventTriggered += BulletScriptEventTriggered;
                }
                if (healthHaver.bulletScriptType == HealthHaver.BulletScriptType.OnPreDeath)
                {
                    if(aiActor.ParentRoom != null && aiActor.ParentRoom.GetActiveEnemies(Dungeonator.RoomHandler.ActiveEnemyType.RoomClear) != null)
                    {
                        foreach (var enemy in aiActor.ParentRoom.GetActiveEnemies(Dungeonator.RoomHandler.ActiveEnemyType.RoomClear))
                        {
                            if (enemy != null && !enemy.healthHaver.IsDead && enemy.GetComponent<HivemindController>() != null)
                            {
                                SpawnManager.SpawnBulletScript(aiActor, healthHaver.bulletScript, enemy.specRigidbody.GetUnitCenter(ColliderType.HitBox), null, false, null);
                            }
                        }
                    }
                }
            }
        }

        public void BulletScriptEventTriggered(tk2dSpriteAnimator sprite, tk2dSpriteAnimationClip clip, int frameNum)
        {
            tk2dSpriteAnimationFrame frame = clip.GetFrame(frameNum);
            if (frame.eventInfo == "fire" && aiActor.ParentRoom != null && aiActor.ParentRoom.GetActiveEnemies(Dungeonator.RoomHandler.ActiveEnemyType.RoomClear) != null)
            {
                foreach (var enemy in aiActor.ParentRoom.GetActiveEnemies(Dungeonator.RoomHandler.ActiveEnemyType.RoomClear))
                {
                    if (enemy != null && !enemy.healthHaver.IsDead && enemy.GetComponent<HivemindController>() != null)
                    {
                        SpawnManager.SpawnBulletScript(aiActor, healthHaver.bulletScript, enemy.specRigidbody.GetUnitCenter(ColliderType.HitBox), null, false, null);
                    }
                }
            }
        }

        public void ShareBulletScript2(Vector2 v)
        {
            if (healthHaver.spawnBulletScript && healthHaver.bulletScriptType == HealthHaver.BulletScriptType.OnDeath)
            {
                if (aiActor.ParentRoom != null && aiActor.ParentRoom.GetActiveEnemies(Dungeonator.RoomHandler.ActiveEnemyType.RoomClear) != null)
                {
                    foreach (var enemy in aiActor.ParentRoom.GetActiveEnemies(Dungeonator.RoomHandler.ActiveEnemyType.RoomClear))
                    {
                        if (enemy != null && !enemy.healthHaver.IsDead && enemy.GetComponent<HivemindController>() != null)
                        {
                            SpawnManager.SpawnBulletScript(enemy, healthHaver.bulletScript, null, null, false, null);
                        }
                    }
                }
            }
        }

        public void Update()
        {
            if (!didPickBossThisFrame)
            {
                direction = Vector3.zero;
                boss = null;
                if (GameManager.HasInstance && GameManager.Instance.PrimaryPlayer != null && GameManager.Instance.PrimaryPlayer.CurrentRoom != null)
                {
                    var room = GameManager.Instance.PrimaryPlayer.CurrentRoom;
                    var nearestDistance = float.MaxValue;
                    if (room.activeEnemies != null)
                    {
                        for (int i = 0; i < room.activeEnemies.Count; i++)
                        {
                            if (!room.activeEnemies[i].healthHaver.IsDead && room.activeEnemies[i].GetComponent<HivemindController>() != null)
                            {
                                float num = Vector2.Distance(GameManager.Instance.PrimaryPlayer.CenterPosition, room.activeEnemies[i].CenterPosition);
                                if (num < nearestDistance || room.activeEnemies[i].GetComponent<HivemindController>().forceBoss)
                                {
                                    nearestDistance = num;
                                    boss = room.activeEnemies[i].GetComponent<HivemindController>();
                                }
                            }
                        }
                    }
                    if(boss != null)
                    {
                        direction = GameManager.Instance.PrimaryPlayer.specRigidbody.GetUnitCenter(ColliderType.HitBox) - boss.specRigidbody.UnitCenter;
                        attackCooldown = Mathf.Max((boss.behaviorSpeculator?.AttackBehaviors?.FirstOrDefault() as BasicAttackBehavior)?.m_cooldownTimer ?? 0.1f, boss.behaviorSpeculator?.m_postAwakenDelay ?? -1f);
                        shotsInClip = (boss.behaviorSpeculator?.AttackBehaviors?.FirstOrDefault() as ShootGunBehavior)?.m_remainingAmmo ?? 1f;
                        reloadTimer = (boss.behaviorSpeculator?.AttackBehaviors?.FirstOrDefault() as ShootGunBehavior)?.m_reloadTimer ?? 0.1f;
                    }
                }
                didPickBossThisFrame = true;
            }
            if(light != null)
            {
                if (this == boss)
                {
                    light.LightColor = activeColor;
                }
                else
                {
                    light.LightColor = inactiveColor;
                    if(behaviorSpeculator != null && behaviorSpeculator.AttackBehaviors != null && behaviorSpeculator.AttackBehaviors.FirstOrDefault() != null && behaviorSpeculator.AttackBehaviors.FirstOrDefault() is 
                        BasicAttackBehavior basic)
                    {
                        basic.m_cooldownTimer = attackCooldown;
                        if(basic is ShootGunBehavior gun)
                        {
                            gun.m_remainingAmmo = shotsInClip;
                            gun.m_reloadTimer = reloadTimer;
                        }
                    }
                }
            }
            if(m_fakeActor != null)
            {
                m_fakeActor.specRigidbody = m_fakeTargetRigidbody;
                if (aiActor != null)
                {
                    aiActor.PlayerTarget = m_fakeActor;
                    aiActor.OverrideTarget = null;
                    m_fakeTargetRigidbody.transform.position = specRigidbody.UnitCenter + direction + new Vector2(-0.0625f, -0.0625f);
                    m_fakeTargetRigidbody.Reinitialize();
                    if (aiActor.aiShooter)
                    {
                        aiActor.aiShooter.AimAtPoint(aiActor.PlayerTarget.CenterPosition);
                    }
                }
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            if(m_fakeActor != null && m_fakeActor.gameObject != null)
            {
                Destroy(m_fakeActor.gameObject);
            }
        }

        public void LateUpdate()
        {
            didPickBossThisFrame = false;
        }

        public AdditionalBraveLight light;
        public Color inactiveColor;
        public Color activeColor;
        public bool forceBoss;
        public static Vector2 direction;
        public static bool didPickBossThisFrame;
        public static HivemindController boss;
        public static float attackCooldown;
        public static float shotsInClip;
        public static float reloadTimer;
        private NonActor m_fakeActor;
        private SpeculativeRigidbody m_fakeTargetRigidbody;
    }
}
