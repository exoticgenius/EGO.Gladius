using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace EGO.Gladius.DataTypes;

public struct SPF
{

    #region ' props '
    public LinkedList<MethodInfo>? CapturedContext { get; }

    public object[]? Parameters { get; }

    public Exception Exception { get; }
    #endregion ' props '


    #region ' ctors '
    public SPF(Exception exception) : this(default, default, exception) { }
    public SPF(object[] parameters, Exception exception) : this(default, parameters, exception) { }
    public SPF(MethodInfo capturedContext, Exception exception) : this(capturedContext, default, exception) { }

    public SPF(MethodInfo? capturedContext, object[]? parameters, Exception exception)
    {
        CapturedContext = capturedContext is not null ?
            new LinkedList<MethodInfo>([capturedContext]) :
            default;

        Parameters = parameters;
        Exception = exception;
    }
    #endregion ' ctors '

    #region ' generators '
    public static SPF Gen(string message) => new(new Exception(message));
    public static SPF Gen(Exception exception) => new(exception);
    public static SPF Gen(object[] parameters, Exception exception) => new(parameters, exception);
    public static SPF Gen(MethodInfo capturedContext, Exception exception) => new(capturedContext, exception);
    public static SPF Gen(MethodInfo capturedContext, object[] parameters, Exception exception) => new(capturedContext, parameters, exception);
    #endregion ' generators '

    //private static string GenerateStackTrace()
    //{
    //    StackFrame[]? frames = new StackTrace(WithFile).GetFrames();
    //    StringBuilder sb = new();

    //    foreach (StackFrame frame in frames ?? [])
    //    {
    //        string? source = frame.GetFileName();

    //        if (source is null) continue;

    //        sb.AppendLine(string.Format(
    //            "at {0} line: {1}",
    //            source,
    //            frame.GetFileLineNumber()));
    //    }

    //    return sb.ToString();
    //}

    public void Throw() => throw new SPFE(this);
    public SPFE GenSPFE() => new(this);
}
