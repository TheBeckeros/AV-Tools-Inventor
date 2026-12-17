$ErrorActionPreference='Stop'
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class InvRot {
 [DllImport("oleaut32.dll",PreserveSig=false)]
 static extern void GetActiveObject(ref Guid id, IntPtr reserved, [MarshalAs(UnmanagedType.IUnknown)] out object app);
 public static object Get(){
   Guid id=Type.GetTypeFromProgID("Inventor.Application",true).GUID;
   GetActiveObject(ref id,IntPtr.Zero,out object app);
   return app;
 }
}
"@
$inv=[InvRot]::Get()
$uid='{436CA856-4DCB-4B75-A919-26417546A388}'
