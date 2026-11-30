using System.Collections.Generic;
using UnityEngine;

namespace Unity.FantasyKingdom.WeaponIK
{
    /// <summary>
    /// IK jari prosedural realtime (LateUpdate) yang membungkus 15 ruas jari tangan kanan
    /// mengikuti ukuran & bentuk benda apapun yang aktif digenggam (pedang, kapak, kayu, daging, dll).
    /// Tidak memerlukan Collider fisik aktif — membaca OBB MeshFilter/BoxCollider/Renderer objek secara O(1).
    /// </summary>
    [DefaultExecutionOrder(120)]
    public class RuntimeFingerGripIK : MonoBehaviour
    {
        [Header("Hand & Container")]
        [Tooltip("Bone RightHand (mixamorig:RightHand). Auto-terdeteksi jika kosong.")]
        public Transform rightHandBone;
        [Tooltip("Container item/senjata di tangan kanan (biasanya mixamorig:RightHand).")]
        public Transform heldItemsContainer;

        [Header("Grip Shaping Parameters")]
        [Range(20f, 110f)]
        public float maxCurlDegrees = 88f;
        [Range(1f, 8f)]
        public float stepDegrees = 4f;
        [Tooltip("Radius ketebalan jari agar jari berhenti tepat di permukaan gagang/benda (meter).")]
        public float fingerSurfaceOffset = 0.011f;
        [Tooltip("Kecepatan transisi genggaman (blend weight).")]
        public float blendSpeed = 16f;
        [Range(0f, 1f)]
        public float gripWeight = 1f;

        [Header("Optional References")]
        public PlayerControl playerControl;
        public PlayerItemController playerItemController;

        private readonly Transform[] rightFingers = new Transform[15];
        private readonly float[] currentCurlAngles = new float[15];
        private readonly Vector3[] fingerTipOffsets = new Vector3[15];
        private bool bonesCached = false;
        private float activeBlend = 0f;

        private void Awake()
        {
            if (playerControl == null) playerControl = GetComponent<PlayerControl>();
            if (playerItemController == null) playerItemController = GetComponent<PlayerItemController>();
            CacheBones();
        }

        public void CacheBones()
        {
            Transform[] all = GetComponentsInChildren<Transform>(true);
            var map = new Dictionary<string, Transform>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                if (!map.ContainsKey(all[i].name)) map.Add(all[i].name, all[i]);
            }

            if (rightHandBone == null && map.TryGetValue("mixamorig:RightHand", out Transform rh))
            {
                rightHandBone = rh;
            }
            if (heldItemsContainer == null)
            {
                if (playerItemController != null && playerItemController.rightHandItemContainer != null)
                    heldItemsContainer = playerItemController.rightHandItemContainer;
                else
                    heldItemsContainer = rightHandBone;
            }

            for (int i = 0; i < 15; i++)
            {
                if (map.TryGetValue(HandGripPoseData.RightFingerBoneNames[i], out Transform tf))
                {
                    rightFingers[i] = tf;
                }
            }
            bonesCached = true;
        }

        private void LateUpdate()
        {
            if (!bonesCached) CacheBones();
            if (rightHandBone == null || heldItemsContainer == null) return;

            Transform heldObj = ResolveActiveHeldObject();
            bool shouldGrip = heldObj != null && !CutsceneLock.IsPlaying;

            activeBlend = Mathf.MoveTowards(activeBlend, shouldGrip ? gripWeight : 0f, Time.deltaTime * blendSpeed);
            if (activeBlend <= 0.005f || heldObj == null) return;

            if (!TryGetObjectTargetBox(heldObj, out Transform boxSpace, out Vector3 boxCenter, out Vector3 boxHalfSize))
            {
                return;
            }

            Vector3 palmCenterWorld = EstimatePalmCenter(boxSpace, boxCenter);

            // Bungkus Telunjuk(3..5), Tengah(6..8), Manis(9..11), Kelingking(12..14)
            for (int f = 0; f < 4; f++)
            {
                WrapFingerChain(3 + f * 3, boxSpace, boxCenter, boxHalfSize, palmCenterWorld, isThumb: false);
            }
            // Bungkus Jempol(0..2)
            WrapFingerChain(0, boxSpace, boxCenter, boxHalfSize, palmCenterWorld, isThumb: true);
        }

        private Transform ResolveActiveHeldObject()
        {
            if (playerItemController != null && playerItemController.currentItem != null && playerItemController.currentAmount > 0
                && !string.IsNullOrEmpty(playerItemController.currentItem.heldModelName))
            {
                Transform held = heldItemsContainer.Find(playerItemController.currentItem.heldModelName);
                if (held != null && held.gameObject.activeInHierarchy) return held;
            }

            if (playerControl != null && playerControl.hasSwordEquipped && !playerControl.isSwordSheathed && playerControl.SwordInHand != null)
            {
                if (playerControl.SwordInHand.activeInHierarchy) return playerControl.SwordInHand.transform;
            }

            for (int i = 0; i < heldItemsContainer.childCount; i++)
            {
                Transform ch = heldItemsContainer.GetChild(i);
                if (!ch.gameObject.activeSelf) continue;
                if (ch.name.StartsWith("mixamorig:") || ch.name == "HandSocket") continue;
                return ch;
            }
            return null;
        }

        private Vector3 EstimatePalmCenter(Transform boxSpace, Vector3 boxCenter)
        {
            if (rightFingers[6] != null) // Middle1
            {
                return Vector3.Lerp(rightHandBone.position, rightFingers[6].position, 0.55f);
            }
            return boxSpace.TransformPoint(boxCenter);
        }

        private bool TryGetObjectTargetBox(Transform obj, out Transform boxSpace, out Vector3 localCenter, out Vector3 localHalfSize)
        {
            // Prioritas 1: sub-objek bernama "grip" jika ada (misal gagang pedang)
            Transform gripTr = obj.Find("grip");
            if (gripTr != null && gripTr.gameObject.activeInHierarchy)
            {
                var gMf = gripTr.GetComponent<MeshFilter>();
                if (gMf != null && gMf.sharedMesh != null)
                {
                    Bounds b = gMf.sharedMesh.bounds;
                    boxSpace = gripTr;
                    localCenter = b.center;
                    localHalfSize = Vector3.Max(b.extents, new Vector3(0.012f, 0.012f, 0.012f));
                    return true;
                }
            }

            // Prioritas 2: BoxCollider pada objek (meski disabled agar aman tanpa tabrakan fisika)
            var bc = obj.GetComponent<BoxCollider>();
            if (bc != null)
            {
                boxSpace = bc.transform;
                localCenter = bc.center;
                localHalfSize = Vector3.Max(bc.size * 0.5f, new Vector3(0.012f, 0.012f, 0.012f));
                return true;
            }

            // Prioritas 3: MeshFilter pertama (kapak, kayu, daging, dll)
            var mf = obj.GetComponentInChildren<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                Bounds b = mf.sharedMesh.bounds;
                boxSpace = mf.transform;
                localCenter = b.center;
                localHalfSize = Vector3.Max(b.extents, new Vector3(0.015f, 0.015f, 0.015f));
                return true;
            }

            // Fallback: Collider bounds atau ukuran telapak standar
            boxSpace = obj;
            localCenter = Vector3.zero;
            localHalfSize = new Vector3(0.025f, 0.06f, 0.025f);
            return true;
        }

        private static Vector3 ClosestPointOnLocalBox(Transform space, Vector3 center, Vector3 halfSize, Vector3 worldPos)
        {
            Vector3 lp = space.InverseTransformPoint(worldPos) - center;
            Vector3 clamped = new Vector3(
                Mathf.Clamp(lp.x, -halfSize.x, halfSize.x),
                Mathf.Clamp(lp.y, -halfSize.y, halfSize.y),
                Mathf.Clamp(lp.z, -halfSize.z, halfSize.z));
            return space.TransformPoint(clamped + center);
        }

        private void WrapFingerChain(int baseIndex, Transform boxSpace, Vector3 boxCenter, Vector3 boxHalfSize, Vector3 targetWorld, bool isThumb)
        {
            float[] maxMult = isThumb ? new[] { 0.45f, 0.60f, 0.65f } : new[] { 0.80f, 0.95f, 0.70f };
            for (int seg = 0; seg < 3; seg++)
            {
                int idx = baseIndex + seg;
                Transform joint = rightFingers[idx];
                if (joint == null) continue;

                Transform nextJoint = (seg < 2) ? rightFingers[idx + 1] : (joint.childCount > 0 ? joint.GetChild(0) : null);
                Vector3 sampleLocalEnd = nextJoint != null ? joint.InverseTransformPoint(nextJoint.position) : new Vector3(0f, 0.028f, 0f);
                if (sampleLocalEnd.sqrMagnitude < 0.00001f) sampleLocalEnd = new Vector3(0f, 0.025f, 0f);

                // Cari sumbu rotasi lokal yang paling mendekatkan ujung ruas ke target benda (mengikut orientasi rig apapun)
                Vector3 bestAxis = Vector3.right;
                float bestSign = 1f;
                float bestDistSq = float.MaxValue;
                Vector3[] axes = { Vector3.right, Vector3.forward, Vector3.up };
                float[] signs = { 1f, -1f };

                Quaternion animRot = joint.localRotation;
                for (int a = 0; a < axes.Length; a++)
                {
                    // Hindari twist sepanjang panjang tulang
                    if (Vector3.Dot(sampleLocalEnd.normalized, axes[a]) > 0.88f) continue;
                    for (int s = 0; s < 2; s++)
                    {
                        joint.localRotation = animRot * Quaternion.AngleAxis(25f * signs[s], axes[a]);
                        Vector3 testPt = joint.TransformPoint(sampleLocalEnd);
                        float dSq = (testPt - targetWorld).sqrMagnitude;
                        if (dSq < bestDistSq)
                        {
                            bestDistSq = dSq;
                            bestAxis = axes[a];
                            bestSign = signs[s];
                        }
                    }
                }
                joint.localRotation = animRot;

                float maxAng = maxCurlDegrees * maxMult[seg];
                float targetAngle = maxAng;
                for (float ang = 0f; ang <= maxAng; ang += stepDegrees)
                {
                    joint.localRotation = animRot * Quaternion.AngleAxis(ang * bestSign, bestAxis);
                    Vector3 tipWorld = joint.TransformPoint(sampleLocalEnd);
                    Vector3 closest = ClosestPointOnLocalBox(boxSpace, boxCenter, boxHalfSize, tipWorld);
                    if (Vector3.Distance(tipWorld, closest) <= fingerSurfaceOffset)
                    {
                        targetAngle = Mathf.Max(0f, ang - stepDegrees * 0.5f);
                        break;
                    }
                }

                currentCurlAngles[idx] = Mathf.Lerp(currentCurlAngles[idx], targetAngle * activeBlend, Time.deltaTime * blendSpeed);
                joint.localRotation = animRot * Quaternion.AngleAxis(currentCurlAngles[idx] * bestSign, bestAxis);
            }
        }
    }
}
