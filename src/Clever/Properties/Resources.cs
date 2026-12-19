using System;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Resources;

namespace Clever.Properties;

internal static class Resources
{
    private static Stream Open(string name)
    {
        StreamResourceInfo info = Application.GetResourceStream(new Uri(name, UriKind.Relative));
        return info?.Stream;
    }

    private static Bitmap LoadBitmap(string name)
    {
        using (Stream s = Open("resources/intellisense/" + name + ".png"))
        {
            if (s == null)
            {
                return null;
            }
            using (Bitmap tmp = new Bitmap(s))
            {
                return new Bitmap(tmp);
            }
        }
    }

    private static string LoadString(string name)
    {
        using (Stream s = Open(name))
        {
            if (s == null)
            {
                return string.Empty;
            }
            using (StreamReader reader = new StreamReader(s))
            {
                return reader.ReadToEnd().Trim();
            }
        }
    }

    internal static Bitmap IntellisenseEvent => LoadBitmap("intellisenseevent");

    internal static Bitmap IntellisenseKeyword => LoadBitmap("intellisensekeyword");

    internal static Bitmap IntellisenseLabel => LoadBitmap("intellisenselabel");

    internal static Bitmap IntellisenseMethod => LoadBitmap("intellisensemethod");

    internal static Bitmap IntellisenseObject => LoadBitmap("intellisenseobject");

    internal static Bitmap IntellisenseObject_yellow => LoadBitmap("intellisenseobject_yellow");

    internal static Bitmap IntellisenseProperty => LoadBitmap("intellisenseproperty");

    internal static Bitmap IntellisenseSubroutine => LoadBitmap("intellisensesubroutine");

    internal static Bitmap IntellisenseVariable => LoadBitmap("intellisensevariable");

    internal static string NativeCode => LoadString("brick/communication/resources/nativecode.txt");

    internal static string WatchDog => LoadString("brick/communication/resources/watchdog.txt");
}
