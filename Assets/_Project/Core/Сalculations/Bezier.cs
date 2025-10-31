using System;
using UnityEngine;

namespace _Project.Core.Сalculations
{
    public static class Bezier
    {
        public static Vector3 Get(Vector3 firstPoint, Vector3 secondPoint, Vector3 thirdPoint, 
            Vector3 fourthPoint, float time)
        {
            float u = 1 - time;
            float tt = time * time;
            float uu = u * u;
            float uuu = uu * u;
            float ttt = tt * time;

            Vector3 p = uuu * firstPoint; // (1-t)³ * P0
            p += 3 * uu * time * secondPoint; // 3 * (1-t)² * t * P1
            p += 3 * u * tt * thirdPoint; // 3 * (1-t) * t² * P2
            p += ttt * fourthPoint;        // t³ * P3

            return p;
        }
    }
}