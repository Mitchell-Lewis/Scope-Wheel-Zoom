namespace ScopeWheelZoom {
 public static class WheelPolicy {
  public static bool OwnsWheel(bool enabled,bool focused,bool cursorVisible,bool localPlayer,bool alive,bool inventory,bool firstPerson,bool aiming,bool optic,bool adjustable,bool activeHandler,bool modifierReserved,bool requireAlt,bool alt,float wheel){
   return enabled && focused && !cursorVisible && localPlayer && alive && !inventory && firstPerson && aiming && optic && adjustable && activeHandler && !modifierReserved && (!requireAlt || alt) && !float.IsNaN(wheel) && !float.IsInfinity(wheel) && System.Math.Abs(wheel)>0.0001f;
  }
  public static float ZoomInput(float wheel,float sensitivity,float multiplier,bool invert){return wheel*sensitivity*multiplier*(invert?-1f:1f);}
 }
}
namespace ScopeWheelZoom {
 public static class WheelPolicy {
  public static bool OwnsWheel(bool enabled,bool focused,bool cursorVisible,bool localPlayer,bool alive,bool inventory,bool firstPerson,bool aiming,bool optic,bool adjustable,bool activeHandler,bool modifierReserved,bool requireAlt,bool alt,float wheel){
   return enabled && focused && !cursorVisible && localPlayer && alive && !inventory && firstPerson && aiming && optic && adjustable && activeHandler && !modifierReserved && (!requireAlt || alt) && !float.IsNaN(wheel) && !float.IsInfinity(wheel) && System.Math.Abs(wheel)>0.0001f;
  }
  public static float ZoomInput(float wheel,float sensitivity,float multiplier,bool invert){return wheel*sensitivity*multiplier*(invert?-1f:1f);}
 }
}
