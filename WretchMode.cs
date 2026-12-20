// ~Beginning Of File
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;

namespace MonstrumExtendedSettingsMod
{

    public partial class ExtendedSettingsModScript
    {
        /*----------------------------------------------------------------------------------------------------*/
        // ~Wretch
        public class Wretch : MESMMonster
        {
            public static MESMMonster CreateWretch(MonsterSelection monsterSelection)
            {
                MESMMonster mESMMonster = CreateMESMMonster(monsterSelection, Monster.MonsterTypeEnum.Brute);
                mESMMonster.gameObject.AddComponent<Wretch>();
                mESMMonster.gameObject.AddComponent<WretchScentTrackingAbility>();
                mESMMonster.gameObject.AddComponent<WretchCloakingAbility>();
                return mESMMonster;
            }

            protected override void Awake()
            {
                base.Awake();
                mState = monster.GetComponent<MState>();

                //// Brute Wretch
                this.gameObject.name = "Wretch";
                monster.monsterType = "Wretch";

                // Change Brute Wretch's Light
                Light[] lights = monster.GetComponentsInChildren<Light>();
                foreach (Light light in lights)
                {
                    light.enabled = false;
                }

                // Wretch with Model
                WretchMode.LoadWretchModel();

                // Wretch Music
                WretchMode.LoadWretchMusic();

                if (true)
                {
                    // Create Simple Wretch
                    GameObject simpleWretchGO = Instantiate(WretchMode.wretchPrefab);
                    simpleWretchGO.SetActive(true);
                    simpleWretchGO.transform.SetParent(this.gameObject.transform, false);
                    SkinnedMeshRenderer wretchSkinnedMeshRenderer = simpleWretchGO.GetComponentInChildren<SkinnedMeshRenderer>();
                    wretchSkinnedMeshRenderer.enabled = true;

                    Animator wretchAnimator = simpleWretchGO.GetComponent<Animator>();
                    wretchAnimator.enabled = false;

                    Animator monsterAnimator = this.gameObject.GetComponentInChildren<Animator>();
                    monsterAnimator.runtimeAnimatorController = WretchMode.wretchAnimatorPrefab;
                    monsterAnimator.avatar = wretchAnimator.avatar;
                    Debug.Log("Does Brute use root motion? " + monsterAnimator.applyRootMotion);
                    monsterAnimator.applyRootMotion = true;
                    SkinnedMeshRenderer monsterSMR = this.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
                    AnimationLayerController animationLayerController = this.gameObject.GetComponent<AnimationLayerController>();
                    animationLayerController.HeadLayer = 0;
                    animationLayerController.RoomSearchLayer = 0;
                    animationLayerController.LeftArmLayer = 0;
                    animationLayerController.RightArmLayer = 0;
                    animationLayerController.DoorOpenLayer = 2;
                    animationLayerController.AttackLayer = 3;
                    

                    monsterSMR.sharedMesh = wretchSkinnedMeshRenderer.sharedMesh; // I don't think it is recommended to edit anything using sharedMesh. Does this break other Brute models?
                    monsterSMR.bones = wretchSkinnedMeshRenderer.bones;
                    monsterSMR.material = wretchSkinnedMeshRenderer.material;
                    monsterSMR.materials = wretchSkinnedMeshRenderer.materials;
                    monsterSMR.rootBone = wretchSkinnedMeshRenderer.rootBone;
                    monsterSMR.localBounds = wretchSkinnedMeshRenderer.localBounds;
                    monsterSMR.lightProbeUsage = wretchSkinnedMeshRenderer.lightProbeUsage;

                    BaseFeatures.DisableMonsterParticles(this.gameObject);

                    // Adjust Wretch's collider to reduce the chance of getting stuck.
                    // There is other code around colliders like MovementControl.CheckForStairs, so there might be a better solution to this.
                    monster.MainCollider.radius = 0.22f; // Use a thinner collider to reduce the chance of getting stuck.
                    monster.MainCollider.center += new Vector3(0f, 0.15f, 0f); // Raise collider center slightly to prevent getting stuck at the bottom of stairs.

                    /*
                    Debug.Log("Eye Light Position: " + lights[4].transform.position + " | EyeVision Position: " + monster.EyeVision.transform.position + " | LocalPosition: " + monster.EyeVision.transform.localPosition + " | EV GO P: " + monster.EyeVision.gameObject.transform.position + " | EV GO LP: " + monster.EyeVision.gameObject.transform.localPosition);
                    */

                    GameObject cameraTransformGameObject = new GameObject("Wretch Camera Transform");
                    cameraTransformGameObject.transform.SetParent(transform.FindChild("Head"));
                    cameraTransformGameObject.transform.localPosition = Vector3.zero;
                    monster.EyeVision.GetComponentInChildren<FollowTransform2>().TranToFollow = cameraTransformGameObject.transform;

                    /*
                    Debug.Log("Eye Light Position: " + lights[4].transform.position + " | EyeVision Position: " + monster.EyeVision.transform.position + " | LocalPosition: " + monster.EyeVision.transform.localPosition + " | EV GO P: " + monster.EyeVision.gameObject.transform.position + " | EV GO LP: " + monster.EyeVision.gameObject.transform.localPosition);
                    */

                    /*
                    if (ModSettings.wretchDebugLight)
                    {
                        Light spotlight = monster.EyeVision.gameObject.AddComponent<Light>();
                        spotlight.type = LightType.Spot;
                        spotlight.color = Color.magenta;
                        if (ModSettings.wretchDebugLightSmallerAngle)
                        {
                            spotlight.range *= 2f;
                        }
                        else
                        {
                            spotlight.spotAngle = monster.EyeVision.coneAngle;
                        }
                    }
                    */

                    // Set their starting colour.
                }
            }

            void Update()
            {

            }

            Light[] bruteEyes;
            Material[] wretchEyes;
            public float aggroTimer;
            static float upperLimit = 0.84f;
            MState mState;
        }

        /*----------------------------------------------------------------------------------------------------*/
        // ~WretchMode
        private static class WretchMode
        {
            private static bool wretchInGame;

            // #WretchModeAfterGenerationInitialisation
            public static void WretchModeAfterGenerationInitialisation()
            {
                wretchInGame = false;
                if (ModSettings.numberOfMonsters == 1 && References.Monster.GetComponent<Monster>().monsterType.Equals("Wretch"))
                {
                    wretchInGame = true;
                }
                else if (ModSettings.numberOfMonsters > 1)
                {
                    foreach (Monster monster in ManyMonstersMode.monsterListMonsterComponents) // MMM is forced when Wretch is used.
                    {
                        if (monster.monsterType.Equals("Wretch"))
                        {
                            wretchInGame = true;
                            break;
                        }
                    }
                }

                if (!wretchInGame)
                {
                    return;
                }

                if (wretchAudioClips != null)
                {
                    foreach (AudioClip audioClip in wretchAudioClips)
                    {
                        string path = "Music/";
                        if (audioClip.name.Contains("ChaseCool"))
                        {
                            path += "Cooldown";
                        }
                        else if (audioClip.name.Contains("ChaseLoop"))
                        {
                            path += "HighAlert";
                        }
                        else if (audioClip.name.Contains("HideCool"))
                        {
                            path += "Cooldown/AfterHide";
                        }
                        else if (audioClip.name.Contains("HideLoop"))
                        {
                            path += "Hiding";
                        }
                        else if (audioClip.name.Contains("WanderLoop"))
                        {
                            path += "NoAlert";
                        }

                        AudioLibrary audioLibrary = Instantiate(AudioSystem.GetLibraryFromName(path + "/Brute"));
                        audioLibrary.clips = new List<AudioClip>();
                        audioLibrary.AddClip(audioClip);

                        AudioSystem.instance.libraries.Add(path + "/Wretch", audioLibrary);

                        // Also make a sub theme for the high alert theme.
                        if (path.Contains("HighAlert"))
                        {
                            AudioSystem.instance.libraries.Add("Music/SubEvent/Wretch", audioLibrary);
                        }
                    }

                    /*
                    string[] musicTypes = new string[] { "Cooldown/AfterHide", "Cooldown", "NoAlert", "Hiding", "HighAlert", "SubEvent" };
                    foreach (string monsterName in ModSettings.monsterNames)
                    {
                        foreach (string musicType in musicTypes)
                        {
                            string path = "Music/" + musicType + "/" + monsterName;
                            AudioLibrary audioLibrary = AudioSystem.GetLibraryFromName(path);
                            if (audioLibrary != null)
                            {
                                Debug.Log("Library clips for " + path + ":");
                                foreach (AudioClip audioClip in audioLibrary.clips)
                                {
                                    Debug.Log(audioClip);
                                }
                            }
                            else
                            {
                                Debug.Log("No library for " + path);
                            }
                        }
                    }
                    */
                }
            }

            // #InitialiseWretchMode
            public static void InitialiseWretchMode()
            {
            }

            /*----------------------------------------------------------------------------------------------------*/
            // #WretchCreatorProofOfConcept

            public static RuntimeAnimatorController wretchAnimatorPrefab;
            public static GameObject wretchPrefab;
            public static List<AudioClip> wretchAudioClips;
            public static Material wretchDefaultMaterial;
            public static Material wretchCloakMaterial;

            public static void LoadWretchModel()
            {
                try
                {
                    if (wretchPrefab == null)
                    {
                        UnityEngine.Object[] wretchAssetBundleObjects = Utilities.LoadAssetBundle("wretchmonster");

                        try
                        {
                            foreach (UnityEngine.Object wretchObject in wretchAssetBundleObjects)
                            {
                                Debug.Log("Wretch object from asset bundle is called " + wretchObject.name + " and has type " + wretchObject.GetType());

                                try
                                {
                                    if (wretchObject.GetType() == typeof(GameObject))
                                    {
                                        wretchPrefab = (GameObject)wretchObject;
                                    }
                                    else if (wretchObject.GetType() == typeof(RuntimeAnimatorController))
                                    {
                                        wretchAnimatorPrefab = (RuntimeAnimatorController)wretchObject;
                                    }
                                }
                                catch (Exception e)
                                {
                                    Debug.Log("Error while loading Wretch object:\n" + e.ToString());
                                }
                            }
                        }
                        catch
                        {
                            Debug.Log("Error when trying to analyse objects from Wretch Asset Bundle");
                        }
                        foreach (Material wretchMaterial in wretchAssetBundleObjects)
                        {
                            if (wretchMaterial.name == "WretchDefaultMaterial")
                            {
                                wretchDefaultMaterial = wretchMaterial;
                            }
                            else if (wretchMaterial.name == "WretchCloakMaterial")
                            {
                                wretchCloakMaterial = wretchMaterial;
                            }
                        }
                    }
                }
                catch
                {
                    Debug.Log("Error assigning Wretch Asset Bundle");
                }
            }
            public static void LoadWretchMusic()
            {
                try
                {
                    if (wretchAudioClips == null)
                    {
                        UnityEngine.Object[] wretchAssetBundleObjects = Utilities.LoadAssetBundle("wretchmusic");
                        try
                        {
                            foreach (UnityEngine.Object wretchObject in wretchAssetBundleObjects)
                            {
                                Debug.Log("Wretch object from asset bundle is called " + wretchObject.name + " and has type " + wretchObject.GetType());

                                try
                                {
                                    if (wretchAudioClips == null)
                                    {
                                        wretchAudioClips = new List<AudioClip>();
                                    }
                                    wretchAudioClips.Add((AudioClip)wretchObject);
                                }
                                catch (Exception e)
                                {
                                    Debug.Log("Error while loading Wretch object:\n" + e.ToString());
                                }
                            }
                        }
                        catch
                        {
                            Debug.Log("Error when trying to analyse objects from Wretch Asset Bundle");
                        }
                    }
                }
                catch
                {
                    Debug.Log("Error assigning Wretch Asset Bundle");
                }
            }
        }

        /*----------------------------------------------------------------------------------------------------*/
        // ~WretchScentTrackingAbility
        public class WretchScentTrackingAbility : MonoBehaviour
        {
            void Start()
            {
                playerLocation = References.Player.transform;
                wretchCheckInterval = UnityEngine.Random.Range(ModSettings.wretchScentTrackingMinInterval, ModSettings.wretchScentTrackingMaxInterval);
                Invoke("CheckScentBubble", wretchCheckInterval);
            }
            void CheckScentBubble()
            {
                if (Vector3.Distance(playerLocation.position, scentBubbleLocation) < ModSettings.wretchScentTrackingRadius)
                {
                    //Start Scent Hunt
                    Debug.Log("Wretch started hunt!");
                }
                else
                {
                    wretchCheckInterval = UnityEngine.Random.Range(ModSettings.wretchScentTrackingMinInterval, ModSettings.wretchScentTrackingMaxInterval);
                    Invoke("CheckScentBubble", wretchCheckInterval);
                }
            }

            private float wretchCheckInterval;
            private Vector3 scentBubbleLocation;
            private Transform playerLocation;
        }

        /*----------------------------------------------------------------------------------------------------*/
        // ~WretchCloakingAbility
        public class WretchCloakingAbility : MonoBehaviour
        {
            void Start()
            {
                wretchMesh = this.GetComponent<SkinnedMeshRenderer>();
                defaultMaterial = wretchMesh.material;
                cloakSpeed = 3f;
            }

            void Update()
            {
                if (shouldCloak)
                {
                    cloakFac = Mathf.Clamp(cloakFac + (Time.deltaTime * cloakSpeed), 0, 1 - ModSettings.wretchCloakOpacity);
                }
                else
                {
                    cloakFac = Mathf.Clamp(cloakFac - (Time.deltaTime * cloakSpeed), 0, 1 - ModSettings.wretchCloakOpacity);
                }
                if (cloakFac == 0f)
                {
                    wretchMesh.material = defaultMaterial;
                }
                else
                {
                    wretchMesh.material = cloakedMaterial;
                    wretchMesh.material.SetColor("_Color", Color.Lerp(new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), cloakFac));
                    wretchMesh.material.SetFloat ("_BumpScale", 1f + cloakFac * 5);
                    wretchMesh.material.SetColor ("_SpecColor", Color.Lerp(new Color(0.2f, 0.2f, 0.2f), Color.white, cloakFac));
                }
            }
            private SkinnedMeshRenderer wretchMesh;
	        public bool shouldCloak;
	        public float cloakFac;
	        public float cloakSpeed;
	        public Material defaultMaterial;
	        public Material cloakedMaterial;
        }
    }
}
            /*

            public static void LoadWretchMusic()
            {
                try
                {
                    if (wretchAudioClips == null)
                    {
                        UnityEngine.Object[] wretchAssetBundleObjects = Utilities.LoadAssetBundle("wretchmusicbb");
                        try
                        {
                            foreach (UnityEngine.Object wretchObject in wretchAssetBundleObjects)
                            {
                                Debug.Log("Wretch object from asset bundle is called " + wretchObject.name + " and has type " + wretchObject.GetType());

                                try
                                {
                                    if (wretchAudioClips == null)
                                    {
                                        wretchAudioClips = new List<AudioClip>();
                                    }
                                    wretchAudioClips.Add((AudioClip)wretchObject);
                                }
                                catch (Exception e)
                                {
                                    Debug.Log("Error while loading Wretch object:\n" + e.ToString());
                                }
                            }
                        }
                        catch
                        {
                            Debug.Log("Error when trying to analyse objects from Wretch Asset Bundle");
                        }
                    }
                }
                catch
                {
                    Debug.Log("Error assigning Wretch Asset Bundle");
                }
            }
            */
            
// ~End Of File