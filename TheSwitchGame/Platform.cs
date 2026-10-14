using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheSwitchGame
{
    public class Platform
    {
        public Vector2 Position;
        public Vector2 Size;
        public Color Color;

        public Rectangle Bounds =>
            new Rectangle((int)Position.X, (int)Position.Y, (int)Size.X, (int)Size.Y);

        public Platform(Vector2 position, Vector2 size, Color color)
        {
            Position = position;
            Size = size;
            Color = color;
        }

        public void Draw(SpriteBatch sb, Texture2D pixel) =>
            sb.Draw(pixel, Bounds, Color);
    }
}