global using static SpecialGunJam2022.CodeShortcuts;
using BepInEx;
using Gungeon;
using HarmonyLib;
using PrefabAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SpecialGunJam2022
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [HarmonyPatch]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "spapi.etg.gunjam2022";
        public const string NAME = "The Hivemind Pack (GCC 1)";
        public const string VERSION = "1.0.0";
        public static AIActor Hivemind;
        public static AIActor HivemindBoss;
        public static AIActor Shotmind;
        public static AIActor ShotmindBoss;

        public void Awake()
        {
            ETGModMainBehaviour.WaitForGameManagerStart(GMStart);
        }

        public void GMStart(GameManager game)
        {
            InitHivemind();
            InitHivemindShotgun();
            new Harmony(GUID).PatchAll();
        }

        public void InitHivemind()
        {
            var spritesheet = ResourceExtractor.GetTextureFromResource("SpecialGunJam2022.HivemindCollection.png");
            var hivemindCollection = PrefabBuilder.BuildObject("HivemindCollection");
            var bulletCollection = BulletKinEnemy.sprite.Collection;
            var coll = hivemindCollection.AddComponent<tk2dSpriteCollectionData>();
            coll.spriteCollectionName = coll.assetName = coll.name;
            var emission = GunNutEnemy.sprite.renderer.material.shader;

            Color emissiveColor = new(1f, 1f, 1f);
            float emissivePower = 30f;
            float emissiveColorPower = 70f;
            float emissiveSensitivity = 0.1f;

            Material globalMaterial = new(bulletCollection.material ?? bulletCollection.materials.Where(x => x != null).FirstOrDefault() ?? bulletCollection.spriteDefinitions.Where(x => x.material != null).FirstOrDefault().material);
            if(bulletCollection.material != null)
            {
                coll.material = globalMaterial;
            }
            globalMaterial.mainTexture = spritesheet;
            globalMaterial.shader = emission;
            globalMaterial.EnableKeyword("TINTING_ON");
            globalMaterial.DisableKeyword("TINTING_OFF");
            globalMaterial.EnableKeyword("BRIGHTNESS_CLAMP_ON");
            globalMaterial.DisableKeyword("BRIGHTNESS_CLAMP_OFF");
            globalMaterial.EnableKeyword("EMISSIVE_ON");
            globalMaterial.DisableKeyword("EMISSIVE_OFF");
            globalMaterial.SetFloat("_EmissivePower", emissivePower);
            globalMaterial.SetFloat("_EmissiveColorPower", emissiveColorPower);
            globalMaterial.SetFloat("_EmissiveThresholdSensitivity", emissiveSensitivity);
            globalMaterial.SetColor("_EmissiveColor", emissiveColor);
            coll.materials = new Material[bulletCollection.materials.Length];
            for (int i = 0; i < coll.materials.Length; i++)
            {
                if(bulletCollection.materials[i] != null)
                {
                    coll.materials[i] = new(bulletCollection.materials[i]);
                    coll.materials[i].mainTexture = spritesheet;
                    coll.materials[i].shader = emission;
                    coll.materials[i].EnableKeyword("TINTING_ON");
                    coll.materials[i].DisableKeyword("TINTING_OFF");
                    coll.materials[i].EnableKeyword("BRIGHTNESS_CLAMP_ON");
                    coll.materials[i].DisableKeyword("BRIGHTNESS_CLAMP_OFF");
                    coll.materials[i].EnableKeyword("EMISSIVE_ON");
                    coll.materials[i].DisableKeyword("EMISSIVE_OFF");
                }
            }
            coll.spriteDefinitions = new tk2dSpriteDefinition[bulletCollection.spriteDefinitions.Length];
            for (int i = 0; i < coll.spriteDefinitions.Length; i++)
            {
                var orig = bulletCollection.spriteDefinitions[i];
                coll.spriteDefinitions[i] = new()
                {
                    boundsDataCenter = new(orig.boundsDataCenter.x, orig.boundsDataCenter.y, orig.boundsDataCenter.z),
                    boundsDataExtents = new(orig.boundsDataExtents.x, orig.boundsDataExtents.y, orig.boundsDataExtents.z),
                    colliderConvex = orig.colliderConvex,
                    colliderSmoothSphereCollisions = orig.colliderSmoothSphereCollisions,
                    colliderType = orig.colliderType,
                    colliderVertices = orig.colliderVertices.ToArray(),
                    collisionLayer = orig.collisionLayer,
                    complexGeometry = orig.complexGeometry,
                    extractRegion = orig.extractRegion,
                    flipped = orig.flipped,
                    material = globalMaterial,
                    materialId = orig.materialId,
                    materialInst = new(globalMaterial),
                    metadata = orig.metadata,
                    name = orig.name,
                    physicsEngine = orig.physicsEngine,
                    position0 = new(orig.position0.x, orig.position0.y, orig.position0.z),
                    position1 = new(orig.position1.x, orig.position1.y, orig.position1.z),
                    position2 = new(orig.position2.x, orig.position2.y, orig.position2.z),
                    position3 = new(orig.position3.x, orig.position3.y, orig.position3.z),
                    regionH = orig.regionH,
                    regionW = orig.regionW,
                    regionX = orig.regionX,
                    regionY = orig.regionY,
                    texelSize = new(orig.texelSize.x, orig.texelSize.y),
                    untrimmedBoundsDataCenter = new(orig.untrimmedBoundsDataCenter.x, orig.untrimmedBoundsDataCenter.y, orig.untrimmedBoundsDataCenter.z),
                    untrimmedBoundsDataExtents = new(orig.untrimmedBoundsDataExtents.x, orig.untrimmedBoundsDataExtents.y, orig.untrimmedBoundsDataExtents.z),
                    uvs = orig.uvs.ToArray()
                };
            }
            var hivemindAnimation = PrefabBuilder.BuildObject("HivemindAnimation");
            var anim = hivemindAnimation.AddComponent<tk2dSpriteAnimation>();
            var bulletAnimation = BulletKinEnemy.spriteAnimator.Library;
            anim.clips = new tk2dSpriteAnimationClip[bulletAnimation.clips.Length];
            for (int i = 0; i < anim.clips.Length; i++)
            {
                anim.clips[i] = new(bulletAnimation.clips[i])
                {
                    frames = bulletAnimation.clips[i].frames.Select(x => { var frame = new tk2dSpriteAnimationFrame(); frame.CopyFrom(x, true); frame.spriteCollection = coll; return frame; } ).ToArray()
                };
            }
            var hivemind = PrefabBuilder.Clone(BulletKinEnemy.gameObject);
            var enemy = hivemind.GetComponent<AIActor>();
            enemy.name = "HivemindBullet";
            enemy.sprite.SetSprite(coll, enemy.sprite.spriteId);
            enemy.spriteAnimator.Library = anim;
            enemy.ForcedPositionInAmmonomicon = BulletKinEnemy.ForcedPositionInAmmonomicon;
            enemy.behaviorSpeculator.MovementBehaviors = enemy.behaviorSpeculator.MovementBehaviors.FindAll(x => x is not TakeCoverBehavior && x is not RideInCartsBehavior);
            enemy.behaviorSpeculator.OverrideBehaviors = new(); //no shooting barrels
            var oldShootBehav = enemy.behaviorSpeculator.AttackBehaviors[0] as ShootGunBehavior;
            var defaultShootbehav = BulletKinEnemy.behaviorSpeculator.AttackBehaviors[0] as ShootGunBehavior;
            enemy.behaviorSpeculator.AttackBehaviors[0] = new ShootGunBehavior()
            {
                LineOfSight = false,
                AccumulateHealthThresholds = oldShootBehav.AccumulateHealthThresholds,
                AimAtFacingDirectionWhenSafe = oldShootBehav.AimAtFacingDirectionWhenSafe,
                AttackCooldown = defaultShootbehav.AttackCooldown,
                BulletScript = oldShootBehav.BulletScript,
                Cooldown = defaultShootbehav.Cooldown,
                CooldownVariance = defaultShootbehav.CooldownVariance,
                EmptiesClip = defaultShootbehav.EmptiesClip,
                FixTargetDuringAttack = defaultShootbehav.FixTargetDuringAttack,
                GlobalCooldown = defaultShootbehav.GlobalCooldown,
                GroupCooldown = defaultShootbehav.GroupCooldown,
                GroupCooldownVariance = defaultShootbehav.GroupCooldownVariance,
                GroupName = defaultShootbehav.GroupName,
                HealthThresholds = oldShootBehav.HealthThresholds,
                HideGun = oldShootBehav.HideGun,
                InitialCooldown = defaultShootbehav.InitialCooldown,
                InitialCooldownVariance = defaultShootbehav.InitialCooldownVariance,
                IsBlackPhantom = oldShootBehav.IsBlackPhantom,
                LeadAmount = oldShootBehav.LeadAmount,
                LeadChance = oldShootBehav.LeadChance,
                MagazineCapacity = defaultShootbehav.MagazineCapacity,
                MaxEnemiesInRoom = oldShootBehav.MaxEnemiesInRoom,
                MaxHealthThreshold = oldShootBehav.MaxHealthThreshold,
                MaxUsages = oldShootBehav.MaxUsages,
                MinHealthThreshold = oldShootBehav.MinHealthThreshold,
                MinRange = defaultShootbehav.MinRange,
                MinWallDistance = oldShootBehav.MinWallDistance,
                OverrideAnimation = oldShootBehav.OverrideAnimation,
                OverrideBulletName = oldShootBehav.OverrideBulletName,
                OverrideDirectionalAnimation = oldShootBehav.OverrideDirectionalAnimation,
                PreFireLaserTime = oldShootBehav.PreFireLaserTime,
                PreventTargetSwitching = oldShootBehav.PreventTargetSwitching,
                Range = defaultShootbehav.Range,
                ReloadSpeed = defaultShootbehav.ReloadSpeed,
                RequiresLineOfSight = oldShootBehav.RequiresLineOfSight,
                RespectReload = defaultShootbehav.RespectReload,
                StopDuringAttack = oldShootBehav.StopDuringAttack,
                resetCooldownOnDamage = defaultShootbehav.resetCooldownOnDamage,
                SuppressReloadAnim = oldShootBehav.SuppressReloadAnim,
                targetAreaStyle = oldShootBehav.targetAreaStyle,
                TimeBetweenShots = defaultShootbehav.TimeBetweenShots,
                UseGreenLaser = oldShootBehav.UseGreenLaser,
                UseLaserSight = oldShootBehav.UseLaserSight,
                WeaponType = oldShootBehav.WeaponType
            };
            var oldMoveBehav = enemy.behaviorSpeculator.MovementBehaviors[0] as SeekTargetBehavior;
            enemy.behaviorSpeculator.MovementBehaviors[0] = new SeekTargetBehavior()
            {
                CustomRange = oldMoveBehav.CustomRange,
                ExternalCooldownSource = oldMoveBehav.ExternalCooldownSource,
                LineOfSight = false,
                MaxActiveRange = oldMoveBehav.MaxActiveRange,
                MinActiveRange = oldMoveBehav.MinActiveRange,
                PathInterval = oldMoveBehav.PathInterval,
                ReturnToSpawn = oldMoveBehav.ReturnToSpawn,
                SpawnTetherDistance = oldMoveBehav.MaxActiveRange,
                SpecifyRange = oldMoveBehav.SpecifyRange,
                StopWhenInRange = oldMoveBehav.StopWhenInRange
            };
            enemy.behaviorSpeculator.InstantFirstTick = true;
            enemy.behaviorSpeculator.PostAwakenDelay += 0.8f;
            var light = PrefabBuilder.BuildObject("HivemindLight");
            light.transform.parent = enemy.transform;
            light.transform.position = enemy.sprite.WorldTopCenter + new Vector2(0f, -0.25f);
            var braveLight = light.AddComponent<AdditionalBraveLight>();
            var mind = hivemind.AddComponent<HivemindController>();
            braveLight.LightColor = mind.inactiveColor = Color.cyan;
            mind.activeColor = Color.red;
            enemy.EffectResistances = new ActorEffectResistance[]
            {
                new ActorEffectResistance()
                {
                    resistAmount = 1f,
                    resistType = EffectResistanceType.Charm
                }
            };
            braveLight.LightRadius = 3f;
            braveLight.LightIntensity = 3f;
            DestroyImmediate(enemy.GetComponent<EncounterTrackable>());
            var tractor = enemy.gameObject.AddComponent<EncounterTrackable>();
            tractor.journalData = new()
            {
                PrimaryDisplayName = "#HIVEMIND_NAME",
                NotificationPanelDescription = "#HIVEMIND_SHORTDESC",
                AmmonomiconFullEntry = "#HIVEMIND_LONGDESC",
                IsEnemy = true,
                AmmonomiconSprite = "hivemind_idle_001",
                DisplayOnLoadingScreen = false,
                enemyPortraitSprite = ResourceExtractor.GetTextureFromResource("SpecialGunJam2022.HivemindPortrait.png"),
                SuppressInAmmonomicon = false,
                SuppressKnownState = false
            };
            SpriteBuilder.AddSpriteToCollection("SpecialGunJam2022.hivemind_idle_001", AmmonomiconController.ForceInstance.EncounterIconCollection);
            ETGMod.Databases.Strings.Enemies.Set("#HIVEMIND_NAME", "The Hivemind");
            ETGMod.Databases.Strings.Enemies.Set("#HIVEMIND_SHORTDESC", "Shared Consciousness");
            ETGMod.Databases.Strings.Enemies.Set("#HIVEMIND_LONGDESC", "The Hivemind are mysterious bullet kin all sharing the same consciousness.");
            Game.Enemies.Add(tractor.EncounterGuid = enemy.EnemyGuid = "spapi:hivemind", Hivemind = enemy);
            EncounterDatabase.Instance.Entries.Add(new(tractor)
            {
                myGuid = tractor.EncounterGuid,
                unityGuid = tractor.EncounterGuid,
                path = "hivemindbullet",
                loadedPrefab = enemy
            });
            EnemyDatabase.Instance.Entries.Add(new(enemy)
            {
                encounterGuid = tractor.EncounterGuid,
                loadedPrefab = enemy
            });
        }

        public void InitHivemindShotgun()
        {
            var spritesheet = ResourceExtractor.GetTextureFromResource("SpecialGunJam2022.HivemindShotgunCollection.png");
            var hivemindCollection = PrefabBuilder.BuildObject("HivemindShotgunCollection");
            var bulletCollection = RedShotgunKinEnemy.sprite.Collection;
            var coll = hivemindCollection.AddComponent<tk2dSpriteCollectionData>();
            coll.spriteCollectionName = coll.assetName = coll.name;
            var emission = GunNutEnemy.sprite.renderer.material.shader;

            Color emissiveColor = new(1f, 1f, 1f);
            float emissivePower = 30f;
            float emissiveColorPower = 70f;
            float emissiveSensitivity = 0.1f;

            Material globalMaterial = new(bulletCollection.material ?? bulletCollection.materials.Where(x => x != null).FirstOrDefault() ?? bulletCollection.spriteDefinitions.Where(x => x.material != null).FirstOrDefault().material);
            if (bulletCollection.material != null)
            {
                coll.material = globalMaterial;
            }
            globalMaterial.mainTexture = spritesheet;
            globalMaterial.shader = emission;
            globalMaterial.EnableKeyword("TINTING_ON");
            globalMaterial.DisableKeyword("TINTING_OFF");
            globalMaterial.EnableKeyword("BRIGHTNESS_CLAMP_ON");
            globalMaterial.DisableKeyword("BRIGHTNESS_CLAMP_OFF");
            globalMaterial.EnableKeyword("EMISSIVE_ON");
            globalMaterial.DisableKeyword("EMISSIVE_OFF");
            globalMaterial.EnableKeyword("PALETTE_OFF");
            globalMaterial.DisableKeyword("PALETTE_ON");
            globalMaterial.SetFloat("_EmissivePower", emissivePower);
            globalMaterial.SetFloat("_EmissiveColorPower", emissiveColorPower);
            globalMaterial.SetFloat("_EmissiveThresholdSensitivity", emissiveSensitivity);
            globalMaterial.SetColor("_EmissiveColor", emissiveColor);
            coll.materials = new Material[bulletCollection.materials.Length];
            for (int i = 0; i < coll.materials.Length; i++)
            {
                if (bulletCollection.materials[i] != null)
                {
                    coll.materials[i] = new(bulletCollection.materials[i]);
                    coll.materials[i].mainTexture = spritesheet;
                    coll.materials[i].shader = emission;
                    coll.materials[i].EnableKeyword("TINTING_ON");
                    coll.materials[i].DisableKeyword("TINTING_OFF");
                    coll.materials[i].EnableKeyword("BRIGHTNESS_CLAMP_ON");
                    coll.materials[i].DisableKeyword("BRIGHTNESS_CLAMP_OFF");
                    coll.materials[i].EnableKeyword("EMISSIVE_ON");
                    coll.materials[i].DisableKeyword("EMISSIVE_OFF");
                }
            }
            coll.spriteDefinitions = new tk2dSpriteDefinition[bulletCollection.spriteDefinitions.Length];
            for (int i = 0; i < coll.spriteDefinitions.Length; i++)
            {
                var orig = bulletCollection.spriteDefinitions[i];
                coll.spriteDefinitions[i] = new()
                {
                    boundsDataCenter = new(orig.boundsDataCenter.x, orig.boundsDataCenter.y, orig.boundsDataCenter.z),
                    boundsDataExtents = new(orig.boundsDataExtents.x, orig.boundsDataExtents.y, orig.boundsDataExtents.z),
                    colliderConvex = orig.colliderConvex,
                    colliderSmoothSphereCollisions = orig.colliderSmoothSphereCollisions,
                    colliderType = orig.colliderType,
                    colliderVertices = orig.colliderVertices.ToArray(),
                    collisionLayer = orig.collisionLayer,
                    complexGeometry = orig.complexGeometry,
                    extractRegion = orig.extractRegion,
                    flipped = orig.flipped,
                    material = globalMaterial,
                    materialId = orig.materialId,
                    materialInst = new(globalMaterial),
                    metadata = orig.metadata,
                    name = orig.name,
                    physicsEngine = orig.physicsEngine,
                    position0 = new(orig.position0.x, orig.position0.y, orig.position0.z),
                    position1 = new(orig.position1.x, orig.position1.y, orig.position1.z),
                    position2 = new(orig.position2.x, orig.position2.y, orig.position2.z),
                    position3 = new(orig.position3.x, orig.position3.y, orig.position3.z),
                    regionH = orig.regionH,
                    regionW = orig.regionW,
                    regionX = orig.regionX,
                    regionY = orig.regionY,
                    texelSize = new(orig.texelSize.x, orig.texelSize.y),
                    untrimmedBoundsDataCenter = new(orig.untrimmedBoundsDataCenter.x, orig.untrimmedBoundsDataCenter.y, orig.untrimmedBoundsDataCenter.z),
                    untrimmedBoundsDataExtents = new(orig.untrimmedBoundsDataExtents.x, orig.untrimmedBoundsDataExtents.y, orig.untrimmedBoundsDataExtents.z),
                    uvs = orig.uvs.ToArray()
                };
            }
            var hivemindAnimation = PrefabBuilder.BuildObject("HivemindAnimation");
            var anim = hivemindAnimation.AddComponent<tk2dSpriteAnimation>();
            var bulletAnimation = RedShotgunKinEnemy.spriteAnimator.Library;
            anim.clips = new tk2dSpriteAnimationClip[bulletAnimation.clips.Length];
            for (int i = 0; i < anim.clips.Length; i++)
            {
                anim.clips[i] = new(bulletAnimation.clips[i])
                {
                    frames = bulletAnimation.clips[i].frames.Select(x => { var frame = new tk2dSpriteAnimationFrame(); frame.CopyFrom(x, true); frame.spriteCollection = coll; return frame; }).ToArray()
                };
            }
            var hivemind = PrefabBuilder.Clone(RedShotgunKinEnemy.gameObject);
            var enemy = hivemind.GetComponent<AIActor>();
            enemy.name = "HivemindShotgun";
            enemy.sprite.SetSprite(coll, enemy.sprite.spriteId);
            enemy.spriteAnimator.Library = anim;
            enemy.ForcedPositionInAmmonomicon = RedShotgunKinEnemy.ForcedPositionInAmmonomicon;
            enemy.behaviorSpeculator.MovementBehaviors = enemy.behaviorSpeculator.MovementBehaviors.FindAll(x => x is not TakeCoverBehavior && x is not RideInCartsBehavior);
            enemy.behaviorSpeculator.OverrideBehaviors = new(); //no shooting barrels
            var oldShootBehav = enemy.behaviorSpeculator.AttackBehaviors[0] as ShootGunBehavior;
            var defaultShootbehav = BulletKinEnemy.behaviorSpeculator.AttackBehaviors[0] as ShootGunBehavior;
            enemy.behaviorSpeculator.AttackBehaviors[0] = new ShootGunBehavior()
            {
                LineOfSight = false,
                AccumulateHealthThresholds = oldShootBehav.AccumulateHealthThresholds,
                AimAtFacingDirectionWhenSafe = oldShootBehav.AimAtFacingDirectionWhenSafe,
                AttackCooldown = defaultShootbehav.AttackCooldown,
                BulletScript = oldShootBehav.BulletScript,
                Cooldown = defaultShootbehav.Cooldown,
                CooldownVariance = defaultShootbehav.CooldownVariance,
                EmptiesClip = defaultShootbehav.EmptiesClip,
                FixTargetDuringAttack = defaultShootbehav.FixTargetDuringAttack,
                GlobalCooldown = defaultShootbehav.GlobalCooldown,
                GroupCooldown = defaultShootbehav.GroupCooldown,
                GroupCooldownVariance = defaultShootbehav.GroupCooldownVariance,
                GroupName = defaultShootbehav.GroupName,
                HealthThresholds = oldShootBehav.HealthThresholds,
                HideGun = oldShootBehav.HideGun,
                InitialCooldown = defaultShootbehav.InitialCooldown,
                InitialCooldownVariance = defaultShootbehav.InitialCooldownVariance,
                IsBlackPhantom = oldShootBehav.IsBlackPhantom,
                LeadAmount = oldShootBehav.LeadAmount,
                LeadChance = oldShootBehav.LeadChance,
                MagazineCapacity = defaultShootbehav.MagazineCapacity,
                MaxEnemiesInRoom = oldShootBehav.MaxEnemiesInRoom,
                MaxHealthThreshold = oldShootBehav.MaxHealthThreshold,
                MaxUsages = oldShootBehav.MaxUsages,
                MinHealthThreshold = oldShootBehav.MinHealthThreshold,
                MinRange = defaultShootbehav.MinRange,
                MinWallDistance = oldShootBehav.MinWallDistance,
                OverrideAnimation = oldShootBehav.OverrideAnimation,
                OverrideBulletName = oldShootBehav.OverrideBulletName,
                OverrideDirectionalAnimation = oldShootBehav.OverrideDirectionalAnimation,
                PreFireLaserTime = oldShootBehav.PreFireLaserTime,
                PreventTargetSwitching = oldShootBehav.PreventTargetSwitching,
                Range = defaultShootbehav.Range,
                ReloadSpeed = defaultShootbehav.ReloadSpeed,
                RequiresLineOfSight = oldShootBehav.RequiresLineOfSight,
                RespectReload = defaultShootbehav.RespectReload,
                StopDuringAttack = oldShootBehav.StopDuringAttack,
                resetCooldownOnDamage = defaultShootbehav.resetCooldownOnDamage,
                SuppressReloadAnim = oldShootBehav.SuppressReloadAnim,
                targetAreaStyle = oldShootBehav.targetAreaStyle,
                TimeBetweenShots = defaultShootbehav.TimeBetweenShots,
                UseGreenLaser = oldShootBehav.UseGreenLaser,
                UseLaserSight = oldShootBehav.UseLaserSight,
                WeaponType = oldShootBehav.WeaponType
            };
            var oldMoveBehav = enemy.behaviorSpeculator.MovementBehaviors[0] as SeekTargetBehavior;
            enemy.behaviorSpeculator.MovementBehaviors[0] = new SeekTargetBehavior()
            {
                CustomRange = oldMoveBehav.CustomRange,
                ExternalCooldownSource = oldMoveBehav.ExternalCooldownSource,
                LineOfSight = false,
                MaxActiveRange = oldMoveBehav.MaxActiveRange,
                MinActiveRange = oldMoveBehav.MinActiveRange,
                PathInterval = oldMoveBehav.PathInterval,
                ReturnToSpawn = oldMoveBehav.ReturnToSpawn,
                SpawnTetherDistance = oldMoveBehav.MaxActiveRange,
                SpecifyRange = oldMoveBehav.SpecifyRange,
                StopWhenInRange = oldMoveBehav.StopWhenInRange
            };
            enemy.behaviorSpeculator.InstantFirstTick = true;
            enemy.behaviorSpeculator.PostAwakenDelay += 0.8f;
            enemy.optionalPalette = null;
            enemy.healthHaver.spawnBulletScript = true;
            enemy.healthHaver.chanceToSpawnBulletScript = 100f;
            var light = PrefabBuilder.BuildObject("HivemindLight");
            light.transform.parent = enemy.transform;
            light.transform.position = enemy.sprite.WorldTopCenter + new Vector2(0f, -0.25f);
            var braveLight = light.AddComponent<AdditionalBraveLight>();
            var mind = hivemind.AddComponent<HivemindController>();
            braveLight.LightColor = mind.inactiveColor = Color.cyan;
            mind.activeColor = Color.red;
            enemy.EffectResistances = new ActorEffectResistance[]
            {
                new ActorEffectResistance()
                {
                    resistAmount = 1f,
                    resistType = EffectResistanceType.Charm
                }
            };
            braveLight.LightRadius = 3f;
            braveLight.LightIntensity = 3f;
            DestroyImmediate(enemy.GetComponent<EncounterTrackable>());
            var tractor = enemy.gameObject.AddComponent<EncounterTrackable>();
            tractor.journalData = new()
            {
                PrimaryDisplayName = "#HIVEMIND_SHOTGUN_NAME",
                NotificationPanelDescription = "#HIVEMIND_SHOTGUN_SHORTDESC",
                AmmonomiconFullEntry = "#HIVEMIND_SHOTGUN_LONGDESC",
                IsEnemy = true,
                AmmonomiconSprite = "hivemind_shotgun_idle_001",
                DisplayOnLoadingScreen = false,
                enemyPortraitSprite = ResourceExtractor.GetTextureFromResource("SpecialGunJam2022.HivemindShotgunPortrait.png"),
                SuppressInAmmonomicon = false,
                SuppressKnownState = false
            };
            SpriteBuilder.AddSpriteToCollection("SpecialGunJam2022.hivemind_shotgun_idle_001", AmmonomiconController.ForceInstance.EncounterIconCollection);
            ETGMod.Databases.Strings.Enemies.Set("#HIVEMIND_SHOTGUN_NAME", "The Shotmind");
            ETGMod.Databases.Strings.Enemies.Set("#HIVEMIND_SHOTGUN_SHORTDESC", "Bursts from Everywhere");
            ETGMod.Databases.Strings.Enemies.Set("#HIVEMIND_SHOTGUN_LONGDESC", "The Shotmind are mysterious shotgun kin all sharing the same consciousness. When a Shotmind dies, they make all other Shotminds and Hiveminds create bursts" +
                "of bullets");
            Game.Enemies.Add(tractor.EncounterGuid = enemy.EnemyGuid = "spapi:shotmind", Shotmind = enemy);
            EncounterDatabase.Instance.Entries.Add(new(tractor)
            {
                myGuid = tractor.EncounterGuid,
                unityGuid = tractor.EncounterGuid,
                path = "hivemindshotgun",
                loadedPrefab = enemy
            });
            EnemyDatabase.Instance.Entries.Add(new(enemy)
            {
                encounterGuid = tractor.EncounterGuid,
                loadedPrefab = enemy
            });
        }

        [HarmonyPatch(typeof(EnemyDatabase), nameof(EnemyDatabase.GetOrLoadByGuid))]
        [HarmonyPrefix]
        public static bool HivemindLoad(ref AIActor __result, string guid)
        {
            if(Hivemind != null && guid == Hivemind.EnemyGuid)
            {
                __result = Hivemind;
                return false;
            }
            if (HivemindBoss != null && guid == HivemindBoss.EnemyGuid)
            {
                __result = HivemindBoss;
                return false;
            }
            if (Shotmind != null && guid == Shotmind.EnemyGuid)
            {
                __result = Shotmind;
                return false;
            }
            if (ShotmindBoss != null && guid == ShotmindBoss.EnemyGuid)
            {
                __result = ShotmindBoss;
                return false;
            }
            return true;
        }
    }
}
