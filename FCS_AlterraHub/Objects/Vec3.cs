using System;
using UnityEngine;

namespace FCS_AlterraHub.Objects
{
    [Serializable]
    public struct Vec3 : IEquatable<Vec3>
    {
        public Vec3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }


        public bool Compare(Vec3 fcs)
        {
            if (!Mathf.Approximately(X, fcs.X))
            {
                return false;
            }

            if (!Mathf.Approximately(Y, fcs.Y))
            {
                return false;
            }

            if (!Mathf.Approximately(Z, fcs.Z))
            {
                return false;
            }

            return true;
        }

        public override string ToString()
        {
            return $"X:{X}||Y:{Y}||Z:{Z}";
        }
        
        // Same field-by-field meaning as the default ValueType.Equals, without reflection
        // (also silences CS0660/CS0661 for the == / != operators).
        public bool Equals(Vec3 other) => X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);

        public override bool Equals(object obj) => obj is Vec3 other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + X.GetHashCode();
                hash = hash * 31 + Y.GetHashCode();
                hash = hash * 31 + Z.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Vec3 first, Vec3 second)
        {
            return Equals(first, second);
        }
        public static bool operator !=(Vec3 first, Vec3 second)
        {
            // or !Equals(first, second), but we want to reuse the existing comparison 
            return !(first == second);
        }

        public static bool operator ==(Vec3 first, Vector3 second)
        {
            return first.X.Equals(second.x) && first.Y.Equals(second.y) && first.Z.Equals(second.z);
        }
        public static bool operator !=(Vec3 first, Vector3 second)
        {
            // or !Equals(first, second), but we want to reuse the existing comparison 
            return !(first == second);
        }


        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
    }
}
