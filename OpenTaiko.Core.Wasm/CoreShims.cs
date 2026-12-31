using System.Drawing;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("OpenTaiko.Wasm")]

namespace TJAPlayer3.Properties {
    internal static class Resources {
        internal static Icon tjap3 => new(Stream.Null);
    }
    internal static class Discord {
        internal static string ApplicationID => "";
        internal static string Info_IsAuto => "AUTO";
        internal static string Stage_InGame => "Playing";
        internal static string Stage_Result => "Result";
        internal static string Stage_SongSelect => "Song Select";
        internal static string Stage_StartUp => "Start Up";
    }
}

namespace System.Web.UI {
    public class Control { }
}
