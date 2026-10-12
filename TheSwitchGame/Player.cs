using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TheSwitchGame
{
    public class Player
    {
        private const float MoveSpeed = 250f;
        private const float Gravity = 1800f;
        private const float JumpSpeed = 650f;

        public Vector2 Position;
        public Vector2 Velocity;
        public Vector2 Size = new Vector2(40, 40);
        public bool OnGround;

        public Rectangle Bounds =>
            new Rectangle((int)Position.X, (int)Position.Y, (int)Size.X, (int)Size.Y);

        public Player(Vector2 start) => Position = start;

        public void Update(float dt, InputManager input, float floorY)
        {
            float dir = 0;
            if (input.IsDown(Keys.Left)) dir -= 1;
            if (input.IsDown(Keys.Right)) dir += 1;
            Velocity.X = dir * MoveSpeed;

            if (input.WasPressed(Keys.Up) && OnGround)
                Velocity.Y = -JumpSpeed;

            Velocity.Y += Gravity * dt;

            Position.X += Velocity.X * dt;
            Position.Y += Velocity.Y * dt;

            // temporary floor, replace with platform collision later
            OnGround = false;
            if (Position.Y + Size.Y >= floorY)
            {
                Position.Y = floorY - Size.Y;
                Velocity.Y = 0;
                OnGround = true;
            }
        }

        public void Draw(SpriteBatch sb, Texture2D pixel) =>
            sb.Draw(pixel, Bounds, Color.Gray);
    }
}