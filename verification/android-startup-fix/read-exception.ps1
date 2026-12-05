# Run under Windows PowerShell 5: Visual Studio's interop assembly targets .NET Framework.
$ErrorActionPreference = 'Stop'
$interop = 'C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\PublicAssemblies\Microsoft.VisualStudio.Interop.dll'
Add-Type -Path $interop
Add-Type -ReferencedAssemblies @($interop, 'System.Core') -TypeDefinition @'
using System;
using System.Text;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
public static class ClickablesReadStartupException {
    [DllImport("ole32.dll")] static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable table);
    [DllImport("ole32.dll")] static extern int CreateBindCtx(int reserved, out IBindCtx context);
    public static string Read() {
        IRunningObjectTable table; GetRunningObjectTable(0, out table);
        IEnumMoniker enumerator; table.EnumRunning(out enumerator);
        IBindCtx context; CreateBindCtx(0, out context);
        var monikers = new IMoniker[1];
        var result = new StringBuilder();
        while (enumerator.Next(1, monikers, IntPtr.Zero) == 0) {
            string name; monikers[0].GetDisplayName(context, null, out name);
            if (!name.StartsWith("!VisualStudio.DTE")) continue;
            object instance; table.GetObject(monikers[0], out instance);
            var dte = (EnvDTE._DTE)instance;
            if (!string.Equals(dte.Solution.FullName, @"D:\Codex\IVSoftware\OnePage (Prisma)\IVSoftware.OnePage.Maui.Clickables\IVSoftware.OnePage.Maui.Clickables.sln", StringComparison.OrdinalIgnoreCase)) continue;
            result.AppendLine("Solution=" + dte.Solution.FullName);
            result.AppendLine("Mode=" + dte.Debugger.CurrentMode); if (dte.Debugger.CurrentMode == EnvDTE.dbgDebugMode.dbgBreakMode) { foreach (EnvDTE.StackFrame frame in dte.Debugger.CurrentThread.StackFrames) result.AppendLine(frame.FunctionName + " | " + frame.Module); foreach (var expression in new [] { "$exception", "$exception.Message", "$exception.StackTrace", "$exception.InnerException" }) { var value = dte.Debugger.GetExpression(expression, false, 1500); result.AppendLine(expression + " = " + value.Value); } } return result.ToString();

        }
        return result.ToString();
    }
}
'@
[ClickablesReadStartupException]::Read()





