using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Outline;

public static class NamedIcons
{
    extension(BarIconShape)
    {
        public static BarIconShape Plus => BarIconShape.Of(Drawings.Plus);

        public static BarIconShape Outdent => BarIconShape.Of(Drawings.Outdent);

        public static BarIconShape Indent => BarIconShape.Of(Drawings.Indent);

        public static BarIconShape MoveUp => BarIconShape.Of(Drawings.MoveUp);

        public static BarIconShape MoveDown => BarIconShape.Of(Drawings.MoveDown);

        public static BarIconShape Done => BarIconShape.Of(Drawings.Done);

        public static BarIconShape More => BarIconShape.Of(Drawings.More);

        public static BarIconShape Focus => BarIconShape.Of(Drawings.Focus);

        public static BarIconShape OpenLink => BarIconShape.Of(Drawings.OpenLink);

        public static BarIconShape Back => BarIconShape.Of(Drawings.Back);

        public static BarIconShape Capture => BarIconShape.Of(Drawings.Capture);

        public static BarIconShape Import => BarIconShape.Of(Drawings.Import);

        public static BarIconShape Close => BarIconShape.Of(Drawings.Close);
    }
}
