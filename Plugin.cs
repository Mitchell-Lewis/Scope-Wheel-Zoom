using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using EFT.InputSystem;
using HarmonyLib;
using UnityEngine;

namespace ScopeWheelZoom {
 [BepInPlugin(Id,"Thagomizer-ScopeWheelZoom","1.0.5")]
 [BepInDependency("com.SPT.core","4.1.6")]
 [BepInProcess("EscapeFromTarkov.exe")]
 public sealed class Plugin:BaseUnityPlugin {
  public const string Id="com.thagomizer.scopewheelzoom";
  internal static Plugin Instance;
  internal ConfigEntry<bool> Enabled,Invert,RequireAlt;
  internal ConfigEntry<float> Multiplier;
  internal bool Failed;
  Harmony harmony;
  internal static FieldInfo BoundSight;
  void Awake(){
   Instance=this;
   Enabled=Config.Bind("General","Enabled",true,"Use the wheel to zoom while aiming through a continuously adjustable optic. Ordinary wheel controls remain outside that context.");
   Invert=Config.Bind("General","Invert wheel",false,"Default: scroll up increases magnification.");
   RequireAlt=Config.Bind("General","Require Alt",false,"Optional: require Alt+wheel instead of wheel alone, while still protecting movement speed.");
   Multiplier=Config.Bind("General","Zoom speed multiplier",1f,new ConfigDescription("Multiplies the game's optic sensitivity for wheel zoom.",new AcceptableValueRange<float>(0.1f,5f)));
   try{
    var zoom=AccessTools.Method(typeof(ScopeZoomHandler),"GetZoomInput",Type.EmptyTypes);
    var move=AccessTools.Method(typeof(MoveInputTranslator),"TranslateCommand",new[]{typeof(ECommand)});
    BoundSight=AccessTools.Field(typeof(ScopeZoomHandler),"_sightComponent");
    if(zoom==null || zoom.ReturnType!=typeof(float) || move==null || move.ReturnType!=typeof(InputNode.ETranslateResult) || BoundSight==null || BoundSight.FieldType!=typeof(EFT.InventoryLogic.SightComponent) || AccessTools.Field(typeof(MoveInputTranslator),"_controller")==null)
     throw new InvalidOperationException("Input API does not match the supported SPT 4.1.6 build.");
    harmony=new Harmony(Id);
    harmony.Patch(zoom,prefix:new HarmonyMethod(typeof(ZoomPatch),"Prefix"));
    harmony.Patch(move,prefix:new HarmonyMethod(typeof(SpeedPatch),"Prefix"));
    Logger.LogInfo("Thagomizer-ScopeWheelZoom 1.0.5 loaded: ADS variable-scope wheel zoom, walking-speed protection; managed Harmony input hooks.");
   }catch(Exception e){
    Failed=true;if(harmony!=null)harmony.UnpatchSelf();Logger.LogError("Scope Wheel Zoom left disabled: "+e);
   }
  }
  void OnDestroy(){if(harmony!=null)harmony.UnpatchSelf();if(ReferenceEquals(Instance,this))Instance=null;}
  internal static void Fault(Exception e){if(Instance!=null && !Instance.Failed){Instance.Failed=true;Instance.Logger.LogError("Scope Wheel Zoom disabled after runtime error; vanilla input restored: "+e);}}
  internal static bool Context(Player candidate,out ScopeZoomHandler handler,out float wheel){
   handler=null;wheel=0f;
   var mod=Instance;if(mod==null || mod.Failed || !mod.Enabled.Value)return false;
   wheel=Input.mouseScrollDelta.y;
   if(Math.Abs(wheel)<0.0001f)return false;
   if(!Application.isFocused || Cursor.visible)return false;
   if(!Singleton<GameWorld>.Instantiated)return false;
   var world=Singleton<GameWorld>.Instance;
   if(world==null)return false;
   var p=world.MainPlayer;
   if(p==null || !p.IsYourPlayer || (candidate!=null && !ReferenceEquals(candidate,p)))return false;
   var animation=p.ProceduralWeaponAnimation;
   if(animation==null || !animation.IsAiming || p.IsInventoryOpened)return false;
   var scope=animation.CurrentScope;
   if(scope==null || !scope.IsOptic || scope.Mod==null || scope.Mod.AdjustableOpticData==null || !scope.Mod.AdjustableOpticData.IsAdjustableOptic || scope.ScopePrefabCache==null)return false;
   var optic=scope.ScopePrefabCache.CurrentModOpticSight;
   var smooth=optic==null?null:optic.CameraData as ScopeSmoothCameraData;
   handler=smooth==null?null:smooth.ScopeZoomHandler;
   bool active=handler!=null && handler.isActiveAndEnabled && ReferenceEquals(BoundSight.GetValue(handler),scope.Mod);
   bool reserved=Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl)||Input.GetKey(KeyCode.R)||Input.GetKey(KeyCode.C);
   bool alt=Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt);
   return WheelPolicy.OwnsWheel(mod.Enabled.Value,Application.isFocused,Cursor.visible,p.IsYourPlayer,p.HealthController!=null && p.HealthController.IsAlive,p.IsInventoryOpened,p.PointOfView==EPointOfView.FirstPerson,animation.IsAiming,true,true,active,reserved,mod.RequireAlt.Value,alt,wheel);
  }
 }
 internal static class ZoomPatch {
  [HarmonyPriority(Priority.First)]
  internal static bool Prefix(ScopeZoomHandler __instance,ref float __result){
   try{
    ScopeZoomHandler active;float wheel;
    if(!Plugin.Context(null,out active,out wheel))return true;
    if(!ReferenceEquals(active,__instance))return true;
    float sensitivity=Singleton<EFT.Settings.SettingsManager>.Instance.Control.Settings.OpticSensitivity;
    __result=WheelPolicy.ZoomInput(wheel,sensitivity,Plugin.Instance.Multiplier.Value,Plugin.Instance.Invert.Value);
    return false;
   }catch(Exception e){Plugin.Fault(e);return true;}
  }
 }
 internal static class SpeedPatch {
  [HarmonyPriority(Priority.First)]
  internal static bool Prefix([HarmonyArgument(0)] ECommand command,Player ____controller,ref InputNode.ETranslateResult __result){
   if(command!=ECommand.ScrollNext && command!=ECommand.ScrollPrevious)return true;
   try{
    ScopeZoomHandler active;float wheel;
    if(!Plugin.Context(____controller,out active,out wheel))return true;
    __result=InputNode.ETranslateResult.Ignore;return false;
   }catch(Exception e){Plugin.Fault(e);return true;}
  }
 }
}
