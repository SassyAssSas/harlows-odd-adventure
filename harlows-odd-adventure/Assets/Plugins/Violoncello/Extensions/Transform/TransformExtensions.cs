using UnityEngine;

namespace Violoncello.Extensions {
   public static class TransformExtensions {
      public static Vector2 GetPosition2D(this Transform transform) {
         return (Vector2)transform.position;
      }
   }
}
