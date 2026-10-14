using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace TheSwitchGame
{
    public class Player
    {
        private const float MoveSpeed = 250f;
        private const float Gravity = 1800f;
        private const float JumpSpeed = 750f;

        public Vector2 Position;
        public Vector2 Velocity;
        public Vector2 Size = new Vector2(40, 40);
        public bool OnGround;

        public Rectangle Bounds =>
            new Rectangle((int)Position.X, (int)Position.Y, (int)Size.X, (int)Size.Y);

        public Player(Vector2 start) => Position = start;

        public void Update(float dt, InputManager input, List<Platform> platforms)
        {
            float dir = 0;
            if (input.IsDown(Keys.Left) || input.IsDown(Keys.A)) dir -= 1;
            if (input.IsDown(Keys.Right) || input.IsDown(Keys.D)) dir += 1;
            Velocity.X = dir * MoveSpeed;

            if ((input.WasPressed(Keys.Up) || input.IsDown(Keys.W)) && OnGround)
                Velocity.Y = -JumpSpeed;

            Velocity.Y += Gravity * dt;


            // platform collision
            Position.X += Velocity.X * dt;

            foreach (var p in platforms)
            {
                if (Bounds.Intersects(p.Bounds))
                {
                    if (Velocity.X > 0) // left
                    {
                        Position.X = p.Position.X - Size.X;
                        Velocity.X = 0;
                    }
                    if (Velocity.X < 0) // right
                    {
                        Position.X = p.Position.X + p.Size.X;
                        Velocity.X = 0;
                    }
                }
            }

            Position.Y += Velocity.Y * dt;
            OnGround = false;

            foreach (var p in platforms)
            {
                if (Bounds.Intersects(p.Bounds))
                {
                    if (Velocity.Y > 0) // top
                    {
                        Position.Y = p.Position.Y - Size.Y;
                        Velocity.Y = 0;
                        OnGround = true;
                    }
                    if (Velocity.Y < 0) // bottom
                    {
                        Position.Y = p.Position.Y + p.Size.Y;
                        Velocity.Y = 0;
                    }
                }
            }
        }

        public void Draw(SpriteBatch sb, Texture2D pixel) =>
            sb.Draw(pixel, Bounds, Color.Gray);
    }
}