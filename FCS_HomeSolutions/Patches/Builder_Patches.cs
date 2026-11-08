using System;
using System.Collections.Generic;
using FCS_HomeSolutions.Configuration;
using HarmonyLib;
using UnityEngine;

namespace FCS_HomeSolutions.Patches
{
    internal class Builder_Patches
    {
        public static List<TechType> acceptableColliders = new List<TechType>() { TechType.BaseRoom, TechType.BaseMoonpool, TechType.BaseReinforcement, TechType.BaseCorridor, TechType.BaseCorridorGlass };

#if SUBNAUTICA_STABLE
        [HarmonyPatch(typeof(Builder), nameof(Builder.CheckSpace), new Type[] { typeof(Vector3), typeof(Quaternion), typeof(Vector3), typeof(int), typeof(Collider), })]
        internal class Builder_CheckSpace_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(Vector3 extents, Collider allowedCollider, ref bool __result)
            {

                if (__result || Builder.constructableTechType != Mod.CurtainTechType || extents.x <= 0f || extents.y <= 0f || extents.z <= 0f)
                    return;

                var allowedDeconstructable = allowedCollider.gameObject.GetComponentInParent<BaseDeconstructable>();

                if (allowedDeconstructable != null && allowedDeconstructable.recipe == TechType.BaseWindow && Builder.sColliders.Length > 0)
                {
                    List<BaseDeconstructable> deconstructables = new List<BaseDeconstructable>() { };

                    for (int i = 0; i < Builder.sColliders.Length; i++)
                    {
                        Collider collider = Builder.sColliders[i];
                        var deconstructable = collider.gameObject.GetComponentInParent<BaseDeconstructable>();

                        if (deconstructable != null && !deconstructables.Contains(deconstructable))
                            deconstructables.Add(deconstructable);
                    }

                    if (deconstructables.Count == 1 && !deconstructables.Contains(allowedDeconstructable) && acceptableColliders.Contains(deconstructables[0].recipe))
                        __result = true;
                }
            }
        }
#else
        // Subnautica 2.0+: Builder placement calls the CheckSpace overload that fills an obstacle list
        // (placement is allowed when the list ends up empty). The original patched the bool overload,
        // which the builder no longer uses. Same rule as before: a curtain hanging on a window may overlap
        // exactly one other acceptable base piece.
        [HarmonyPatch(typeof(Builder), nameof(Builder.CheckSpace), new Type[] { typeof(Vector3), typeof(Quaternion), typeof(List<OrientedBounds>), typeof(int), typeof(Collider), typeof(List<GameObject>) })]
        internal class Builder_CheckSpace_Patch
        {
            private static readonly List<Collider> Overlapped = new List<Collider>();

            [HarmonyPostfix]
            public static void Postfix(Vector3 position, Quaternion rotation, List<OrientedBounds> localBounds,
                int layerMask, Collider allowedCollider, List<GameObject> obstacles)
            {
                if (obstacles == null || obstacles.Count == 0 || allowedCollider == null || localBounds == null ||
                    Builder.constructableTechType != Mod.CurtainTechType)
                    return;

                var allowedDeconstructable = allowedCollider.gameObject.GetComponentInParent<BaseDeconstructable>();

                if (allowedDeconstructable == null || allowedDeconstructable.recipe != TechType.BaseWindow) return;

                // The game clears Builder.sCollidersList before returning, so redo the overlap test it did.
                var deconstructables = new List<BaseDeconstructable>();
                if (rotation.IsDistinguishedIdentity()) rotation = Quaternion.identity;
                foreach (OrientedBounds bounds in localBounds)
                {
                    if (!(bounds.extents.x > 0f) || !(bounds.extents.y > 0f) || !(bounds.extents.z > 0f)) continue;
                    var boundsRotation = bounds.rotation.IsDistinguishedIdentity() ? Quaternion.identity : bounds.rotation;
                    Builder.GetOverlappedColliders(position + rotation * bounds.position, rotation * boundsRotation,
                        bounds.extents, layerMask, QueryTriggerInteraction.Ignore, Overlapped);

                    foreach (Collider collider in Overlapped)
                    {
                        if (collider == null || collider == allowedCollider) continue;
                        var deconstructable = collider.gameObject.GetComponentInParent<BaseDeconstructable>();

                        if (deconstructable != null && !deconstructables.Contains(deconstructable))
                            deconstructables.Add(deconstructable);
                    }
                }
                Overlapped.Clear();

                if (deconstructables.Count == 1 && !deconstructables.Contains(allowedDeconstructable) &&
                    acceptableColliders.Contains(deconstructables[0].recipe))
                {
                    obstacles.Clear();
                }
            }
        }
#endif

        [HarmonyPatch(typeof(Builder), nameof(Builder.CheckTag))]
        internal class Builder_CheckTag_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(Collider c, ref bool __result)
            {
                if (Builder.constructableTechType == Mod.CurtainTechType && (c?.gameObject?.GetComponentInParent<BaseDeconstructable>()?.recipe ?? TechType.None) == TechType.BaseWindow)
                    __result = true;
            }
        }
    }
}
