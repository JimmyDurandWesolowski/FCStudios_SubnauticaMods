using System;
using UnityEngine;

namespace FCS_AlterraHub.Objects
{
    [Serializable]
    public struct Vec4 : IEquatable<Vec4>
    {
        public Vec4(float r, float g, float b, float a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public bool Compare(Vec4 fcs)
        {
            if (!Mathf.Approximately(R, fcs.R))
            {
                return false;
            }

            if (!Mathf.Approximately(B, fcs.B))
            {
                return false;
            }

            if (!Mathf.Approximately(G, fcs.G))
            {
                return false;
            }

            if (!Mathf.Approximately(A, fcs.A))
            {
                return false;
            }

            return true;
        }

        public override string ToString()
        {
            return $"R:{R}||G:{G}||B:{B}||A:{A}";
        }

        public float R { get; set; }
        public float G { get; set; }
        public float B { get; set; }
        public float A { get; set; }

        // Same field-by-field meaning as the default ValueType.Equals, without reflection
        // (also silences CS0660/CS0661 for the == / != operators).
        public bool Equals(Vec4 other) => R.Equals(other.R) && G.Equals(other.G) && B.Equals(other.B) && A.Equals(other.A);

        public override bool Equals(object obj) => obj is Vec4 other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + R.GetHashCode();
                hash = hash * 31 + G.GetHashCode();
                hash = hash * 31 + B.GetHashCode();
                hash = hash * 31 + A.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Vec4 first, Vec4 second)
        {
            return Equals(first, second);
        }
        public static bool operator !=(Vec4 first, Vec4 second)
        {
            // or !Equals(first, second), but we want to reuse the existing comparison 
            return !(first == second);
        }
    }
}
