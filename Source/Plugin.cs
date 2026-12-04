using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
[BepInPlugin("local.portalpreview", "Portal Placement Preview", "0.1.0")]
public class Plugin : BasePlugin {
 internal static Plugin Instance;
 public override void Load(){ Instance=this; var h=new Harmony("local.portalpreview"); h.Patch(AccessTools.Method(typeof(TeleporterExit),"Update"),postfix:new HarmonyMethod(typeof(Plugin),nameof(Preview))); Log.LogInfo("Portal preview 0.1.0 loaded (experimental)"); }
 static object Read(object o,string n){var t=o.GetType();var p=AccessTools.Property(t,n); if(p!=null)return p.GetValue(o);var f=AccessTools.Field(t,n);if(f!=null)return f.GetValue(o);throw new MissingMemberException(t.FullName,n);}
 static bool failed; static float next; static string last="";
 public static void Preview(TeleporterExit __instance){if(failed)return;try{
 if((bool)Read(__instance,"isBeingDestroyed") || !(bool)Read(__instance,"runRingsLocally"))return;
 if(Time.unscaledTime<next)return;next=Time.unscaledTime+0.12f;
 var x=__instance.transform.position.x;
 var managerType=typeof(Managers); var manager=UnityEngine.Object.FindObjectOfType<Managers>(); if(manager==null)return;
 var payables=Read(manager,"payables"); var buffer=Read(__instance,"_payableBuffer");
 var method=payables.GetType().GetMethods().First(m=>m.Name=="RetrievePayables" && m.GetParameters().Length==5);
 object[] args={x,1f,buffer,0,true};method.Invoke(payables,args);int count=(int)args[3];
 bool near=UnityEngine.Object.FindObjectsOfType<Portal>().Any(p=>p!=null && Mathf.Abs(p.transform.position.x-x)<5f);
 var entrance=Read(__instance,"_entrance");bool linked=(bool)Read(entrance,"createdByTeleportation");
 bool valid=count==0&&!near&&!linked;
 var rings=(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<SpriteRenderer>)Read(__instance,"rings");
 foreach(var r in rings)if(r!=null){var c=r.color;r.color=valid?new Color(.25f,1f,.35f,c.a):new Color(1f,.25f,.2f,c.a);}
 string state=$"candidate={valid}; nearbyPayables={count}; portalNear={near}; entranceCreated={linked}";if(state!=last){Instance.Log.LogInfo(state);last=state;}
 }catch(Exception e){failed=true;Instance.Log.LogError("Preview disabled: "+e);}}
}
