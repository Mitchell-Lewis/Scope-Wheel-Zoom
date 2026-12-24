using System;using ScopeWheelZoom;
class Tests {
 static int count;
 static bool Evaluate(bool[] b,float w=1f){return WheelPolicy.OwnsWheel(b[0],b[1],b[2],b[3],b[4],b[5],b[6],b[7],b[8],b[9],b[10],b[11],b[12],b[13],w);}
 static void Assert(bool value,string label){if(!value)throw new Exception(label);count++;Console.WriteLine("PASS "+label);}
 static void Main(){
  var valid=new[]{true,true,false,true,true,false,true,true,true,true,true,false,false,false};
  Assert(Evaluate(valid),"wheel-only ADS variable optic accepted");
  string[] names={"enabled","focus","cursor visible","local player","alive","inventory open","first person","aiming","optic","adjustable","active handler","reserved modifier"};
  for(int i=0;i<12;i++){var b=(bool[])valid.Clone();b[i]=!b[i];Assert(!Evaluate(b),"reject "+names[i]+" mismatch");}
  var alt=(bool[])valid.Clone();alt[12]=true;Assert(!Evaluate(alt),"optional Alt requirement");alt[13]=true;Assert(Evaluate(alt),"Alt requirement satisfied");
  var native=(bool[])valid.Clone();native[13]=true;Assert(Evaluate(native),"Alt also works in wheel-only mode");
  foreach(float v in new[]{0f,float.NaN,float.PositiveInfinity,float.NegativeInfinity})Assert(!Evaluate(valid,v),"ignore invalid or absent scroll "+v);
  Assert(Evaluate(valid,-1f),"negative wheel accepted");
  Assert(WheelPolicy.ZoomInput(1f,0.5f,1f,false)==0.5f,"up wheel uses positive native zoom-in input");
  Assert(WheelPolicy.ZoomInput(-1f,0.5f,1f,false)==-0.5f,"down wheel native zoom-out input");
  Assert(WheelPolicy.ZoomInput(1f,0.5f,2f,true)==-1f,"invert and multiplier");
  Console.WriteLine(count+" tests passed against the compiled plugin DLL.");
 }
}
