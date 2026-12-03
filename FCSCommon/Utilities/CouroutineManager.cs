using System;
using System.Collections;
using UnityEngine;

namespace FCSCommon.Utilities
{
    // internal: every mod compiles its own copy of FCSCommon (CS0436 when public).
    internal class CouroutineManager
    {
        public static void WaitCoroutine(IEnumerator func)
        {
            while (func.MoveNext())
            {
                if (func.Current is IEnumerator num)
                {
                    WaitCoroutine(num);
                }
            }
        }
    }
}